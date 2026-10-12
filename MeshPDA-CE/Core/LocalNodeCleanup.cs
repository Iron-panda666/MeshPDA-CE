using System;
using System.Collections;
using System.IO;
using System.Text;

namespace MeshPDACE.Core
{
    public sealed class LocalCleanupEntry
    {
        public object Key;
        public bool Favorite;
        public bool OwnNode;
        public string StoreRow;
    }

    public sealed class LocalCleanupPlan
    {
        public readonly ArrayList Kept = new ArrayList();
        public readonly ArrayList Removed = new ArrayList();

        public static LocalCleanupPlan Build(ArrayList entries)
        {
            LocalCleanupPlan plan = new LocalCleanupPlan();
            Hashtable seen = new Hashtable();
            foreach (LocalCleanupEntry entry in entries)
            {
                if (entry == null || entry.Key == null || entry.StoreRow == null || seen.Contains(entry.Key))
                    throw new InvalidOperationException("Invalid or duplicate cleanup entry.");
                seen[entry.Key] = true;
                (entry.Favorite || entry.OwnNode ? plan.Kept : plan.Removed).Add(entry);
            }
            return plan;
        }

        public ArrayList KeptRows()
        {
            ArrayList rows = new ArrayList();
            foreach (LocalCleanupEntry entry in Kept) rows.Add(entry.StoreRow);
            return rows;
        }
    }

    public static class LocalCleanupSnapshot
    {
        internal delegate void MoveFile(string source, string destination);
        // Caller commits its RAM/view changes only after this completes. A
        // failed staging write cannot truncate the original contact/node file.
        public static string Write(string file, string header, IEnumerable rows)
        {
            return WriteWithMove(file, header, rows, File.Move);
        }

        // A focused fault-injection seam verifies promotion/rollback failures
        // without exercising destructive UI actions on a user's contact store.
        internal static string WriteWithMove(string file, string header, IEnumerable rows, MoveFile move)
        {
            string staged = file + ".clear-new";
            string backup = file + ".before-clear-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString();
            bool moved = false;
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            try
            {
                using (StreamWriter writer = new StreamWriter(staged, false, Encoding.UTF8))
                {
                    writer.WriteLine(header);
                    foreach (string row in rows) writer.WriteLine(row);
                }
                if (File.Exists(file)) { move(file, backup); moved = true; }
                try { move(staged, file); }
                catch
                {
                    if (moved && !File.Exists(file))
                    {
                        try { move(backup, file); }
                        catch (Exception restoreError) { throw new IOException("Could not restore the local snapshot. Backup retained: " + backup, restoreError); }
                    }
                    throw;
                }
                return moved ? backup : "";
            }
            catch
            {
                try { if (File.Exists(staged)) File.Delete(staged); } catch { }
                throw;
            }
        }
    }
}
