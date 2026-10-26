using System;
using System.Collections;
using System.IO;
using MeshPDACE.Core;

class CheckA117Storage
{
    static int checks;
    static void Check(bool ok, string name) { if (!ok) throw new Exception(name); checks++; }
    sealed class BrokenRows : IEnumerable
    {
        public IEnumerator GetEnumerator() { yield return "partial"; throw new IOException("Synthetic write failure"); }
    }
    static void FailPromotion(string source, string destination)
    { if (source.EndsWith(".new")) throw new IOException("Synthetic rename failure"); File.Move(source, destination); }
    static void FailRollback(string source, string destination)
    { if (source.EndsWith(".new") || (source.EndsWith(".previous") && destination.EndsWith(".txt"))) throw new IOException("Synthetic rollback failure"); File.Move(source, destination); }
    static void Main()
    {
        string root = Path.GetFullPath("tmp");
        string folder = Path.Combine(root, "a117-storage-" + Guid.NewGuid().ToString("N"));
        if (!Path.GetFullPath(folder).StartsWith(root + Path.DirectorySeparatorChar)) throw new Exception("Invalid fixture path");
        Directory.CreateDirectory(folder);
        string file = Path.Combine(folder, "synthetic-contacts.txt");
        string header = "ContactId\tAlias\tRoute\tPath\tHardware\tTime\tPayload";
        ArrayList rows = new ArrayList(); rows.Add("synthetic-one"); rows.Add("synthetic-two");
        File.WriteAllText(file, "original complete snapshot");
        try
        {
            bool failed = false;
            try { SafeTextSnapshot.Write(file, header, new BrokenRows()); } catch (IOException) { failed = true; }
            Check(failed && File.ReadAllText(file) == "original complete snapshot", "partial staging preserves original");
            Check(!File.Exists(file + ".new"), "partial staging removed");
            failed = false;
            try { SafeTextSnapshot.WriteWithMove(file, header, rows, FailPromotion); } catch (IOException) { failed = true; }
            Check(failed && File.ReadAllText(file) == "original complete snapshot", "rename failure restores original");
            SafeTextSnapshot.Write(file, header, rows);
            Check(File.ReadAllLines(file).Length == 3, "complete snapshot promoted");
            Check(File.ReadAllText(file + ".previous") == "original complete snapshot", "old snapshot retained");
            string first = File.ReadAllText(file); rows.Add("synthetic-three");
            SafeTextSnapshot.Write(file, header, rows);
            Check(File.ReadAllText(file + ".previous") == first, "newest rollback retained");
            Check(File.ReadAllText(file + ".previous2") == "original complete snapshot", "second rollback retained");
            string second = File.ReadAllText(file);
            failed = false;
            try { SafeTextSnapshot.Write(file, header, new string[] { "bad\nrow" }); } catch (InvalidDataException) { failed = true; }
            Check(failed && File.ReadAllText(file) == second, "multiline record refused without truncating original");
            File.WriteAllText(file, "");
            Check(SafeTextSnapshot.Find(file, "ContactId\t") == file + ".previous", "empty primary uses readable backup");
            File.WriteAllText(file, "wrong header");
            Check(SafeTextSnapshot.Find(file, "ContactId\t") == file + ".previous", "invalid header uses readable backup");
            File.Delete(file);
            Check(SafeTextSnapshot.Find(file, "ContactId\t") == file + ".previous", "interrupted promotion uses backup");
            File.WriteAllText(file + ".previous", "broken");
            failed = false;
            try { SafeTextSnapshot.Find(file, "ContactId\t"); } catch (IOException) { failed = true; }
            Check(failed, "unreadable snapshots cannot become a successful empty load");
            File.WriteAllText(file, second);
            failed = false;
            try { SafeTextSnapshot.WriteWithMove(file, header, rows, FailRollback); } catch (IOException) { failed = true; }
            Check(failed && !File.Exists(file) && File.ReadAllText(file + ".previous") == second, "failed rollback still retains recoverable original");
            Check(SafeTextSnapshot.Find(file, "ContactId\t") == file + ".previous", "rollback recovery selects complete original");
            Console.WriteLine("A117 storage: " + checks + " synthetic assertions passed.");
        }
        finally { if (Path.GetFullPath(folder).StartsWith(root + Path.DirectorySeparatorChar)) Directory.Delete(folder, true); }
    }
}
