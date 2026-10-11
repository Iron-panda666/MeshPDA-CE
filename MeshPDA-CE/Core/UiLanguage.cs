using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace MeshPDACE.Core
{
    public static class UiLanguage
    {
        public static string Selected = "auto";
        [DllImport("coredll.dll")] private static extern ushort GetUserDefaultUILanguage();
        public static string SystemLanguage()
        {
            // Prefer the CE UI language over regional formatting settings.
            // Desktop builds and unavailable native APIs use managed fallback.
            try { if (Environment.OSVersion.Platform == PlatformID.WinCE) return new CultureInfo(GetUserDefaultUILanguage()).TwoLetterISOLanguageName; }
            catch { }
            try { return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName; }
            catch { return "en"; }
        }
        public static string Resolved
        {
            get { string language = Selected == "auto" ? SystemLanguage() : Selected; return language == "de" || language == "pl" || language == "sk" || language == "cs" ? language : "en"; }
        }
        public static string SystemRegion()
        {
            try { return CultureInfo.CurrentCulture.Name; }
            catch { return "unknown"; }
        }
        // Preview catalog: core navigation/settings only. Untranslated dynamic
        // diagnostics/dialogs remain English, rather than claiming full coverage.
        private static readonly string[][] Catalog = new string[][] {
            // Column order: en, de, pl, sk, cs. Keep all rows in this order;
            // missing keys deliberately display their original English text.
            new string[]{"CONNECTION","VERBINDUNG","POŁĄCZENIE","PRIPOJENIE","PŘIPOJENÍ"},
            new string[]{"CONTACTS","KONTAKTE","KONTAKTY","KONTAKTY","KONTAKTY"},
            new string[]{"NODE","KNOTEN","WĘZEŁ","UZOL","UZEL"},
            new string[]{"POSITION","POSITION","POZYCJA","POLOHA","POLOHA"},
            new string[]{"MAPS","KARTEN","MAPY","MAPY","MAPY"},
            new string[]{"CHAT","CHAT","CZAT","CHAT","CHAT"},
            new string[]{"TELEMETRY","TELEMETRIE","TELEMETRIA","TELEMETRIA","TELEMETRIE"},
            new string[]{"DATA","DATEN","DANE","DÁTA","DATA"},
            new string[]{"MEMORY","SPEICHER","PAMIĘĆ","PAMÄŤ","PAMĚŤ"},
            new string[]{"SCREEN","ANZEIGE","EKRAN","OBRAZOVKA","OBRAZOVKA"},
            new string[]{"CLOCK / UTC","ZEIT / UTC","CZAS / UTC","ČAS / UTC","ČAS / UTC"},
            new string[]{"LANGUAGE / UNITS","SPRACHE / EINHEITEN","JĘZYK / JEDNOSTKI","JAZYK / JEDNOTKY","JAZYK / JEDNOTKY"},
            new string[]{"Theme:","Design:","Motyw:","Téma:","Motiv:"},
            new string[]{"Language:","Sprache:","Język:","Jazyk:","Jazyk:"},
            new string[]{"Units:","Einheiten:","Jednostki:","Jednotky:","Jednotky:"},
            new string[]{"Connect","Verbinden","Połącz","Pripojiť","Připojit"},
            new string[]{"Disconnect","Trennen","Rozłącz","Odpojiť","Odpojit"},
            new string[]{"Open diagnostics","Diagnose öffnen","Otwórz diagnostykę","Otvoriť diagnostiku","Otevřít diagnostiku"},
            new string[]{"Open connection setup","Verbindung einrichten","Konfiguracja połączenia","Nastavenie pripojenia","Nastavit připojení"},
            new string[]{"Refresh","Aktualisieren","Odśwież","Obnoviť","Obnovit"},
            new string[]{"Cancel","Abbrechen","Anuluj","Zrušiť","Zrušit"},
            new string[]{"Save","Speichern","Zapisz","Uložiť","Uložit"},
            new string[]{"Language / units changes apply locally.","Sprache und Einheiten gelten lokal.","Język i jednostki dotyczą aplikacji.","Jazyk a jednotky platia lokálne.","Jazyk a jednotky platí jen v aplikaci."}
        };
        public static string Text(string english)
        {
            if (english == null) return "";
            int index = Resolved == "de" ? 1 : Resolved == "pl" ? 2 : Resolved == "sk" ? 3 : Resolved == "cs" ? 4 : 0;
            string key = english.Trim();
            string prefix = "";
            if (key.StartsWith("v ") || key.StartsWith("> ")) { prefix = key.Substring(0, 2); key = key.Substring(2).Trim(); }
            foreach (string[] row in Catalog) if (row[0] == key) return prefix + row[index];
            return english;
        }
        public static string English(string text)
        {
            if (text == null) return "";
            string key = text.Trim(), prefix = "";
            if (key.StartsWith("v ") || key.StartsWith("> ")) { prefix = key.Substring(0, 2); key = key.Substring(2).Trim(); }
            foreach (string[] row in Catalog)
                foreach (string variant in row) if (variant == key) return prefix + row[0];
            return text;
        }
    }
}
