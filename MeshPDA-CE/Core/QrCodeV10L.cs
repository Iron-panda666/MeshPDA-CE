using System;
using System.Collections;
using System.Drawing;
using System.Text;

namespace MeshPDACE.Core
{
    // Small byte-mode QR encoder for the MeshCore contact URI. Version 10-L
    // holds up to 271 UTF-8 bytes and keeps the implementation CF 3.5 friendly.
    internal static class QrCodeV10L
    {
        private const int Version = 10;
        private const int Size = 17 + Version * 4;
        private const int DataCodewords = 274;
        private const int ErrorCodewordsPerBlock = 18;
        private const int BlockCount = 4;

        public static bool[,] Encode(string text)
        {
            byte[] input = Encoding.UTF8.GetBytes(text == null ? "" : text);
            ArrayList bits = new ArrayList();
            AppendBits(bits, 4, 4); // byte mode
            AppendBits(bits, input.Length, 16); // versions 10..26 use a 16-bit byte count
            int i;
            for (i = 0; i < input.Length; i++) AppendBits(bits, input[i], 8);
            int capacity = DataCodewords * 8;
            if (bits.Count > capacity) throw new ArgumentException("Contact QR text is too long.");
            for (i = 0; i < 4 && bits.Count < capacity; i++) bits.Add(0);
            while ((bits.Count & 7) != 0) bits.Add(0);

            ArrayList data = new ArrayList();
            for (i = 0; i < bits.Count; i += 8)
            {
                int value = 0;
                int j;
                for (j = 0; j < 8; j++) value = (value << 1) | (int)bits[i + j];
                data.Add((byte)value);
            }
            byte[] dataBytes = new byte[DataCodewords];
            for (i = 0; i < data.Count; i++) dataBytes[i] = (byte)data[i];
            byte pad = 0xEC;
            for (i = data.Count; i < dataBytes.Length; i++)
            {
                dataBytes[i] = pad;
                pad = (byte)(pad == 0xEC ? 0x11 : 0xEC);
            }

            byte[] codewords = AddErrorCorrection(dataBytes);
            bool[,] modules = new bool[Size, Size];
            bool[,] function = new bool[Size, Size];
            DrawFinder(modules, function, 3, 3);
            DrawFinder(modules, function, Size - 4, 3);
            DrawFinder(modules, function, 3, Size - 4);
            int[] align = new int[] { 6, 28, 50 };
            int x;
            int y;
            for (i = 0; i < align.Length; i++)
            {
                int j;
                for (j = 0; j < align.Length; j++)
                {
                    x = align[i];
                    y = align[j];
                    if (function[y, x]) continue;
                    DrawAlignment(modules, function, x, y);
                }
            }
            for (i = 0; i < Size; i++)
            {
                if (!function[6, i]) SetFunction(modules, function, i, 6, (i & 1) == 0);
                if (!function[i, 6]) SetFunction(modules, function, 6, i, (i & 1) == 0);
            }
            DrawVersionBits(modules, function);
            DrawFormatBits(modules, function, 0);
            DrawCodewords(modules, function, codewords, 0);
            DrawFormatBits(modules, function, 0);
            return modules;
        }

        public static Bitmap CreateImage(string text, int maxWidth, int maxHeight)
        {
            bool[,] modules = Encode(text);
            int quiet = 4;
            int scale = Math.Min(maxWidth, maxHeight) / (Size + quiet * 2);
            if (scale < 1) scale = 1;
            int width = (Size + quiet * 2) * scale;
            Bitmap image = new Bitmap(width, width);
            Graphics graphics = Graphics.FromImage(image);
            try
            {
                graphics.Clear(Color.White);
                using (Brush black = new SolidBrush(Color.Black))
                {
                    int x;
                    int y;
                    for (y = 0; y < Size; y++)
                        for (x = 0; x < Size; x++)
                            if (modules[y, x])
                                graphics.FillRectangle(black, (x + quiet) * scale, (y + quiet) * scale, scale, scale);
                }
            }
            finally { graphics.Dispose(); }
            return image;
        }

        private static void AppendBits(ArrayList bits, int value, int count)
        {
            int i;
            for (i = count - 1; i >= 0; i--) bits.Add((value >> i) & 1);
        }

        private static byte[] AddErrorCorrection(byte[] data)
        {
            byte[][] blocks = new byte[BlockCount][];
            byte[][] ecc = new byte[BlockCount][];
            int[] lengths = new int[BlockCount];
            byte[] divisor = ReedSolomonDivisor(ErrorCodewordsPerBlock);
            int offset = 0;
            int block;
            for (block = 0; block < BlockCount; block++)
            {
                int length = block < 2 ? 68 : 69;
                lengths[block] = length;
                blocks[block] = new byte[length];
                Array.Copy(data, offset, blocks[block], 0, length);
                offset += length;
                ecc[block] = ReedSolomonRemainder(blocks[block], divisor);
            }
            byte[] result = new byte[346];
            int cursor = 0;
            int maxData = 69;
            int i;
            for (i = 0; i < maxData; i++)
                for (block = 0; block < BlockCount; block++)
                    if (i < lengths[block]) result[cursor++] = blocks[block][i];
            for (i = 0; i < ErrorCodewordsPerBlock; i++)
                for (block = 0; block < BlockCount; block++) result[cursor++] = ecc[block][i];
            return result;
        }

