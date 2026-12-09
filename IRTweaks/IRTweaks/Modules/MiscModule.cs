namespace IRTweaks.Modules.Misc
{
    public static class MiscFixes
    {
        static bool Initialized = false;

        public static void InitModule()
        {
            if (!Initialized)
            {
                Mod.Log.Info?.Log("-- Initializing Misc Fixes --");

                // Update the pilot stats to have a maximum greater than 10
                if (Mod.Config.Fixes.RandomStartByDifficulty)
                    Mod.Log.Info?.Log("Activating Fix: RandomStartByDifficulty");

                if (Mod.Config.Fixes.DisableCampaign)
                    Mod.Log.Info?.Log("Activating Fix: DisableCampaign");

                if (Mod.Config.Fixes.DisableLowFundsNotification)
                    Mod.Log.Info?.Log("Activating Fix: DisableLowFundsNotification");

                if (Mod.Config.Fixes.DisableMPHashCalculation)
                    Mod.Log.Info?.Log("Activating Fix: DisableMPHashCalculation");

                if (Mod.Config.Fixes.MultiTargetStat)
                    Mod.Log.Info?.Log("Activating Fix: MultiTargetStat");

                if (Mod.Config.Fixes.ReduceSaveCompression)
                    Mod.Log.Info?.Log("Activating fix: ReduceSaveCompression.");

                if (Mod.Config.Fixes.ShowAllArgoUpgrades)
                    Mod.Log.Info?.Log("Activating fix: ShowAllArgoUpgrades.");

                if (Mod.Config.Fixes.SkipDeleteSavePopup)
                    Mod.Log.Info?.Log("Activating fix: SkipDeleteSavePopup.");

                if (Mod.Config.Fixes.SkirmishReset)
                    Mod.Log.Info?.Log("Activating fix: SkirmishReset.");
            }
            Initialized = true;
        }
    }
}
