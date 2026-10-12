using System;
using System.Collections;
using System.IO;
using System.Text;
using MeshPDACE.Core;

class CheckLocalNodeCleanup
{
    static void Check(bool value, string name) { if (!value) throw new Exception(name); }
    static LocalCleanupEntry Entry(object key, bool favorite, bool own, string row)
    { LocalCleanupEntry e = new LocalCleanupEntry(); e.Key = key; e.Favorite = favorite; e.OwnNode = own; e.StoreRow = row; return e; }
    static string Enc(string value) { return Convert.ToBase64String(Encoding.UTF8.GetBytes(value)); }
    static void FailPromotion(string source, string destination)
    { if (source.EndsWith(".clear-new")) throw new IOException("Injected promotion failure"); File.Move(source, destination); }
    static void FailRollback(string source, string destination)
    { if (source.EndsWith(".clear-new") || source.IndexOf(".before-clear-") >= 0) throw new IOException("Injected failure"); File.Move(source, destination); }
    sealed class BrokenRows : IEnumerable, IEnumerator
    {
        int index;
        public IEnumerator GetEnumerator() { index = 0; return this; }
        public object Current { get { return "partial-row"; } }
        public bool MoveNext() { if (index++ == 0) return true; throw new IOException("Injected staging failure"); }
        public void Reset() { index = 0; }
    }
    static void Main()
    {
        string taskRoot = Path.GetFullPath("tmp");
        string folder = Path.Combine(taskRoot, "cleanup-check-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string favoriteRow = Enc("mc:fav") + "\t" + Enc("Alias Žółć\tline\nsecond") + "\t1";
            ArrayList entries = new ArrayList();
            entries.Add(Entry("mc:fav", true, false, favoriteRow));
            entries.Add(Entry("mc:other", false, false, "other-row"));
            entries.Add(Entry("mc:self", false, true, "own-row"));
            entries.Add(Entry("mc:both", true, true, "favorite-own-row"));
            LocalCleanupPlan plan = LocalCleanupPlan.Build(entries);
            Check(entries.Count == 4 && plan.Kept.Count == 3 && plan.Removed.Count == 1, "MC plan protects favorite/own and does not mutate input");
            Check(Object.ReferenceEquals(plan.Kept[0], entries[0]), "metadata object retained");
            ArrayList mt = new ArrayList();
            mt.Add(Entry((uint)1, false, false, "remove")); mt.Add(Entry((uint)2, true, false, "fav")); mt.Add(Entry((uint)3, false, true, "own"));
            LocalCleanupPlan mtPlan = LocalCleanupPlan.Build(mt);
            Check(mtPlan.Kept.Count == 2 && mtPlan.Removed.Count == 1, "MT numeric IDs protect favorite and own");
            Check(LocalCleanupPlan.Build(new ArrayList()).Kept.Count == 0, "empty cache");
            Check(LocalCleanupPlan.Build(plan.Kept).Removed.Count == 0, "repeated cleanup is idempotent");
            ArrayList bad = (ArrayList)entries.Clone(); bad.Add(entries[0]);
            bool failed = false; try { LocalCleanupPlan.Build(bad); } catch (InvalidOperationException) { failed = true; }
            Check(failed, "duplicate keys fail before persistence");

            string file = Path.Combine(folder, "contacts.tsv"), original = "old header\nold favorite\nold nonfavorite\n";
            File.WriteAllText(file, original);
            string backup = LocalCleanupSnapshot.Write(file, "new header", plan.KeptRows());
            string[] stored = File.ReadAllLines(file);
            Check(stored.Length == 4 && stored[1] == favoriteRow && stored[2] == "own-row", "snapshot reload retains favorite metadata and own row");
            Check(Array.IndexOf(stored, "other-row") < 0, "nonfavorite absent after reload");
            Check(File.ReadAllText(backup) == original, "complete pre-clear backup retained");
            Check(!File.Exists(file + ".clear-new"), "staging consumed on success");

            File.WriteAllText(file, original);
            failed = false; try { LocalCleanupSnapshot.Write(file, "new", new BrokenRows()); } catch (IOException) { failed = true; }
            Check(failed && File.ReadAllText(file) == original, "partial staging failure never truncates original");
            Check(!File.Exists(file + ".clear-new"), "failed staging cleaned");
            using (FileStream locked = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None))
            { failed = false; try { LocalCleanupSnapshot.Write(file, "new", plan.KeptRows()); } catch (IOException) { failed = true; } Check(failed, "locked store cannot report success"); }
            Check(File.ReadAllText(file) == original, "locked store contents preserved");

            failed = false; try { LocalCleanupSnapshot.WriteWithMove(file, "new", plan.KeptRows(), FailPromotion); } catch (IOException) { failed = true; }
            Check(failed && File.ReadAllText(file) == original, "promotion failure rolls original back");
            int backups = Directory.GetFiles(folder, "contacts.tsv.before-clear-*").Length;
            failed = false; try { LocalCleanupSnapshot.WriteWithMove(file, "new", plan.KeptRows(), FailRollback); } catch (IOException ex) { failed = ex.Message.IndexOf("Backup retained:") >= 0; }
            Check(failed && !File.Exists(file), "rollback failure is explicit");
            string[] remaining = Directory.GetFiles(folder, "contacts.tsv.before-clear-*");
            Check(remaining.Length == backups + 1 && File.ReadAllText(remaining[remaining.Length - 1]).Length > 0, "rollback failure retains backup");
            Check(plan.Kept.Count == 3 && entries.Count == 4, "I/O failures do not mutate protection plan or caller models");
            Console.WriteLine("Local cleanup favorite/own-node, reload, staging, locked-file and rollback checks passed.");
        }
        finally
        {
            string resolved = Path.GetFullPath(folder);
            if (!resolved.StartsWith(taskRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new Exception("Unsafe test cleanup path");
            Directory.Delete(resolved, true);
        }
    }
}
