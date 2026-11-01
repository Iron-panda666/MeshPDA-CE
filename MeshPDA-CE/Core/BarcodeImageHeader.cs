using System;
using System.IO;

namespace MeshPDACE.Core
{
    internal sealed class BarcodeImageHeader
    {
        public readonly int Width;
        public readonly int Height;
        public readonly string Kind;
        private BarcodeImageHeader(int width, int height, string kind)
        {
            if (width <= 0 || height <= 0 || width > 32768 || height > 32768)
                throw new InvalidDataException("Invalid or unsupported image dimensions.");
            Width = width; Height = height; Kind = kind;
        }

        public long EstimatedWorkingBytes
        {
            // Bitmap, luminance/rotations, binarizer and a bounded retry buffer.
            get { return checked((long)Width * Height * 16L + 512L * 1024L); }
        }

        public static BarcodeImageHeader Read(string path)
        {
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                return Read(stream);
        }

        public static BarcodeImageHeader Read(Stream stream)
        {
            // The caller owns this stream and keeps it locked through pixel decoding.
            BinaryReader reader = new BinaryReader(stream);
            stream.Position = 0;
            {
                if (stream.Length < 24 || stream.Length > 16L * 1024L * 1024L)
                    throw new InvalidDataException("Image file is empty, truncated or larger than 16 MB.");
                byte[] head = reader.ReadBytes(24);
                if (head[0] == 137 && head[1] == 80 && head[2] == 78 && head[3] == 71 &&
                    head[4] == 13 && head[5] == 10 && head[6] == 26 && head[7] == 10)
                {
                    if (Big(head, 8) != 13 || head[12] != 'I' || head[13] != 'H' || head[14] != 'D' || head[15] != 'R')
                        throw new InvalidDataException("Invalid PNG header.");
                    return new BarcodeImageHeader(Big(head, 16), Big(head, 20), "PNG");
                }
                if (head[0] == 'B' && head[1] == 'M')
                {
                    stream.Position = 14;
                    uint headerSize = reader.ReadUInt32();
                    if (headerSize == 12)
                        return new BarcodeImageHeader(reader.ReadUInt16(), reader.ReadUInt16(), "BMP");
                    if (headerSize < 40 || headerSize > 124 || stream.Length < 54)
                        throw new InvalidDataException("Unsupported BMP header.");
                    int width = reader.ReadInt32(), height = reader.ReadInt32();
                    if (height == Int32.MinValue) throw new InvalidDataException("Invalid BMP height.");
                    return new BarcodeImageHeader(width, Math.Abs(height), "BMP");
                }
                if (head[0] == 255 && head[1] == 216)
                {
                    stream.Position = 2;
                    for (int segment = 0; segment < 256 && stream.Position < 256 * 1024; segment++)
                    {
                        if (reader.ReadByte() != 255) throw new InvalidDataException("Invalid JPEG marker.");
                        int marker;
                        do { marker = reader.ReadByte(); } while (marker == 255 && stream.Position < 256 * 1024);
                        if (marker == 217 || marker == 218) break;
                        if (marker == 1 || (marker >= 208 && marker <= 215)) continue;
                        int length = (reader.ReadByte() << 8) | reader.ReadByte();
                        if (length < 2 || stream.Position + length - 2 > stream.Length || stream.Position + length - 2 > 256 * 1024)
                            throw new InvalidDataException("Invalid or excessive JPEG metadata.");
                        bool frame = marker >= 192 && marker <= 207 && marker != 196 && marker != 200 && marker != 204;
                        if (frame)
                        {
                            if (length < 8) throw new InvalidDataException("Truncated JPEG frame.");
                            reader.ReadByte();
                            int height = (reader.ReadByte() << 8) | reader.ReadByte();
                            int width = (reader.ReadByte() << 8) | reader.ReadByte();
                            return new BarcodeImageHeader(width, height, "JPEG");
                        }
                        stream.Position += length - 2;
                    }
                    throw new InvalidDataException("JPEG dimensions were not found within the safe header limit.");
                }
                throw new InvalidDataException("Choose a JPEG, PNG or BMP image.");
            }
        }

        private static int Big(byte[] data, int offset)
        {
            uint value = ((uint)data[offset] << 24) | ((uint)data[offset + 1] << 16) |
                         ((uint)data[offset + 2] << 8) | data[offset + 3];
            if (value > Int32.MaxValue) throw new InvalidDataException("Image dimensions overflow.");
            return (int)value;
        }
    }
}
