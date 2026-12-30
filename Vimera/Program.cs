using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
// TS Modules
using static Vimera.TSModules;

namespace Vimera
{
    internal static class Program
    {
        // ======================================================================================================
        // CONTEXT MENU LAUNCH ARGS
        public static int StartupHashMode { get; private set; } = -1;
        public static string[] StartupFiles { get; private set; } = new string[0];

        // ======================================================================================================
        // TS UPDATER TEXT
        public static readonly string updater_exe_name = "TSUpdater.exe";
        // ======================================================================================================
        [STAThread]
        static void Main(string[] args)
        {
            var parsed = TSContextMenuModule.ParseArgs(args);
            if (parsed != null)
            {
                StartupHashMode = parsed.HashMode;
                StartupFiles = parsed.Files != null ? parsed.Files.ToArray() : new string[0];
            }

            Mutex appMutex = null;
            bool ownsMutex = false;
            try
            {
                try
                {
                    appMutex = TSContextMenuModule.CreateInstanceMutex();
                    ownsMutex = TSContextMenuModule.TryAcquireInstanceMutex(appMutex);
                }
                catch (Exception)
                {
                    ShowInstanceStartupError("startup_instance_lock_failed");
                    return;
                }

                if (!ownsMutex)
                {
                    // A successful ACK means the complete request was accepted by the running UI.
                    if (TSContextMenuModule.ForwardToFirstInstance(StartupHashMode, StartupFiles.ToList()))
                        return;
                    try
                    {
                        // The first instance may have exited during connection/forwarding.
                        ownsMutex = TSContextMenuModule.TryAcquireInstanceMutex(appMutex);
                    }
                    catch (Exception)
                    {
                        ShowInstanceStartupError("startup_instance_lock_failed");
                        return;
                    }
                    if (!ownsMutex)
                    {
                        ShowInstanceStartupError("startup_instance_forward_failed");
                        return;
                    }
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                if (!TSHyperLoader()) return;
                Application.Run(new VimeraMain());
            }
            finally
            {
                if (appMutex != null)
                {
                    if (ownsMutex) appMutex.ReleaseMutex();
                    appMutex.Dispose();
                }
            }
        }
        private static void ShowInstanceStartupError(string key)
        {
            string message = StartupMessage(key);
            try { TS_MessageBoxEngine.TS_MessageBox(null, 3, message); }
            catch (Exception) { MessageBox.Show(message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        // TS HYPER LOADER WRAPPER
        // ======================================================================================================
        private static bool TSHyperLoader()
        {
            try
            {
                if (!HasRequiredEnglishLanguage())
                {
                    ShowLanguageAlert();
                    return false;
                }
                try { EnsureSettingsFileAndSchema(); }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                    TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_settings_failed"));
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_unexpected_error"));
                return false;
            }
        }
        private static bool HasRequiredEnglishLanguage()
        {
            if (!Directory.Exists(ts_lf) || !File.Exists(ts_lang_en)) return false;
            var english = new TSGetLangs(ts_lang_en);
            string title = english.TSReadLangs("SoftwareUpdate", "su_title");
            return !string.IsNullOrWhiteSpace(title) && title != "N/A Langs" && title.Contains("{0}");
        }
        // SHOW LANGUAGE ALERT TO USER
        // ======================================================================================================
        internal static string StartupMessage(string key)
        {
            // Only an emergency English fallback is embedded: language files can
            // themselves be missing or damaged before startup is able to load them.
            string fallback;
            switch (key)
            {
                case "startup_lang_missing": fallback = "The language folder or required English.ini is missing or damaged."; break;
                case "startup_redownload": fallback = "Would you like to open the latest release page and download the software again?"; break;
                case "startup_settings_failed": fallback = "Settings could not be loaded or saved safely. Close other instances and check write permissions, then try again."; break;
                case "startup_instance_forward_failed": fallback = "The file request could not be delivered to the running instance. Please try again."; break;
                case "startup_instance_lock_failed": fallback = "Exclusive application access could not be established. Please try again."; break;
                default: fallback = "The application could not start safely. Please try again."; break;
            }
            try
            {
                string code = TSPreloaderSetDefaultLanguage(CultureInfo.CurrentUICulture.Name);
                string path = AllLanguageFiles.TryGetValue(code, out string selected) ? selected : ts_lang_en;
                string text = new TSGetLangs(path).TSReadLangs("Startup", key);
                if (!string.IsNullOrWhiteSpace(text) && text != "N/A Langs") return text;
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
            return fallback;
        }
        private static void ShowLanguageAlert()
        {
            string message = StartupMessage("startup_lang_missing") + Environment.NewLine + Environment.NewLine + StartupMessage("startup_redownload");
            if (TS_MessageBoxEngine.TS_MessageBox(null, 7, message) == DialogResult.Yes)
            {
                try { Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true }); }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                    TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_unexpected_error"));
                }
            }
        }
        // CONFIGURATION FILE & SCHEMA MANAGEMENT
        // ======================================================================================================

        private static void EnsureSettingsFileAndSchema()
        {
            string uiLang = CultureInfo.CurrentUICulture.Name;
            var defaults = GetDefaultSettings(uiLang)
                .Select(x => new KeyValuePair<string, string>(x.Key, x.ValueFactory())).ToList();
            new TSSettingsModule(ts_sf).TSInitializeSettings(ts_settings_container, defaults);
        }

        // DEFAULT SETTINGS
        // ======================================================================================================
        /*
            -- ThemeStatus
            ---------------------------
            0 = Dark Theme
            1 = Light Theme
            2 = System Theme

            -- LanguageStatus
            ---------------------------
            Moved to TSModules.cs

            -- StartupStatus
            ---------------------------
            1 = Full Screen
            0 = Windowed

            -- ContextMenuStatus
            ---------------------------
            1 = On
            0 = Off
        */
        private static IEnumerable<(string Key, Func<string> ValueFactory)> GetDefaultSettings(string uiLang)
        {
            // GLOBAL
            yield return ("ThemeStatus", () => Convert.ToString(TSThemeModeHelper.GetSystemTheme(2)));
            yield return ("LanguageStatus", () => TSPreloaderSetDefaultLanguage(uiLang));
            yield return ("StartupStatus", () => "0");
            yield return ("ContextMenuStatus", () => "0");
        }
    }
}