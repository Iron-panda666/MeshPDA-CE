using System;
using System.Collections;
using System.IO;
using System.Text;

namespace MeshPDACE.Core
{
    // Keep the completed replacement and previous snapshot across renames.
    // Check all three slots so an interrupted write cannot replace a valid file.
    public static class AppPreferenceStore
    {
        // CF on the deployed PDA lacks Int64.Parse(string, IFormatProvider).
        // The file format is ASCII decimal/hex, so parse it without culture APIs.
        private static long ParseGeneration(string text)
        {
            if (text.Length == 0) throw new FormatException();
            long value = 0;
            foreach (char digit in text)
            {
                if (digit < '0' || digit > '9' || value > (long.MaxValue - 1 - (digit - '0')) / 10) throw new FormatException();
                value = value * 10 + digit - '0';
            }
            return value;
        }
        private static uint ParseChecksum(string text)
        {
            if (text.Length != 8) throw new FormatException();
            uint value = 0;
            foreach (char digit in text)
            {
                int nibble = digit >= '0' && digit <= '9' ? digit - '0' : digit >= 'A' && digit <= 'F' ? digit - 'A' + 10 : digit >= 'a' && digit <= 'f' ? digit - 'a' + 10 : -1;
                if (nibble < 0) throw new FormatException();
                value = (value << 4) | (uint)nibble;
            }
            return value;
        }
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
                uint expected = ParseChecksum(text.Substring(tail + 9).Trim());
                if (Checksum(payload) != expected) return null;
                string[] lines = payload.Split(new char[] { '\n' });
                if (lines.Length < 3 || lines[0] != "MeshPDA preferences 1") return null;
                long parsed = ParseGeneration(lines[1].Substring(11));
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

        public static bool HasValidSnapshot(string path)
        { long generation; Load(path, out generation); return generation >= 0; }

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
            StringBuilder payload = new StringBuilder("MeshPDA preferences 1\nGeneration=" + (generation + 1).ToString() + "\n");
            foreach (string key in keys)
            {
                if (key.IndexOf('=') >= 0 || key.IndexOf('\n') >= 0) throw new ArgumentException("Invalid preference key");
                payload.Append(key).Append('=').Append(Convert.ToBase64String(Encoding.UTF8.GetBytes((string)values[key]))).Append('\n');
            }
            string body = payload.ToString();
            using (StreamWriter writer = new StreamWriter(path + ".new", false, Encoding.UTF8))
            { writer.Write(body); writer.Write("Checksum=" + Checksum(body).ToString("X8")); writer.Flush(); }
            long verified;
            if (Read(path + ".new", out verified) == null) throw new IOException("Preferences verification failed");
            if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
            if (File.Exists(path)) File.Move(path, path + ".bak");
            File.Move(path + ".new", path);
        }
    }
}
