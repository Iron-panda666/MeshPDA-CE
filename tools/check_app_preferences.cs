using System;
using System.IO;
using System.Collections;
using MeshPDACE.Core;
class CheckAppPreferences
{
    static void Check(bool ok, string name) { if (!ok) throw new Exception(name); }
    static void Snapshot(string path, string generation, string language)
    {
        string payload = "MeshPDA preferences 1\nGeneration=" + generation + "\nLanguage=" + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(language)) + "\n";
        uint hash = 2166136261;
        foreach (byte value in System.Text.Encoding.UTF8.GetBytes(payload)) hash = unchecked((hash ^ value) * 16777619);
        File.WriteAllText(path, payload + "Checksum=" + hash.ToString("X8"));
    }
    static void Main()
    {
        string folder = Path.Combine("tmp", "pref-check-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "app-settings.ini");
        try
        {
            Hashtable values = new Hashtable(); values["Language"] = "de"; values["Path"] = "\\Storage Card\\Żółć = mapa\nsecond line";
            AppPreferenceStore.Save(path, values);
            Check((string)AppPreferenceStore.Load(path)["Path"] == (string)values["Path"], "Unicode and delimiters round-trip");
            values["Language"] = "sk"; AppPreferenceStore.Save(path, values);
            File.WriteAllText(path + ".new", "partial write");
            Check((string)AppPreferenceStore.Load(path)["Language"] == "sk", "Torn candidate rejected");
            File.Copy(path, path + ".new", true); File.Delete(path);
            Check((string)AppPreferenceStore.Load(path)["Language"] == "sk", "Closed candidate recovered after interrupted rename");
            values["Language"] = "pl"; AppPreferenceStore.Save(path, values);
            Check((string)AppPreferenceStore.Load(path)["Language"] == "pl", "Can save after recovery");
            File.WriteAllText(path, "corrupt");
            Check((string)AppPreferenceStore.Load(path)["Language"] == "sk", "Previous valid snapshot recovered");
            Snapshot(path, "9223372036854775808", "invalid");
            Check((string)AppPreferenceStore.Load(path)["Language"] == "sk", "Generation overflow rejected with valid checksum");
            Snapshot(path, "12x", "invalid");
            Check((string)AppPreferenceStore.Load(path)["Language"] == "sk", "Nondecimal generation rejected");
            Snapshot(path, "10000000000", "large-generation");
            Check((string)AppPreferenceStore.Load(path)["Language"] == "large-generation", "64-bit generation parsed without desktop overload");
            values["Language"] = "cs"; AppPreferenceStore.Save(path, values);
            Check((string)AppPreferenceStore.Load(path)["Language"] == "cs", "Save after large generation preserves format");
            DisplayUnits.Mode = 0; Check(DisplayUnits.Distance(1000) == "1.0 km", "Metric default");
            DisplayUnits.Mode = 1; Check(DisplayUnits.Distance(1609.344) == "1.0 mi" && DisplayUnits.Distance(0.3048) == "1 ft", "Imperial conversion");
            Check(DisplayUnits.MetricDistance(1000) == "1.0 km", "Stable export units");
            DisplayUnits.Mode = 2; Check(DisplayUnits.Distance(1852) == "1.00 nmi", "Nautical conversion");
            UiLanguage.Selected = "de"; Check(UiLanguage.Text("SCREEN") == "ANZEIGE", "German catalog");
            Check(UiLanguage.English("v ANZEIGE") == "v SCREEN", "Can reverse locale without losing collapse state");
            UiLanguage.Selected = "sk"; Check(UiLanguage.Text("SCREEN") == "OBRAZOVKA", "Slovak catalog");
            UiLanguage.Selected = "pl"; Check(UiLanguage.Text("SCREEN") == "EKRAN", "Polish catalog");
            UiLanguage.Selected = "cs"; Check(UiLanguage.Resolved == "cs" && UiLanguage.Text("MEMORY") == "PAMĚŤ", "Czech catalog and diacritics");
            Check(UiLanguage.Text("> CONNECTION") == "> PŘIPOJENÍ" && UiLanguage.Text("Save") == "Uložit", "Czech sections and actions");
            Check(UiLanguage.English("v PŘIPOJENÍ") == "v CONNECTION", "Czech collapse state reverses to English");
            Check(UiLanguage.Text("Unknown diagnostic") == "Unknown diagnostic", "Untranslated Czech text stays English");
            System.Globalization.CultureInfo previousCulture = System.Threading.Thread.CurrentThread.CurrentUICulture;
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("cs-CZ");
                UiLanguage.Selected = "auto"; Check(UiLanguage.Resolved == "cs", "Automatic Czech system UI language");
            }
            finally { System.Threading.Thread.CurrentThread.CurrentUICulture = previousCulture; }
            UiLanguage.Selected = "fr"; Check(UiLanguage.Resolved == "en", "Unsupported language falls back to English");
            Check(ImperialJokes.Text.Length == 6, "All requested joke translations included");
            Console.WriteLine("Preferences recovery, units and language checks passed");
        }
        finally { foreach (string file in Directory.GetFiles(folder)) File.Delete(file); Directory.Delete(folder); }
    }
}
