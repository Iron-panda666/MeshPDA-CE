using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using ZXing;

namespace MeshPDACE.Core
{
    internal sealed class ScanTextEventArgs : EventArgs
    {
        public readonly string Text;
        public readonly bool HasFormat;
        public readonly BarcodeFormat Format;
        public ScanTextEventArgs(string text) { Text = text; HasFormat = false; }
        public ScanTextEventArgs(DecodedBarcode result) { Text = result.Text; Format = result.Format; HasFormat = true; }
    }
    internal sealed class ScanFailureEventArgs : EventArgs
    {
        public readonly string Message;
        public ScanFailureEventArgs(string message) { Message = message; }
    }
    internal interface IScanSource : IDisposable
    {
        string Name { get; }
        bool IsAvailable { get; }
        event EventHandler<ScanTextEventArgs> TextScanned;
        event EventHandler<ScanFailureEventArgs> Failed;
        event EventHandler Cancelled;
        void Start();
        void Stop();
    }
    internal delegate string ReadScanText();

    internal abstract class ScanSource : IScanSource
    {
        private readonly object sync = new object();
        private int generation;
        private bool disposed;
        public abstract string Name { get; }
        public virtual bool IsAvailable { get { return true; } }
        public event EventHandler<ScanTextEventArgs> TextScanned;
        public event EventHandler<ScanFailureEventArgs> Failed;
        public event EventHandler Cancelled;
        public abstract void Start();
        protected int Begin()
        {
            lock (sync)
            {
                if (disposed) throw new ObjectDisposedException(Name);
                return ++generation;
            }
        }
        protected bool IsStopped(int ticket) { lock (sync) { return disposed || ticket != generation; } }
        protected void Complete(int ticket, ScanTextEventArgs value)
        {
            if (IsStopped(ticket)) return;
            EventHandler<ScanTextEventArgs> callback = TextScanned;
            if (callback != null) callback(this, value);
        }
        protected void Fail(int ticket, string message)
        {
            if (IsStopped(ticket)) return;
            EventHandler<ScanFailureEventArgs> callback = Failed;
            if (callback != null) callback(this, new ScanFailureEventArgs(message));
        }
        protected void Cancel(int ticket)
        {
            if (IsStopped(ticket)) return;
            EventHandler callback = Cancelled;
            if (callback != null) callback(this, EventArgs.Empty);
        }
        public virtual void Stop() { lock (sync) { generation++; } }
        public void Dispose() { lock (sync) { disposed = true; generation++; } }
    }
    internal sealed class KeyboardScanSource : ScanSource
    {
        private readonly ReadScanText read;
        public KeyboardScanSource(ReadScanText readText) { read = readText; }
        public override string Name { get { return "Text / ScanWedge"; } }
        public override void Start()
        {
            int ticket = Begin();
            Complete(ticket, new ScanTextEventArgs(read()));
        }
    }
    internal sealed class ClipboardScanSource : ScanSource
    {
        public override string Name { get { return "Clipboard"; } }
        public override void Start()
        {
            int ticket = Begin();
            try
            {
                IDataObject data = Clipboard.GetDataObject();
                string text = data == null ? null : data.GetData(DataFormats.Text) as string;
                if (String.IsNullOrEmpty(text)) { Fail(ticket, "The clipboard contains no text. Paste or type the contact text instead."); return; }
                Complete(ticket, new ScanTextEventArgs(text));
            }
            catch (Exception) { Fail(ticket, "Clipboard text is unavailable. Paste or type the contact text instead."); }
        }
    }
    internal abstract class ImageScanSource : ScanSource
    {
        private readonly BarcodeDecoder decoder;
        protected ImageScanSource(BarcodeDecoder value) { decoder = value; }
        protected void Decode(string path, int ticket, string ownedTemporaryFile)
        {
            Thread worker = new Thread(delegate()
            {
                try
                {
                    DecodedBarcode result = decoder.DecodeFile(path, BarcodeDecodeMode.QrOnly, delegate { return IsStopped(ticket); });
                    Complete(ticket, new ScanTextEventArgs(result));
                }
                catch (ScanCancelledException) { Cancel(ticket); }
                catch (Exception ex) { Fail(ticket, ex.Message); }
                finally { DeleteOwned(ownedTemporaryFile); }
            });
            // Keep the worker compatible with CF runtimes that omit IsBackground.
            worker.Start();
        }
        protected static void DeleteOwned(string path)
        {
            if (!String.IsNullOrEmpty(path)) { try { if (File.Exists(path)) File.Delete(path); } catch { } }
        }
    }
    internal sealed class ImageFileScanSource : ImageScanSource
    {
        public ImageFileScanSource(BarcodeDecoder decoder) : base(decoder) { }
        public override string Name { get { return "Image file"; } }
        public override void Start()
        {
            int ticket = Begin();
            try
            {
                using (OpenFileDialog picker = new OpenFileDialog())
                {
                    picker.Filter = "Images (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*";
                    if (picker.ShowDialog() != DialogResult.OK) { Cancel(ticket); return; }
                    Decode(picker.FileName, ticket, null);
                }
            }
            catch (Exception ex) { Fail(ticket, "Could not open an image file. " + ex.Message); }
        }
    }
    internal sealed class CameraScanSource : ImageScanSource
    {
        public CameraScanSource(BarcodeDecoder decoder) : base(decoder) { }
        public override string Name { get { return "Camera (if available)"; } }
        public override bool IsAvailable
        {
            get { try { return CameraType() != null; } catch { return false; } }
        }
        private static Type CameraType()
        {
            return Type.GetType("Microsoft.WindowsMobile.Forms.CameraCaptureDialog, Microsoft.WindowsMobile.Forms", false);
        }
        public override void Start()
        {
            int ticket = Begin();
            object camera = null;
            string ownedPath = null;
            bool queued = false;
            try
            {
                Type type = CameraType();
                if (type == null) { Fail(ticket, "Camera capture is unavailable. Select Image file instead."); return; }
                camera = Activator.CreateInstance(type);
                string filename = "MeshPDA-QR-" + Guid.NewGuid().ToString("N") + ".jpg";
                string candidatePath = Path.Combine(Path.GetTempPath(), filename);
                if (File.Exists(candidatePath)) throw new IOException("Temporary image name is already in use.");
                ownedPath = candidatePath;
                Set(type, camera, "Title", "Capture a MeshCore contact QR");
                Set(type, camera, "InitialDirectory", Path.GetTempPath());
                Set(type, camera, "DefaultFileName", filename);
                Set(type, camera, "Resolution", new Size(640, 480));
                PropertyInfo mode = type.GetProperty("Mode");
                if (mode != null && mode.CanWrite && mode.PropertyType.IsEnum)
                    mode.SetValue(camera, Enum.Parse(mode.PropertyType, "Still", true), null);
                MethodInfo show = type.GetMethod("ShowDialog", new Type[0]);
                if (show == null) throw new InvalidOperationException("Camera dialog cannot be opened.");
                object response = show.Invoke(camera, null);
                if (response == null || response.ToString() != "OK") { Cancel(ticket); return; }
                PropertyInfo file = type.GetProperty("FileName");
                string path = file == null ? null : file.GetValue(camera, null) as string;
                if (String.IsNullOrEmpty(path)) path = ownedPath;
                if (!File.Exists(path)) throw new IOException("The camera did not return an image.");
                // Delete only the unique path we requested, never a vendor-returned user file.
                Decode(path, ticket, ownedPath);
                queued = true;
            }
            catch (Exception ex)
            {
                Exception actual = ex is TargetInvocationException && ex.InnerException != null ? ex.InnerException : ex;
                Fail(ticket, "Camera capture failed. Select Image file instead. " + actual.Message);
            }
            finally
            {
                if (camera is IDisposable) { try { ((IDisposable)camera).Dispose(); } catch { } }
                if (!queued) DeleteOwned(ownedPath);
            }
        }
        private static void Set(Type type, object instance, string name, object value)
        {
            PropertyInfo property = type.GetProperty(name);
            if (property != null && property.CanWrite && property.PropertyType.IsInstanceOfType(value))
                property.SetValue(instance, value, null);
        }
    }
}
