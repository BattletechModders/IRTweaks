using IRBTModUtils;
using IRBTModUtils.Extension;
using System.Collections.Generic;
using us.frostraptor.modUtils;

namespace IRTweaks.Helper
{
    public static class ProtectionHelper
    {
        public static void ProtectActor(AbstractActor actor)
        {
            if (actor is Turret turret)
            {
                Mod.Log.Info?.Log($" Spawn protection skipping turret:{CombatantUtils.Label(actor)}");
                return;
            }

            if (!ModState.SpawnProtectedUnits.Contains(actor.GUID))
            {
                Mod.Log.Info?.Log($" Spawn protecting actor: {actor.DistinctId()}");
                if (Mod.Config.Combat.SpawnProtection.ApplyGuard)
                {
                    Mod.Log.Info?.Log($" -- applying Braced state");
                    actor.ApplyBraced();
                }

                if (Mod.Config.Combat.SpawnProtection.EvasionPips > 0)
                {
                    Mod.Log.Info?.Log($" -- setting evasion pips to: {Mod.Config.Combat.SpawnProtection.EvasionPips}");
                    actor.EvasivePipsCurrent = Mod.Config.Combat.SpawnProtection.EvasionPips;
                    actor.EvasivePipsTotal = actor.EvasivePipsCurrent;
                    SharedState.Combat.MessageCenter.PublishMessage(new EvasiveChangedMessage(actor.GUID, actor.EvasivePipsCurrent));
                }

                ModState.SpawnProtectedUnits.Add(actor.GUID);
            }
            else
            {
                Mod.Log.Info?.Log($"Actor: {actor.DistinctId()} already protected, skipping.");
            }

        }

        public static void ProtectActors(List<AbstractActor> actorsToProtect)
        {
            Mod.Log.Info?.Log($"Applying spawn protection to {actorsToProtect.Count} units");
            foreach (AbstractActor actor in actorsToProtect)
            {
                if (actor is Turret turret)
                {
                    Mod.Log.Info?.Log($" Spawn protection skipping turret:{CombatantUtils.Label(actor)}");
                    continue;
                }

                if (!ModState.SpawnProtectedUnits.Contains(actor.GUID))
                {
                    Mod.Log.Info?.Log($" Spawn protecting actor: {actor.DistinctId()}");
                    if (Mod.Config.Combat.SpawnProtection.ApplyGuard)
                    {
                        Mod.Log.Info?.Log($" -- applying Braced state");
                        actor.ApplyBraced();
                    }

                    if (Mod.Config.Combat.SpawnProtection.EvasionPips > 0)
                    {
                        Mod.Log.Info?.Log($" -- setting evasion pips to: {Mod.Config.Combat.SpawnProtection.EvasionPips}");
                        actor.EvasivePipsCurrent = Mod.Config.Combat.SpawnProtection.EvasionPips;
                        actor.EvasivePipsTotal = actor.EvasivePipsCurrent;
                        SharedState.Combat.MessageCenter.PublishMessage(new EvasiveChangedMessage(actor.GUID, actor.EvasivePipsCurrent));
                    }

                    ModState.SpawnProtectedUnits.Add(actor.GUID);
                }
                else
                {
                    Mod.Log.Info?.Log($"Actor: {actor.DistinctId()} already protected, skipping.");
                }
            }
        }
    }
}
