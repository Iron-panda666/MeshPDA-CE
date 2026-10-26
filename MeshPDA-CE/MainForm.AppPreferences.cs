using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private readonly ComboBox appLanguageBox = new ComboBox();
        private readonly ComboBox appUnitsBox = new ComboBox();
        private readonly Label appPreferenceStatus = new Label();
        private readonly Timer appPreferenceTimer = new Timer();
        private readonly Hashtable appPreferenceControls = new Hashtable();
        private bool appPreferencesLoading = true;
        private bool appPreferencesDirty;
        private int appPreviousUnits;
        private int imperialJokeIndex;
        private Hashtable appLegacyPreferences = new Hashtable();
        private readonly Hashtable appProtocolDefaults = new Hashtable();

        private void BuildAppPreferenceSection(ref int y)
        {
            AddSection("LANGUAGE / UNITS", ref y);
            Label language = new Label(); language.Bounds = new Rectangle(8, y, 100, 22); language.Text = "Language:"; settingsPanel.Controls.Add(language);
            appLanguageBox.Bounds = new Rectangle(118, y, 100, 22); appLanguageBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(appLanguageBox, "Auto (system)", 0); AddOption(appLanguageBox, "English", 1);
            AddOption(appLanguageBox, "Deutsch (preview)", 2); AddOption(appLanguageBox, "Polski (preview)", 3); AddOption(appLanguageBox, "Slovenčina (preview)", 4);
            // Values are persisted in app-settings.ini; append languages without
            // renumbering existing choices. Czech uses ISO code cs, not cz.
            AddOption(appLanguageBox, "Čeština (preview)", 5);
            SelectOption(appLanguageBox, 0); settingsPanel.Controls.Add(appLanguageBox); y += 30;
            Label units = new Label(); units.Bounds = new Rectangle(8, y, 100, 22); units.Text = "Units:"; settingsPanel.Controls.Add(units);
            appUnitsBox.Bounds = new Rectangle(118, y, 100, 22); appUnitsBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(appUnitsBox, "Metric (default)", 0); AddOption(appUnitsBox, "Imperial (ft/mi)", 1); AddOption(appUnitsBox, "Nautical (nmi)", 2);
            SelectOption(appUnitsBox, 0); settingsPanel.Controls.Add(appUnitsBox); y += 30;
            appPreferenceStatus.Bounds = new Rectangle(8, y, 210, 60); appPreferenceStatus.Text = "Language / units changes apply locally."; settingsPanel.Controls.Add(appPreferenceStatus); y += 68;
            appLanguageBox.SelectedIndexChanged += new EventHandler(AppLocaleChanged);
            appUnitsBox.SelectedIndexChanged += new EventHandler(AppLocaleChanged);
        }
        private void BindAppPreference(string name, Control control)
        {
            appPreferenceControls[name] = control;
            ComboBox combo = control as ComboBox;
            CheckBox check = control as CheckBox;
            if (combo != null) combo.SelectedIndexChanged += new EventHandler(AppPreferenceChanged);
            else if (check != null) check.CheckStateChanged += new EventHandler(AppPreferenceChanged);
            else ((TextBox)control).TextChanged += new EventHandler(AppPreferenceChanged);
        }
        private void InitializeAppPreferences()
        {
            // Persist local preferences only. Credentials and remote radio
            // settings retain their separate storage/explicit write paths.
            BindAppPreference("Theme", screenThemeBox); BindAppPreference("Brightness", screenBrightnessBox);
            BindAppPreference("Fullscreen", screenFullscreenBox); BindAppPreference("Display", screenDisplayModeBox);
            BindAppPreference("Orientation", screenOrientationBox); BindAppPreference("Scale", screenScaleBox);
            BindAppPreference("Language", appLanguageBox); BindAppPreference("Units", appUnitsBox);
            BindAppPreference("Host", host); BindAppPreference("Port", portBox); BindAppPreference("BridgeIP", bridgeIp); BindAppPreference("BridgePort", bridgePort);
            BindAppPreference("Route", connectModeBox); BindAppPreference("BLEProfile", bridgeBleProfileBox);
            BindAppPreference("COM", bridgeComBox); BindAppPreference("Baud", bridgeBaudBox);
            BindAppPreference("TargetIP", bridgeTargetIp); BindAppPreference("TargetPort", bridgeTargetPort);
            BindAppPreference("KeepAwake", keepAwakeConnectedBox); BindAppPreference("Expert", connectExpertBox);
            BindAppPreference("MapPath", mapPath); BindAppPreference("DataPath", dataPath); BindAppPreference("BackupPath", backupPath);
            BindAppPreference("MemoryMode", memoryModeBox); BindAppPreference("SDLogging", sdLoggingEnabled);
            BindAppPreference("BackupInterval", backupIntervalBox); BindAppPreference("MapSource", mapSourceBox);
            BindAppPreference("TrackLogging", saveTrackToSd); BindAppPreference("DefaultChat", defaultChatBox);
            BindAppPreference("PrivateView", privateMessageModeBox); BindAppPreference("Unread", privateUnreadEnabled);
            BindAppPreference("DevTelemetry", telemetryDevEnabled); BindAppPreference("LowBattery", lowBatteryVoltage);
            BindAppPreference("SNTPServer", sntpServer);
            BindAppPreference("AutoAdvertMode", autoAdvertModeBox);
            BindAppPreference("ShowPosition", showPositionOnMap); BindAppPreference("SharePosition", sharePositionToMesh);
            BindAppPreference("MapRefresh", localMapRefreshBox); BindAppPreference("GPSInterval", gpsUpdateIntervalBox);
            BindAppPreference("PositionPrecision", positionPrecisionBox); BindAppPreference("BroadcastInterval", positionIntervalBox);
            BindAppPreference("Latitude", fixedLatitude); BindAppPreference("Longitude", fixedLongitude); BindAppPreference("AltitudeMeters", fixedAltitude);
            BindAppPreference("PositionEnabled", positionEnabled); BindAppPreference("PositionSource", positionSourceBox); BindAppPreference("SmartPosition", smartPositionEnabled);
            foreach (DictionaryEntry item in appPreferenceControls)
                if (AppPreferenceProfiles.IsProtocolKey((string)item.Key)) appProtocolDefaults[item.Key] = (string)item.Key=="COM"?GetSelectedSerialCom():CaptureAppPreference((Control)item.Value);
            loadingPositionPreferences = true;
            try
            {
                appLegacyPreferences = AppPreferenceStore.Load(Path.Combine(GetAppFolder(), "app-settings.ini"));
                Hashtable saved = AppPreferenceProfiles.Shared(appLegacyPreferences);
                // Expert mode rebuilds the route choices; restore it before Route.
                if (saved["Expert"] != null) connectExpertBox.Checked = (string)saved["Expert"] == "True";
                int route;
                if (TryParseInt32(saved["Route"] as string, out route)) SelectOption(connectModeBox, route);
                foreach (DictionaryEntry entry in appPreferenceControls)
                {
                    if ((string)entry.Key == "Expert" || (string)entry.Key == "Route") continue;
                    string value = saved[entry.Key] as string; if (value == null) continue;
                    Control control = (Control)entry.Value; ComboBox combo = control as ComboBox; CheckBox check = control as CheckBox;
                    if (combo != null) { int option; if (TryParseInt32(value, out option)) RestoreAppOption(combo, option); }
                    else if (check != null) check.Checked = value == "True";
                    else control.Text = value;
                }
                int joke; if (TryParseInt32(saved["ImperialJokeIndex"] as string, out joke)) imperialJokeIndex = Math.Max(0, joke) % ImperialJokes.Text.Length;
            }
            finally { appPreferencesLoading = false; loadingPositionPreferences = false; }
            // Restoring Imperial must not trigger the manual-selection joke.
            appPreviousUnits = GetOptionValue(appUnitsBox);
            appPreferenceTimer.Interval = 500;
            appPreferenceTimer.Tick += delegate { appPreferenceTimer.Enabled = false; SaveAppPreferences(); };
            ApplyAppLocale(); ApplyTheme(); ApplyScreenMode();
        }
        private static int GetOptionValue(ComboBox combo)
        { OptionItem option = combo.SelectedItem as OptionItem; return option == null ? Math.Max(0,combo.SelectedIndex) : option.Value; }
        private static void RestoreAppOption(ComboBox combo,int value)
        {
            // Native string lists (for example map sources) persist an index;
            // typed option lists persist their stable value, not their order.
            if(combo.Items.Count==0)return;
            if(combo.Items[0] is OptionItem)SelectOption(combo,value);
            else if(value>=0 && value<combo.Items.Count)combo.SelectedIndex=value;
        }
        private void AppPreferenceChanged(object sender, EventArgs e)
        {
            if (appPreferencesLoading) return;
            if (sender == appLanguageBox || sender == appUnitsBox) return;
            appPreferencesDirty = true;
            // Coalesce typing to avoid a storage write for every character.
            // Deactivation/normal close flush pending text; forced termination
            // within this debounce can lose the last edit.
            if (sender is TextBox) { appPreferenceTimer.Enabled = false; appPreferenceTimer.Enabled = true; }
            else SaveAppPreferences();
        }
        private void SaveAppPreferences()
        {
            if (appPreferencesLoading || !appPreferencesDirty) return;
            try
            {
                Hashtable values = new Hashtable();
                foreach (DictionaryEntry entry in appPreferenceControls)
                {
                    Control control = (Control)entry.Value; ComboBox combo = control as ComboBox; CheckBox check = control as CheckBox;
                    values[entry.Key] = (string)entry.Key=="COM"?GetSelectedSerialCom():CaptureAppPreference(control);
                }
                values["ImperialJokeIndex"] = imperialJokeIndex.ToString();
                if (protocolChosen)
                    AppPreferenceProfiles.Save(GetAppFolder(), activeProtocol == ProtocolMeshCore ? "meshcore" : "meshtastic", appLegacyPreferences, values);
                else
                {
                    Hashtable shared = new Hashtable(appLegacyPreferences);
                    foreach (DictionaryEntry item in values) if (!AppPreferenceProfiles.IsProtocolKey((string)item.Key)) shared[item.Key] = item.Value;
                    AppPreferenceStore.Save(Path.Combine(GetAppFolder(), "app-settings.ini"), shared);
                }
                appPreferencesDirty = false;
                appPreferenceStatus.Text = "Local preferences saved" + (protocolChosen ? " (" + ActiveProtocolName() + " profile). " : ". ") + AppLocaleStatus();
            }
            catch (Exception ex) { appPreferenceStatus.Text = "Preferences NOT saved: " + ex.GetType().Name; AppendRawLogFileOnly(appPreferenceStatus.Text); }
        }
        private static string CaptureAppPreference(Control control)
        {
            ComboBox combo = control as ComboBox; CheckBox check = control as CheckBox;
            return combo != null ? GetOptionValue(combo).ToString() : check != null ? check.Checked.ToString() : control.Text;
        }
        private void RestoreProtocolAppPreferences(int protocol)
        {
            bool wasLoading = appPreferencesLoading;
            appPreferencesLoading = true; loadingPositionPreferences = true;
            try
            {
                Hashtable saved = AppPreferenceProfiles.Load(GetAppFolder(), protocol == ProtocolMeshCore ? "meshcore" : "meshtastic", appLegacyPreferences);
                foreach (DictionaryEntry item in appProtocolDefaults) if (saved[item.Key] == null) saved[item.Key] = item.Value;
                connectExpertBox.Checked = (string)saved["Expert"] == "True";
                foreach (DictionaryEntry item in appPreferenceControls)
                {
                    string key = (string)item.Key;
                    if (!AppPreferenceProfiles.IsProtocolKey(key) || key == "Expert" || key == "Route") continue;
                    string value = saved[key] as string; if (value == null) continue;
                    Control control = (Control)item.Value; ComboBox combo = control as ComboBox; CheckBox check = control as CheckBox;
                    if(key=="COM" && value.StartsWith("COM")){
                        for(int i=0;i<bridgeComBox.Items.Count;i++)if(bridgeComBox.Items[i].ToString()==value){bridgeComBox.SelectedIndex=i;break;}
                        selectedSerialComCache=GetSelectedSerialCom();continue;
                    }
                    if (combo != null) { int option; if (TryParseInt32(value, out option)) RestoreAppOption(combo, option); }
                    else if (check != null) check.Checked = value == "True";
                    else control.Text = value;
                }
                int route;
                if (TryParseInt32(saved["Route"] as string, out route)) SelectOption(connectModeBox, route);
                if (protocol == ProtocolMeshCore && !connectExpertBox.Checked && !appLegacyPreferences.Contains("Route") && !AppPreferenceStore.HasValidSnapshot(AppPreferenceProfiles.ProfilePath(GetAppFolder(), "meshcore")))
                    SelectOption(connectModeBox, 3);
            }
            finally { loadingPositionPreferences = false; appPreferencesLoading = wasLoading; }
            lastLocalGpsRefreshAt = DateTime.MinValue;
        }
        private void AppLocaleChanged(object sender, EventArgs e)
        {
            if (appPreferencesLoading) return;
            int units = GetOptionValue(appUnitsBox); bool joke = units == 1 && appPreviousUnits != 1;
            appPreviousUnits = units;
            ApplyAppLocale(); mapPanel.Invalidate(); nodesCanvas.Invalidate();
            string text = joke ? ImperialJokes.Text[imperialJokeIndex++ % ImperialJokes.Text.Length] : "";
            // Save before showing a modal dialog, which deactivates the form on CE.
            appPreferencesDirty = true; SaveAppPreferences();
            if (joke) MessageBox.Show(text, "Imperial units enabled", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }
        private void ApplyAppLocale()
        {
            string[] languages = { "auto", "en", "de", "pl", "sk", "cs" };
            UiLanguage.Selected = languages[Math.Min(5, GetOptionValue(appLanguageBox))];
            DisplayUnits.Mode = GetOptionValue(appUnitsBox);
            TranslateAppControls(Controls);
            appPreferenceStatus.Text = AppLocaleStatus();
        }
        private static string AppLocaleStatus()
        { return "System UI: " + UiLanguage.SystemLanguage() + "; region: " + UiLanguage.SystemRegion() + "; app: " + UiLanguage.Resolved + "."; }
        private void TranslateAppControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Button || control is Label || control is CheckBox)
                {
                    // Reverse the previous translation before switching locale;
                    // collapse prefixes and unknown diagnostic text are preserved.
                    string translated = UiLanguage.Text(UiLanguage.English(control.Text));
                    if (control.Text != translated) control.Text = translated;
                }
                if (control.Controls.Count > 0) TranslateAppControls(control.Controls);
            }
        }
    }
}
