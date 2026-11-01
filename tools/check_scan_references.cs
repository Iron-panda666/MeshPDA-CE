using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;

internal static class ScanReferences
{
    private static string Hex(byte[] bytes) { return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant(); }
    public static int Main(string[] args)
    {
        try
        {
            string folder = Path.GetFullPath(args[0]);
            string[] paths = { Path.Combine(folder, "MeshPDACE.exe"), Path.Combine(folder, "zxing.ce3.5.dll") };
            foreach (string path in paths)
            {
                Assembly assembly = Assembly.ReflectionOnlyLoadFrom(path);
                Console.WriteLine(assembly.GetName().Name + " " + assembly.GetName().Version);
                bool compactFramework = false;
                foreach (AssemblyName reference in assembly.GetReferencedAssemblies())
                {
                    if (reference.Name.IndexOf("HSM", StringComparison.OrdinalIgnoreCase) >= 0 || reference.Name.IndexOf("Honeywell", StringComparison.OrdinalIgnoreCase) >= 0 || reference.Name.IndexOf("DecodeAssembly", StringComparison.OrdinalIgnoreCase) >= 0)
                        throw new Exception("Proprietary scanner reference: " + reference.Name);
                    if (reference.Name == "mscorlib" && Hex(reference.GetPublicKeyToken()) == "969db8053d3322ac") compactFramework = true;
                    Console.WriteLine("  -> " + reference.Name + " " + reference.Version + " " + Hex(reference.GetPublicKeyToken()));
                }
                if (!compactFramework) throw new Exception("Not a Compact Framework assembly: " + path);
            }
            using (SHA256 hash = SHA256.Create())
            using (FileStream input = File.OpenRead(paths[1]))
                if (Hex(hash.ComputeHash(input)) != "7efcfadfb62068257783dc09f4ecbc34cf2e9da682c816bb51819240ad4c866d") throw new Exception("Unverified ZXing binary");
            foreach (string path in Directory.GetFiles(folder, "*.dll"))
                if (Path.GetFileName(path) != "zxing.ce3.5.dll") throw new Exception("Unexpected build dependency: " + Path.GetFileName(path));
            Console.WriteLine("PASS: genuine CF references, official ZXing binary, no Honeywell assembly reference or copied vendor DLL.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
    }
}
