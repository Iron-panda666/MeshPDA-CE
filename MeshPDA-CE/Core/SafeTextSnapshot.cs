using System;
using System.Collections;
using System.IO;
using System.Text;

namespace MeshPDACE.Core
{
    // Keep the old file until the replacement is closed and checked.
    // Old SD cards deserve a safety net, just like the rest of us.
    internal static class SafeTextSnapshot
    {
        internal delegate void MoveFile(string source, string destination);

        public static void Write(string file, string header, IEnumerable rows)
        { WriteWithMove(file, header, rows, File.Move); }

        private static uint HashLine(uint hash, string line)
        {
            foreach (char c in line) hash = unchecked((hash ^ c) * 16777619);
            return unchecked((hash ^ '\n') * 16777619);
        }

        internal static void WriteWithMove(string file, string header, IEnumerable rows, MoveFile move)
        {
            string staged = file + ".new", previous = file + ".previous";
            bool movedOriginal = false;
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            try
            {
                uint expected = HashLine(2166136261, header);
                int count = 1;
                using (StreamWriter writer = new StreamWriter(staged, false, Encoding.UTF8))
                {
                    writer.WriteLine(header);
                    foreach (string row in rows)
                    {
                        if (row == null || row.IndexOf('\n') >= 0 || row.IndexOf('\r') >= 0)
                            throw new InvalidDataException("Snapshot rows must be single lines.");
                        writer.WriteLine(row); expected = HashLine(expected, row); count++;
                    }
                }
                uint actual = 2166136261; int actualCount = 0;
                using (StreamReader reader = new StreamReader(staged, Encoding.UTF8))
                {
                    string row;
                    while ((row = reader.ReadLine()) != null) { actual = HashLine(actual, row); actualCount++; }
                }
                if (actual != expected || actualCount != count)
                    throw new IOException("Snapshot readback failed; original retained.");
                if (File.Exists(file))
                {
                    // Two rollback snapshots, with the newest always at .previous.
                    if (File.Exists(previous))
                    {
                        if (File.Exists(previous + "2")) File.Delete(previous + "2");
                        move(previous, previous + "2");
                    }
                    move(file, previous); movedOriginal = true;
                }
                try { move(staged, file); }
                catch
                {
                    if (movedOriginal && !File.Exists(file))
                    {
                        try { move(previous, file); }
                        catch (Exception ex) { throw new IOException("Snapshot promotion failed; recover from " + previous, ex); }
                    }
                    throw;
                }
            }
            finally { try { if (File.Exists(staged)) File.Delete(staged); } catch { } }
        }

        public static string Find(string file, string headerPrefix)
        {
            bool found = false;
            foreach (string suffix in new string[] { "", ".previous", ".previous2" })
            {
                if (!File.Exists(file + suffix)) continue;
                found = true;
                try
                {
                    using (StreamReader reader = new StreamReader(file + suffix, Encoding.UTF8))
                    {
                        string header = reader.ReadLine();
                        if (header != null && header.StartsWith(headerPrefix) && header.Split('\t').Length >= 7)
                            return file + suffix;
                    }
                }
                catch { }
            }
            if (found) throw new IOException("No readable contact snapshot; saved originals are protected.");
            return file;
        }
    }
}
