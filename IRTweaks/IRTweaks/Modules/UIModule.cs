using IRTweaks.Modules.UI;

namespace IRTweaks.Modules.Tooltip
{
    public static class UIFixes
    {
        static bool Initialized = false;

        public static void InitModule()
        {
            if (!Initialized)
            {
                Mod.Log.Info?.Log("-- Initializing UI Fixes --");

                // Enable the CombatLog
                if (Mod.Config.Fixes.CombatLog)
                {
                    Mod.Log.Info?.Log("Activating Fix: CombatLog");

                    // Initialize the helpers
                    CombatLog.InitModule();
                }

                if (Mod.Config.Fixes.SkirmishAlwaysUnlimited)
                    Mod.Log.Info?.Log("Activating Fix: SkirmishAlwaysUnlimited");

                if (Mod.Config.Fixes.DisableCombatSaves)
                    Mod.Log.Info?.Log("Activating Fix: DisableCombatSaves");

                if (Mod.Config.Fixes.DisableCombatRestarts)
                    Mod.Log.Info?.Log("Activating Fix: DisableCombatRestart");

                // Makes the main menu a smoother as there are fewer
                if (Mod.Config.Fixes.StreamlinedMainMenu)
                {
                    Mod.Log.Info?.Log("Activating Fix: StreamlinedMainMenu");
                    if (Mod.Config.Fixes.StreamlinedMainMenu_DisableRightNavStores)
                        Mod.Log.Info?.Log("Activating Fix: treamlinedMainMenu_DisableRightNavStores");
                }
                    

                // Update the weapon tooltip to support CAC behaviors
                if (Mod.Config.Fixes.WeaponTooltip)
                    Mod.Log.Info?.Log("Activating Fix: WeaponTooltip");

                if (Mod.Config.Fixes.DamageReductionInCombatHud)
                    Mod.Log.Info?.Log("Activating Fix: DamageReductionInCombatHud");
            }
            Initialized = true;
        }

    }
}