        private static byte[] ReedSolomonDivisor(int degree)
        {
            byte[] result = new byte[degree];
            result[degree - 1] = 1;
            int root = 1;
            int i;
            for (i = 0; i < degree; i++)
            {
                int j;
                for (j = 0; j < degree; j++)
                {
                    result[j] = (byte)GfMultiply(result[j], root);
                    if (j + 1 < degree) result[j] ^= result[j + 1];
                }
                root = GfMultiply(root, 2);
            }
            return result;
        }

        private static byte[] ReedSolomonRemainder(byte[] data, byte[] divisor)
        {
            byte[] result = new byte[divisor.Length];
            int i;
            for (i = 0; i < data.Length; i++)
            {
                int factor = (data[i] ^ result[0]) & 0xFF;
                int j;
                for (j = 0; j < result.Length - 1; j++) result[j] = result[j + 1];
                result[result.Length - 1] = 0;
                for (j = 0; j < result.Length; j++) result[j] ^= (byte)GfMultiply(divisor[j], factor);
            }
            return result;
        }

        private static int GfMultiply(int x, int y)
        {
            int z = 0;
            int i;
            for (i = 7; i >= 0; i--)
            {
                z = (z << 1) ^ (((z >> 7) & 1) * 0x11D);
                z ^= ((y >> i) & 1) * x;
            }
            return z;
        }

        private static void DrawFinder(bool[,] modules, bool[,] function, int cx, int cy)
        {
            int dy;
            for (dy = -4; dy <= 4; dy++)
            {
                int dx;
                for (dx = -4; dx <= 4; dx++)
                {
                    int x = cx + dx;
                    int y = cy + dy;
                    if (x < 0 || y < 0 || x >= Size || y >= Size) continue;
                    int distance = Math.Max(Math.Abs(dx), Math.Abs(dy));
                    bool dark = distance == 3 || distance <= 1;
                    SetFunction(modules, function, x, y, dark);
                }
            }
        }

        private static void DrawAlignment(bool[,] modules, bool[,] function, int cx, int cy)
        {
            int dy;
            for (dy = -2; dy <= 2; dy++)
            {
                int dx;
                for (dx = -2; dx <= 2; dx++)
                {
                    int distance = Math.Max(Math.Abs(dx), Math.Abs(dy));
                    SetFunction(modules, function, cx + dx, cy + dy, distance == 2 || distance == 0);
                }
            }
        }

        private static void DrawFormatBits(bool[,] modules, bool[,] function, int mask)
        {
            int data = (1 << 3) | mask; // error correction level L
            int rem = data << 10;
            int i;
            for (i = 14; i >= 10; i--)
                if (((rem >> i) & 1) != 0) rem ^= 0x537 << (i - 10);
            int bits = ((data << 10) | rem) ^ 0x5412;
            for (i = 0; i <= 5; i++) SetFunction(modules, function, 8, i, ((bits >> i) & 1) != 0);
            SetFunction(modules, function, 8, 7, ((bits >> 6) & 1) != 0);
            SetFunction(modules, function, 8, 8, ((bits >> 7) & 1) != 0);
            SetFunction(modules, function, 7, 8, ((bits >> 8) & 1) != 0);
            for (i = 9; i < 15; i++) SetFunction(modules, function, 14 - i, 8, ((bits >> i) & 1) != 0);
            for (i = 0; i < 8; i++) SetFunction(modules, function, Size - 1 - i, 8, ((bits >> i) & 1) != 0);
            for (i = 8; i < 15; i++) SetFunction(modules, function, 8, Size - 15 + i, ((bits >> i) & 1) != 0);
            SetFunction(modules, function, 8, Size - 8, true);
        }

        private static void DrawVersionBits(bool[,] modules, bool[,] function)
        {
            int rem = Version;
            int i;
            for (i = 0; i < 12; i++) rem = (rem << 1) ^ (((rem >> 11) & 1) * 0x1F25);
            int bits = (Version << 12) | rem;
            for (i = 0; i < 18; i++)
            {
                bool dark = ((bits >> i) & 1) != 0;
                int a = Size - 11 + (i % 3);
                int b = i / 3;
                SetFunction(modules, function, a, b, dark);
                SetFunction(modules, function, b, a, dark);
            }
        }

        private static void DrawCodewords(bool[,] modules, bool[,] function, byte[] codewords, int mask)
        {
            int bitIndex = 0;
            bool upward = true;
            int right;
            for (right = Size - 1; right >= 1; right -= 2)
            {
                if (right == 6) right = 5;
                int vert;
                for (vert = 0; vert < Size; vert++)
                {
                    int y = upward ? Size - 1 - vert : vert;
                    int j;
                    for (j = 0; j < 2; j++)
                    {
                        int x = right - j;
                        if (function[y, x]) continue;
                        bool dark = false;
                        if (bitIndex < codewords.Length * 8)
                            dark = ((codewords[bitIndex >> 3] >> (7 - (bitIndex & 7))) & 1) != 0;
                        bitIndex++;
                        if (((x + y) & 1) == 0) dark = !dark; // mask 0
                        modules[y, x] = dark;
                    }
                }
                upward = !upward;
            }
        }

        private static void SetFunction(bool[,] modules, bool[,] function, int x, int y, bool dark)
        {
            if (x < 0 || y < 0 || x >= Size || y >= Size) return;
            modules[y, x] = dark;
            function[y, x] = true;
        }
    }
}
