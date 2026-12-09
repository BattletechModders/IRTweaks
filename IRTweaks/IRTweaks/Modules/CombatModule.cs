namespace IRTweaks.Modules.Combat
{

    public static class CombatFixes
    {
        static bool Initialized = false;
        public static class State
        {
            public static void Reset()
            {
            }
        }

        public static void InitModule()
        {
            if (!Initialized)
            {
                Mod.Log.Info?.Log("-- Initializing Combat Fixes --");

                if (Mod.Config.Fixes.BraceOnMeleeWithJuggernaut)
                    Mod.Log.Info?.Log("Activating Fix: BraceOnMeleeWithJuggernaut");

                if (Mod.Config.Fixes.BuildingDamageColorChange)
                    Mod.Log.Info?.Log("Activating Fix: BuildingDamageColorChange");

                if (Mod.Config.Fixes.CalledShotTweaks)
                    Mod.Log.Info?.Log("Activating Fix: CalledShotTweaks");

                if (Mod.Config.Fixes.ExtendedStats)
                    Mod.Log.Info?.Log("Activating Fix: ExtendedStats");

                if (Mod.Config.Fixes.FlexibleSensorLock)
                    Mod.Log.Info?.Log("Activating Fix: FlexibleSensorLock");

                if (Mod.Config.Fixes.PainTolerance)
                    Mod.Log.Info?.Log("Activating Fix: PainTolerance");

                if (Mod.Config.Fixes.PathfinderTeamFix)
                    Mod.Log.Info?.Log("Activating Fix: PathfinderTeamFix");

                if (Mod.Config.Fixes.ScaleObjectiveBuildingStructure)
                    Mod.Log.Info?.Log("Activating Fix: ScaleObjectiveBuildingStructure");

                if (Mod.Config.Fixes.SpawnProtection)
                    Mod.Log.Info?.Log("Activating Fix: SpawnProtection");

                if (Mod.Config.Fixes.UrbanExplosionsFix)
                    Mod.Log.Info?.Log("Activating Fix: UrbanExplosionsFix");

            }
            Initialized = true;
        }
    }
}
