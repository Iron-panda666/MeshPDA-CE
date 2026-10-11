using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Globalization;

namespace MeshPDACE.Core
{
    // Closed candidate + previous snapshot survive interruption of rename.
    // All three slots are validated; a partial file never overrides a snapshot.
    public static class AppPreferenceStore
    {
        private static uint Checksum(string text)
        {
            // Integrity check for truncated/corrupt snapshots, not encryption
            // or authentication. Preferences must never contain credentials.
            uint hash = 2166136261;
            foreach (byte value in Encoding.UTF8.GetBytes(text)) hash = unchecked((hash ^ value) * 16777619);
            return hash;
        }
        private static Hashtable Read(string path, out long generation)
        {
            generation = -1;
            try
            {
                if (!File.Exists(path)) return null;
                if (new FileInfo(path).Length > 131072) return null;
                string text;
                using (StreamReader reader = new StreamReader(path, Encoding.UTF8)) text = reader.ReadToEnd();
                int tail = text.LastIndexOf("Checksum=");
                if (tail < 0) return null;
                string payload = text.Substring(0, tail);
                uint expected = uint.Parse(text.Substring(tail + 9).Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                if (Checksum(payload) != expected) return null;
                string[] lines = payload.Split(new char[] { '\n' });
                if (lines.Length < 3 || lines[0] != "MeshPDA preferences 1") return null;
                long parsed = long.Parse(lines[1].Substring(11), CultureInfo.InvariantCulture);
                if (!lines[1].StartsWith("Generation=") || parsed < 0) return null;
                Hashtable values = new Hashtable();
                for (int i = 2; i < lines.Length; i++)
                {
                    if (lines[i].Length == 0) continue;
                    int equal = lines[i].IndexOf('=');
                    if (equal <= 0) return null;
                    byte[] data = Convert.FromBase64String(lines[i].Substring(equal + 1));
                    values[lines[i].Substring(0, equal)] = Encoding.UTF8.GetString(data, 0, data.Length);
                }
                generation = parsed;
                return values;
            }
            catch { return null; }
        }
        private static Hashtable Load(string path, out long generation)
        {
            generation = -1;
            Hashtable latest = new Hashtable();
            foreach (string suffix in new string[] { "", ".bak", ".new" })
            {
                long candidate;
                Hashtable values = Read(path + suffix, out candidate);
                if (values != null && candidate > generation) { latest = values; generation = candidate; }
            }
            return latest;
        }
        public static Hashtable Load(string path)
        { long generation; return Load(path, out generation); }

        public static void Save(string path, Hashtable values)
        {
            long generation;
            Load(path, out generation);
            // Recover a closed candidate before reusing .new for the next write.
            long candidateGeneration;
            Hashtable candidate = Read(path + ".new", out candidateGeneration);
            if (candidate != null && candidateGeneration == generation)
            {
                if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
                if (File.Exists(path)) File.Move(path, path + ".bak");
                File.Move(path + ".new", path);
            }
            ArrayList keys = new ArrayList(values.Keys); keys.Sort();
            StringBuilder payload = new StringBuilder("MeshPDA preferences 1\nGeneration=" + (generation + 1).ToString(CultureInfo.InvariantCulture) + "\n");
            foreach (string key in keys)
            {
                if (key.IndexOf('=') >= 0 || key.IndexOf('\n') >= 0) throw new ArgumentException("Invalid preference key");
                payload.Append(key).Append('=').Append(Convert.ToBase64String(Encoding.UTF8.GetBytes((string)values[key]))).Append('\n');
            }
            string body = payload.ToString();
            using (StreamWriter writer = new StreamWriter(path + ".new", false, Encoding.UTF8))
            { writer.Write(body); writer.Write("Checksum=" + Checksum(body).ToString("X8", CultureInfo.InvariantCulture)); writer.Flush(); }
            long verified;
            if (Read(path + ".new", out verified) == null) throw new IOException("Preferences verification failed");
            if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
            if (File.Exists(path)) File.Move(path, path + ".bak");
            File.Move(path + ".new", path);
        }
    }
}
