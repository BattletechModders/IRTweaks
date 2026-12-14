using IRBTModUtils.Logging;
using IRTweaks.Modules.Combat;
using IRTweaks.Modules.Misc;
using IRTweaks.Modules.Tooltip;
using HBS.Logging;
using ModTek.Public;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace IRTweaks
{

    public static class Mod
    {

        public const string HarmonyPackage = "us.frostraptor.IRTweaks";

        public static NullableLogger Log = NullableLogger.GetLogger("IRTweaks", NullableLogger.TraceLogLevel);
        public static string ModDir;
        public static ModConfig Config;
        public static ModText LocalizedText;

        public static readonly Random Random = new();

        public static void Init(string modDirectory)
        {
            ModDir = modDirectory;

            try
            {
                string settingsFile = Path.Combine(modDirectory, "settings.json");
                using StreamReader reader = new(settingsFile);
                string settingsText = reader.ReadToEnd();
                Mod.Config = JsonConvert.DeserializeObject<ModConfig>(settingsText);
            }
            catch (Exception e)
            {
                Mod.Config = new ModConfig();
                Log.Warning?.Log($"Failed to read settings file!", e);
            }

            Log.Debug?.Log($"ModDir is:{modDirectory}");

            Assembly asm = Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(asm.Location);
            Log.Info?.Log($"Assembly version: {fvi.FileVersion}");

            // Initialize the mod settings
            Mod.Config.Init();
            Mod.Config.LogConfig();

            // Read localization
            string localizationPath = Path.Combine(ModDir, "./localized_text.json");
            try
            {
                string jsonS = File.ReadAllText(localizationPath);
                Mod.LocalizedText = JsonConvert.DeserializeObject<ModText>(jsonS);
            }
            catch (Exception e)
            {
                Mod.LocalizedText = new ModText();
                Log.Error?.Log($"Failed to read localizations from: {localizationPath} due to error!", e);
            }

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), HarmonyPackage);

            // Initialize modules
            CombatFixes.InitModule();
            MiscFixes.InitModule();
            UIFixes.InitModule();

            ModState.InitializeEffects();
        }
    }
}
