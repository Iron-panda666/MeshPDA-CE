using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using ZXing;

namespace MeshPDACE.Core
{
    internal delegate bool ScanCancelled();
    internal sealed class ScanCancelledException : Exception { }
    internal enum BarcodeDecodeMode { QrOnly, SupportedFormats }

    internal sealed class DecodedBarcode
    {
        public readonly string Text;
        public readonly BarcodeFormat Format;
        public DecodedBarcode(string text, BarcodeFormat format) { Text = text; Format = format; }
    }

    internal sealed class BarcodeDecoder
    {
        private readonly object decodeGate = new object();
        public long MemoryBudgetBytes = 6L * 1024L * 1024L;

        public DecodedBarcode DecodeFile(string path, BarcodeDecodeMode mode, ScanCancelled cancelled)
        {
            // Switching sources may leave a cancelled attempt finishing in the background.
            lock (decodeGate) { return DecodeFileCore(path, mode, cancelled); }
        }

        private DecodedBarcode DecodeFileCore(string path, BarcodeDecodeMode mode, ScanCancelled cancelled)
        {
            try
            {
                CheckCancelled(cancelled);
                using (FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                BarcodeImageHeader header = BarcodeImageHeader.Read(input);
                if (header.EstimatedWorkingBytes > MemoryBudgetBytes)
                    throw new InvalidDataException("Image is too large for the PDA memory budget. Use a smaller image, about 640 x 480. Safe reduced decoding is not available in this build.");
                // Preflight and decode use the same file identity; deny writes while loading.
                input.Position = 0;
                using (Bitmap bitmap = new Bitmap(input))
                {
                    if (bitmap.Width != header.Width || bitmap.Height != header.Height)
                        throw new InvalidDataException("Image dimensions changed or the file header is inconsistent.");
                    BarcodeReader reader = new BarcodeReader();
                    reader.AutoRotate = true;
                    reader.Options.TryInverted = true;
                    reader.Options.PossibleFormats = Formats(mode);
                    LuminanceSource luminance = new BitmapLuminanceSource(bitmap);
                    for (int attempt = 0; attempt < 2; attempt++)
                    {
                        CheckCancelled(cancelled);
                        reader.Options.TryHarder = attempt != 0;
                        LuminanceSource prepared = attempt == 0 ? luminance : Normalize(luminance, cancelled);
                        Result[] results = reader.DecodeMultiple(prepared);
                        if (results != null && results.Length > 1)
                            throw new InvalidDataException("More than one code was found. Crop the image to one code and try again.");
                        if (results != null && results.Length == 1 && !String.IsNullOrEmpty(results[0].Text))
                        {
                            CheckCancelled(cancelled);
                            return new DecodedBarcode(results[0].Text, results[0].BarcodeFormat);
                        }
                    }
                }
                }
                throw new InvalidDataException("No readable code found. Use a larger, sharper, high-contrast code with better light, or move closer.");
            }
            catch (OutOfMemoryException)
            {
                throw new InvalidDataException("Not enough free PDA memory. Close other apps and choose a smaller image.");
            }
            catch (EndOfStreamException) { throw new InvalidDataException("Image file is truncated. Choose another JPEG, PNG or BMP."); }
            catch (ArgumentException) { throw new InvalidDataException("This image cannot be decoded on the device. Choose another JPEG, PNG or BMP."); }
        }

        private static LuminanceSource Normalize(LuminanceSource source, ScanCancelled cancelled)
        {
            byte[] matrix = source.Matrix;
            int minimum = 255, maximum = 0;
            for (int i = 0; i < matrix.Length; i++)
            {
                if ((i & 4095) == 0) CheckCancelled(cancelled);
                if (matrix[i] < minimum) minimum = matrix[i];
                if (matrix[i] > maximum) maximum = matrix[i];
            }
            if (maximum <= minimum || (minimum == 0 && maximum == 255)) return source;
            byte[] normalized = new byte[matrix.Length];
            for (int i = 0; i < matrix.Length; i++)
            {
                if ((i & 4095) == 0) CheckCancelled(cancelled);
                normalized[i] = (byte)((matrix[i] - minimum) * 255 / (maximum - minimum));
            }
            return new RGBLuminanceSource(normalized, source.Width, source.Height, RGBLuminanceSource.BitmapFormat.Gray8);
        }

        private static List<BarcodeFormat> Formats(BarcodeDecodeMode mode)
        {
            List<BarcodeFormat> formats = new List<BarcodeFormat>();
            formats.Add(BarcodeFormat.QR_CODE);
            if (mode == BarcodeDecodeMode.SupportedFormats)
            {
                BarcodeFormat[] extra = { BarcodeFormat.CODE_128, BarcodeFormat.CODE_39, BarcodeFormat.CODE_93,
                    BarcodeFormat.EAN_8, BarcodeFormat.EAN_13, BarcodeFormat.UPC_A, BarcodeFormat.UPC_E,
                    BarcodeFormat.ITF, BarcodeFormat.CODABAR, BarcodeFormat.DATA_MATRIX, BarcodeFormat.PDF_417, BarcodeFormat.AZTEC };
                formats.AddRange(extra);
            }
            return formats;
        }

        private static void CheckCancelled(ScanCancelled cancelled)
        {
            if (cancelled != null && cancelled()) throw new ScanCancelledException();
        }
    }
}
