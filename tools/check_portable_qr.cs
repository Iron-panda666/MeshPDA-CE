using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using ZXing;
using MeshPDACE.Core;

internal static class PortableQrChecks
{
    private static int assertions;
    private static string root;
    private static readonly string Contact = "meshcore://contact/add?name=Synthetic%20test&public_key=" + new string('a', 64) + "&type=1";
    private sealed class DelayedSource : ScanSource
    {
        public int Ticket;
        public override string Name { get { return "Synthetic delayed source"; } }
        public override void Start() { Ticket = Begin(); }
        public void Emit(int ticket) { Complete(ticket, new ScanTextEventArgs("synthetic")); }
        public void EmitFailure(int ticket) { Fail(ticket, "synthetic failure"); }
        public void EmitCancellation(int ticket) { Cancel(ticket); }
    }
    private static void Check(bool pass, string name) { if (!pass) throw new Exception(name); assertions++; }
    private static string Image(string name, string text, BarcodeFormat format, int width, int height)
    {
        BarcodeWriter writer = new BarcodeWriter();
        writer.Format = format;
        writer.Options.Width = width; writer.Options.Height = height; writer.Options.Margin = 8;
        string path = Path.Combine(root, name + ".png");
        using (Bitmap bitmap = writer.Write(text)) bitmap.Save(path, ImageFormat.Png);
        return path;
    }
    private static void Reject(BarcodeDecoder decoder, string path, string message)
    {
        try { decoder.DecodeFile(path, BarcodeDecodeMode.QrOnly, null); throw new Exception("Expected rejection: " + path); }
        catch (InvalidDataException ex) { Check(ex.Message.IndexOf(message, StringComparison.OrdinalIgnoreCase) >= 0, ex.Message); }
    }
    public static int Main(string[] args)
    {
        try
        {
            root = Path.GetFullPath(args[0]); Directory.CreateDirectory(root);
            BarcodeDecoder decoder = new BarcodeDecoder();
            string qr = Image("contact", Contact, BarcodeFormat.QR_CODE, 280, 280);
            DecodedBarcode result = decoder.DecodeFile(qr, BarcodeDecodeMode.QrOnly, null);
            Check(result.Text == Contact && result.Format == BarcodeFormat.QR_CODE, "Contact QR payload/format");
            foreach (ImageFormat imageFormat in new ImageFormat[] { ImageFormat.Jpeg, ImageFormat.Bmp })
            {
                string alternate = Path.Combine(root, imageFormat.ToString() + ".img");
                using (Bitmap image = new Bitmap(qr)) image.Save(alternate, imageFormat);
                Check(decoder.DecodeFile(alternate, BarcodeDecodeMode.QrOnly, null).Text == Contact, "Header and decoder " + imageFormat);
            }
            string contrast = Path.Combine(root, "low-contrast.png");
            using (Bitmap image = new Bitmap(qr))
            {
                for (int y = 0; y < image.Height; y++) for (int x = 0; x < image.Width; x++)
                    image.SetPixel(x, y, image.GetPixel(x, y).R < 128 ? Color.FromArgb(110, 110, 110) : Color.FromArgb(145, 145, 145));
                image.Save(contrast, ImageFormat.Png);
            }
            Check(decoder.DecodeFile(contrast, BarcodeDecodeMode.QrOnly, null).Text == Contact, "Low contrast QR");
            string other = Image("other", "This is not a MeshCore contact", BarcodeFormat.QR_CODE, 220, 220);
            Check(decoder.DecodeFile(other, BarcodeDecodeMode.QrOnly, null).Text == "This is not a MeshCore contact", "Decoder separates text from contact validation");
            foreach (BarcodeFormat format in new BarcodeFormat[] { BarcodeFormat.CODE_128, BarcodeFormat.EAN_13 })
            {
                string text = format == BarcodeFormat.EAN_13 ? "5901234123457" : "SYNTHETIC-128";
                string path = Image(format.ToString(), text, format, 400, 100);
                result = decoder.DecodeFile(path, BarcodeDecodeMode.SupportedFormats, null);
                Check(result.Text == text && result.Format == format, "Extended format " + format);
                Reject(decoder, path, "No readable code");
            }
            string rotated = Path.Combine(root, "rotated.png");
            using (Bitmap bitmap = new Bitmap(qr)) { bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone); bitmap.Save(rotated, ImageFormat.Png); }
            Check(decoder.DecodeFile(rotated, BarcodeDecodeMode.QrOnly, null).Text == Contact, "Rotated QR");
            string small = Image("small", Contact, BarcodeFormat.QR_CODE, 130, 130);
            Check(decoder.DecodeFile(small, BarcodeDecodeMode.QrOnly, null).Text == Contact, "Small readable QR");
            string blurred = Path.Combine(root, "blurred.png");
            using (Bitmap original = new Bitmap(qr))
            using (Bitmap reduced = new Bitmap(72, 72))
            using (Bitmap target = new Bitmap(280, 280))
            {
                using (Graphics g = Graphics.FromImage(reduced)) { g.InterpolationMode = InterpolationMode.HighQualityBilinear; g.DrawImage(original, 0, 0, 72, 72); }
                using (Graphics g = Graphics.FromImage(target)) { g.InterpolationMode = InterpolationMode.HighQualityBilinear; g.DrawImage(reduced, 0, 0, 280, 280); }
                target.Save(blurred, ImageFormat.Png);
            }
            try { Check(decoder.DecodeFile(blurred, BarcodeDecodeMode.QrOnly, null).Text == Contact, "Blurred image must not produce wrong text"); }
            catch (InvalidDataException) { Check(true, "Unreadable blur rejects safely"); }
            string multi = Path.Combine(root, "multiple.png");
            using (Bitmap canvas = new Bitmap(580, 290))
            using (Bitmap first = new Bitmap(qr))
            using (Bitmap second = new Bitmap(other))
            {
                using (Graphics g = Graphics.FromImage(canvas)) { g.Clear(Color.White); g.DrawImage(first, 0, 0, 280, 280); g.DrawImage(second, 300, 0, 280, 280); }
                canvas.Save(multi, ImageFormat.Png);
            }
            Reject(decoder, multi, "More than one");
            string huge = Path.Combine(root, "eight-megapixels.png");
            using (Bitmap bitmap = new Bitmap(4000, 2000)) { using (Graphics g = Graphics.FromImage(bitmap)) g.Clear(Color.White); bitmap.Save(huge, ImageFormat.Png); }
            Check(BarcodeImageHeader.Read(huge).Width == 4000, "8MP header without decoding");
            Reject(decoder, huge, "too large");
            decoder.MemoryBudgetBytes = 1024;
            Reject(decoder, qr, "too large");
            decoder.MemoryBudgetBytes = 6L * 1024 * 1024;
            try { decoder.DecodeFile(qr, BarcodeDecodeMode.QrOnly, delegate { return true; }); throw new Exception("Cancellation ignored"); }
            catch (ScanCancelledException) { Check(true, "Cancellation before allocation"); }
            byte[] png = File.ReadAllBytes(huge);
            png[16] = 127; png[17] = 255; png[18] = 255; png[19] = 255;
            string overflow = Path.Combine(root, "invalid-dimensions.png"); File.WriteAllBytes(overflow, png);
            Reject(decoder, overflow, "dimensions");
            string truncated = Path.Combine(root, "truncated.jpg"); File.WriteAllBytes(truncated, new byte[] { 255, 216, 255 });
            Reject(decoder, truncated, "truncated");
            for (int n = 0; n < 4; n++) Check(decoder.DecodeFile(qr, BarcodeDecodeMode.QrOnly, null).Text == Contact, "Repeated disposal " + n);
            ScanTextSession session = new ScanTextSession();
            for (int n = 0; n < Contact.Length; n++) { session.Change(Contact.Substring(0, n + 1)); Check(!session.CanImport, "Partial input cannot import " + n); }
            int checkedRevision = session.Revision;
            session.Accept(checkedRevision);
            Check(session.CanImport, "Explicit validation arms Import");
            session.Change(Contact + "&name=late");
            Check(!session.CanImport && !session.Matches(checkedRevision, Contact), "Late wedge edit invalidates preview and confirmation");
            try { session.Accept(checkedRevision); throw new Exception("Stale preview accepted"); }
            catch (InvalidOperationException) { Check(true, "Stale validation rejects"); }
            session.Change(new string('a', ScanTextSession.MaximumTextLength + 1));
            try { session.Accept(session.Revision); throw new Exception("Oversize input accepted"); }
            catch (InvalidOperationException) { Check(true, "Oversize text rejects"); }
            int completed = 0, failed = 0, cancelled = 0;
            DelayedSource source = new DelayedSource();
            source.TextScanned += delegate { completed++; };
            source.Failed += delegate { failed++; };
            source.Cancelled += delegate { cancelled++; };
            source.Start(); int firstTicket = source.Ticket;
            source.Stop(); source.Emit(firstTicket); source.EmitFailure(firstTicket); source.EmitCancellation(firstTicket);
            Check(completed == 0 && failed == 0 && cancelled == 0, "Stop suppresses late source callbacks");
            source.Start(); int nextTicket = source.Ticket;
            source.Emit(firstTicket); source.Emit(nextTicket);
            Check(completed == 1, "Restart rejects the previous generation");
            source.Dispose(); source.Emit(nextTicket); source.EmitFailure(nextTicket); source.EmitCancellation(nextTicket);
            Check(completed == 1 && failed == 0 && cancelled == 0, "Dispose suppresses callbacks");
            try { source.Start(); throw new Exception("Disposed source restarted"); }
            catch (ObjectDisposedException) { Check(true, "Disposed source cannot restart"); }
            using (KeyboardScanSource keyboard = new KeyboardScanSource(delegate { return Contact; }))
            {
                string text = null;
                keyboard.TextScanned += delegate(object sender, ScanTextEventArgs e) { text = e.Text; Check(!e.HasFormat, "Text source does not invent barcode format"); };
                Check(text == null, "Keyboard source waits for explicit Start");
                keyboard.Start(); Check(text == Contact, "Keyboard source returns current text");
            }
            using (CameraScanSource camera = new CameraScanSource(decoder))
            {
                if (!camera.IsAvailable)
                {
                    string error = null;
                    camera.Failed += delegate(object sender, ScanFailureEventArgs e) { error = e.Message; };
                    camera.Start(); Check(error != null && error.IndexOf("Image file") >= 0, "Missing camera offers file import without throwing");
                }
            }
            // Invoke the unchanged production parser from the built app; never create a MainForm.
            Assembly app = Assembly.LoadFrom(args[1]);
            MethodInfo parse = app.GetType("MeshPDACE.MainForm").GetMethod("ParseMeshCoreContactQr", BindingFlags.NonPublic | BindingFlags.Static);
            Check(parse.Invoke(null, new object[] { Contact }) != null, "Production parser accepts contact");
            foreach (string invalid in new string[] { "not a contact", "meshcore://contact/add?name=unfinished", Contact.Replace("type=1", "type=9") })
            {
                try { parse.Invoke(null, new object[] { invalid }); throw new Exception("Bad contact accepted"); }
                catch (TargetInvocationException) { Check(true, "Production parser rejects invalid contact"); }
            }
            Console.WriteLine("PASS: " + assertions + " decoder/header/input/production-parser assertions. Desktop execution; CE memory/device acceptance remains separate.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
