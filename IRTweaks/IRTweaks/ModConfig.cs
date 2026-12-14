using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;

namespace IRTweaks
{

    // TODO: Move these into custom types, their configuration is quite complex
    public class BraceEffectOpts
    {
        public string ID = "";
        public string Name = "";
        public string Description = "";

        [JsonIgnore]
        public List<EffectData> effects = [];
        public List<JObject> effectDataJO = [];
    }

    public class AbilityOpts
    {
        public string FlexibleSensorLockId = "AbilityDefT8A";
        public string JuggernautId = "AbilityDefGu8";
        public string MultiTargetId = "AbilityDefG5";

        public BraceEffectOpts BraceEffectConfig = new();
    }

    public class StoreOpts
    {
        public int QuantityOnShift = 5;
        public int QuantityOnControl = 20;
    }

    public class CheatOpts
    {
        public bool CheatDetection = false;
        public bool CheatDetectionNotify = false;
        public string CheatDetectionStat = "CheatFound1";
    }

    public class MiscOpts
    {
        public DifficultyUIScalingOpts DifficultyUIScaling = new();
        public class DifficultyUIScalingOpts
        {
            public float StartOnlyScalar = 40f;
            public float StartOnlyPositionY = 40f;
            public float RegularPositionY = 40f;
        }

        public MechLabRefitReqOpts MechLabRefitReqs = new();
        public class MechLabRefitReqOpts
        {
            public Dictionary<string, string> MechLabRefitReqs = [];
        }
    }

    public class ToHitMod
    {
        public string SourceStatName;
        public string TargetStatName;
        public bool Multi;
        public string Type; //options are EVASIVE (mod on existing evasive pips modifier), ABSOLUTE (straight accuracy buff/debuff), DEFENSE (mod on existing ToHitThisActor of target) 
    }

    public class StabilityMod
    {
        public string StatName;
        public float Probability;
        public float Multiplier;
    }

    public class HeatMod
    {
        public string StatName;
        public float Probability;
        public float Multiplier;
    }

    public class APDmgMod
    {
        public string StatName;
        public float Probability;
        public float Multiplier;
    }

    public class StdDmgMod
    {
        public string StatName;
        public float Probability;
        public float Multiplier;
    }

    public class CombatOpts
    {
        public int PilotAttributesMax = 13;
        public List<string> DisableCTMaxInjureTags = [];
        public string TorsoMountStatName = "";
        public CalledShotOpts CalledShot = new();
        public class CalledShotOpts
        {
            public bool DisableAllLocations = true;
            public bool DisableHeadshots = true;
            public bool EnableTacticsModifier = true;

            public int BaseModifier = 6;
            public Dictionary<string, int> PilotTags = [];
        }



        public TTProneToHitOpts ToHitProneMods = new();
        public class TTProneToHitOpts
        {
            public List<float> ProneToHitBrackets = [];
            public List<float> ProneToHitMods = [];
        }

        public ToHitStatModOpts ToHitStatMods = new();
        public class ToHitStatModOpts
        {
            public List<ToHitMod> WeaponToHitMods = [];
            public List<ToHitMod> ActorToHitMods = [];
        }

        public DamageModsBySkillOpts DamageModsBySkill = new();

        public class DamageModsBySkillOpts
        {
            public bool DisplayFloatiesOnTrigger = false;
            public List<StabilityMod> StabilityMods = [];
            public List<HeatMod> HeatMods = [];
            public List<APDmgMod> APDmgMods = [];
            public List<StdDmgMod> StdDmgMods = [];
        }

        public FlexibleSensorLockOptions FlexibleSensorLock = new();
        public class FlexibleSensorLockOptions
        {
            public bool FreeActionWithAbility = false;
            public bool FreeActionWithStat = false;
            public string FreeActionStatName = "IR_FreeSensorLock";
            public bool AlsoAppliesToActiveProbe = false;
        }

        public ObstructionTweakOpts ObstructionTweaks = new();
        public class ObstructionTweakOpts
        {
            public List<ArmorLocation> DRMechLocs = [];
            public List<VehicleChassisLocations> DRVehicleLocs = [];
            public List<string> QuadTags = [];
            public Dictionary<string, float> ObstructionDRByTags = [];

        }

        public OnWeaponFireSpecialEffectOpts OnWeaponFireOpts = new();
        public class OnWeaponFireSpecialEffectOpts
        {
            public string SelfKnockdownCheckStatName = ""; // stat NAME will be this", should be float, and is base chance of resisting self-knockdown
            public float SelfKnockdownPilotingFactor = 0f;
            public float SelfKnockdownBracedFactor = 0f;
            public float SelfKnockdownTonnageFactor = 0f;
            public float SelfKnockdownTonnageBonusThreshold = 100f; //units less than this use linear formula only
            public float SelfKnockdownTonnageBonusFactor = 1f; //z of ln((tonnage/divisor)*z)
            public string IgnoreSelfKnockdownTag = "";

            public string SelfInstabilityStatName = ""; // stat NAME will be this", should be float, and is base chance of resisting self-knockdown
            public float SelfInstabilityPilotingFactor = 0f;
            public float SelfInstabilityBracedFactor = 0f;
            public float SelfInstabilityTonnageFactor = 0f;
            public float SelfInstabilityTonnageBonusThreshold = 100f; //units less than this use linear formula only
            public float SelfInstabilityTonnageBonusFactor = 1f; //z of ln((tonnage/divisor)*z)
            public string IgnoreSelfInstabilityTag = "";
        }

        public OnWeaponHitSpecialEffectOpts OnWeaponHitOpts = new();
        public class OnWeaponHitSpecialEffectOpts
        {
            public string ForceShutdownOnHitStat = ""; // stat NAME will be this", should be float, and is base chance of resisting self-knockdown
            public float ResistShutdownGutsFactor = 0f;
            public string IgnoreShutdownTag = "";
        }

        public PainToleranceOpts PainTolerance = new();
        public class PainToleranceOpts
        {
            public float ResistPerGuts = 10.0f;

            public float HeadDamageResistPenaltyPerArmorPoint = 5.0f;
            public float HeadHitArmorOnlyResistPenaltyMulti = 0.5f;

            // Reduces resist by this multiplied the capacity ratio of an ammo explosion
            public float AmmoExplosionResistPenaltyPerCapacityPercentile = 1.0f;
            // Reduces resist by this multiplied the capacity ratio of an head damage injury
            public float OverheatResistPenaltyPerHeatPercentile = 1.0f;

            public float KnockdownResistPenalty = 6f;
            public float SideLocationDestroyedResistPenalty = 10f;
            public float CTLocationDestroyedResistPenalty = 10f;

        }

        public ScaledStructureOpts ScaledStructure = new();
        public class ScaledStructureOpts
        {
            public StructureScale DefaultScale = new() { Mod = 0, Multi = 1f };
            public Dictionary<string, StructureScale> ContractScaling = [];
            public bool UseStoryScale = false;
            public StructureScale StoryScale = new() { Mod = 0, Multi = 1f };

            public int MinDifficulty = 1;
            public int MaxDifficulty = 10;
            public Dictionary<int, StructureScale> DifficultyScaling = new()
            {
                {  1, new StructureScale() { Mod = 0, Multi = 1f } },
                {  2, new StructureScale() { Mod = 0, Multi = 1.25f } },
                {  3, new StructureScale() { Mod = 0, Multi = 1.5f } },
                {  4, new StructureScale() { Mod = 0, Multi = 2f } },
                {  5, new StructureScale() { Mod = 0, Multi = 2.5f } },
                {  6, new StructureScale() { Mod = 0, Multi = 3f } },
                {  7, new StructureScale() { Mod = 0, Multi = 3.5f } },
                {  8, new StructureScale() { Mod = 0, Multi = 4f } },
                {  9, new StructureScale() { Mod = 0, Multi = 4.5f } },
                { 10, new StructureScale() { Mod = 0, Multi = 5f } }
            };
        }

        public class StructureScale
        {
            public int Mod = 0;
            public float Multi = 1f;
        }

        public SpawnProtectionOpts SpawnProtection = new();
        public class SpawnProtectionOpts
        {
            public bool ApplyGuard = true;

            public int EvasionPips = 6;

            public bool ApplyToEnemies = true;
            public bool ApplyToAllies = true;
            public bool ApplyToNeutrals = true;

            public bool ApplyToReinforcements = false;
        }

        public TurretArmorAndStructureOpts TurretArmorAndStructure = new();

        public class TurretArmorAndStructureOpts
        {
            public float StructureMultiplierTurret;
            public float ArmorMultiplierTurret;
        }
    }

    public class FixesFlags
    {

        // Combat
        public bool AbilityResourceFix = true;
        public bool OnWeaponFireFix = true;
        public bool AlternateMechNamingStyle = true;
        public bool BuildingDamageColorChange = true;
        public bool BreachingShotIgnoresAllDR = false;
        public bool BraceOnMeleeWithJuggernaut = true;
        public bool CalledShotTweaks = true;
        public bool CTDestructInjuryFix = true;
        public bool ExplodingBuildingFix = true;
        public bool ExtendedStats = true;
        public bool FlexibleSensorLock = true;
        public bool PainTolerance = true;
        public bool PathfinderTeamFix = true;
        public bool ScaleObjectiveBuildingStructure = true;
        public bool SpawnProtection = true;
        public bool TgtComputerTonnageDisplay = true;
        public bool TurnDirectorStartFirstRoundFix = true;
        public bool UrbanExplosionsFix = true;
        public bool WeakAgainstMeleeFix = true;

        // Misc

        public bool DifficultyModsFromStats = true;
        public bool DisableCampaign = true;
        public bool DisableDebug = true;
        public bool DisableLowFundsNotification = true;
        public bool DisableMPHashCalculation = true;
        public bool DisableFiringStat = true;
        public bool EventRequirementsScopeFix = true;
        public bool FactionReputationFixes = true;
        public bool FactionValueFix = true;
        public bool MonthlyContractRefresh = false;
        public bool MultiTargetStat = true;
        public bool RandomStartByDifficulty = true;
        public bool ReduceSaveCompression = true;
        public bool RestoreMechTagsOnReady = true;
        public bool ShowAllArgoUpgrades = true;
        public bool SkipDeleteSavePopup = true;
        public bool SkirmishReset = false;
        public bool DeathChanceStat = true;

        // UI
        public bool BulkPurchasing = true;
        public bool BulkScrapping = true;
        public bool CombatLog = true;
        public bool CombatLogNameModifiers = true;
        public bool DisableCombatRestarts = true;
        public bool DisableCombatSaves = true;
        public bool MaxArmorMaxesArmor = false;
        public bool MechbayLayout = true;
        public bool MechbayLayoutDisableStore = true;
        public bool MechbayAdvancedStripping = true;
        public bool SkirmishAlwaysUnlimited = true;
        public bool SimGameDifficultyLabelsReplacer = true;
        public bool StreamlinedMainMenu = true;
        public bool StreamlinedMainMenu_DisableRightNavStores = false;
        public bool WeaponTooltip = true;
        public bool DamageReductionInCombatHud = false;

    }

    public class ModConfig
    {
        public FixesFlags Fixes = new();

        public AbilityOpts Abilities = new();
        public CheatOpts CheatDetection = new();
        public MiscOpts Misc = new();
        public CombatOpts Combat = new();
        public StoreOpts Store = new();

        public void LogConfig()
        {
            Mod.Log.Info?.Log("=== MOD CONFIG BEGIN ===");

            Mod.Log.Info?.Log("  -- Fixes --");
            Mod.Log.Info?.Log($"  AbilityResourceFix:                 {this.Fixes.AbilityResourceFix}");
            Mod.Log.Info?.Log($"  AlternateMechNamingStyle:           {this.Fixes.AlternateMechNamingStyle}");
            Mod.Log.Info?.Log($"  BuildingDamageColorChange:          {this.Fixes.BuildingDamageColorChange}");
            Mod.Log.Info?.Log($"  BraceOnMeleeWithJuggernaut:         {this.Fixes.BraceOnMeleeWithJuggernaut}");
            Mod.Log.Info?.Log($"  BreachingShotIgnoresAllDR:          {this.Fixes.BreachingShotIgnoresAllDR}");
            Mod.Log.Info?.Log($"  BulkPurchasing:                     {this.Fixes.BulkPurchasing}");
            Mod.Log.Info?.Log($"  BulkScrapping:                      {this.Fixes.BulkScrapping}");
            Mod.Log.Info?.Log($"  CalledShotTweaks:                   {this.Fixes.CalledShotTweaks}");
            Mod.Log.Info?.Log($"  CombatLog:                          {this.Fixes.CombatLog}");
            Mod.Log.Info?.Log($"  DifficultyModsFromStats:            {this.Fixes.DifficultyModsFromStats}");
            Mod.Log.Info?.Log($"  DisableCampaign:                    {this.Fixes.DisableCampaign}");
            Mod.Log.Info?.Log($"  DisableDebug:                       {this.Fixes.DisableDebug}");
            Mod.Log.Info?.Log($"  DisableCombatRestarts:              {this.Fixes.DisableCombatRestarts}");
            Mod.Log.Info?.Log($"  DisableCombatSaves:                 {this.Fixes.DisableCombatSaves}");
            Mod.Log.Info?.Log($"  DisableMPHashCalculation:           {this.Fixes.DisableMPHashCalculation}");
            Mod.Log.Info?.Log($"  DisableFiringStat:                  {this.Fixes.DisableFiringStat}");
            Mod.Log.Info?.Log($"  DisableLowFundsNotification:        {this.Fixes.DisableLowFundsNotification}");
            Mod.Log.Info?.Log($"  ExplodingBuildingFix:               {this.Fixes.ExplodingBuildingFix}");
            Mod.Log.Info?.Log($"  EventRequirementsScopeFix:          {this.Fixes.EventRequirementsScopeFix}");
            Mod.Log.Info?.Log($"  ExtendedStats:                      {this.Fixes.ExtendedStats}");
            Mod.Log.Info?.Log($"  FactionReputationFixes:             {this.Fixes.FactionReputationFixes}");
            Mod.Log.Info?.Log($"  FlexibleSensorLock:                 {this.Fixes.FlexibleSensorLock}");
            Mod.Log.Info?.Log($"  MaxArmorMaxesArmor:                 {this.Fixes.MaxArmorMaxesArmor}");
            Mod.Log.Info?.Log($"  MonthlyContractRefresh:             {this.Fixes.MonthlyContractRefresh}");
            Mod.Log.Info?.Log($"  MechbayLayout:                      {this.Fixes.MechbayLayout}");
            Mod.Log.Info?.Log($"  MechbayLayoutDisableStore:          {this.Fixes.MechbayLayoutDisableStore}");
            Mod.Log.Info?.Log($"  OnWeaponFireFix:                    {this.Fixes.OnWeaponFireFix}");
            Mod.Log.Info?.Log($"  PainTolerance:                      {this.Fixes.PainTolerance}");
            Mod.Log.Info?.Log($"  PathfinderTeamFix:                  {this.Fixes.PathfinderTeamFix}");
            Mod.Log.Info?.Log($"  RandomStartByDifficulty:            {this.Fixes.RandomStartByDifficulty}");
            Mod.Log.Info?.Log($"  ReduceSaveCompression:              {this.Fixes.ReduceSaveCompression}");
            Mod.Log.Info?.Log($"  ScaleObjectiveBuildingStructure:    {this.Fixes.ScaleObjectiveBuildingStructure}");
            Mod.Log.Info?.Log($"  ShowAllArgoUpgrades:                {this.Fixes.ShowAllArgoUpgrades}");
            Mod.Log.Info?.Log($"  SkipDeleteSavePopup:                {this.Fixes.SkipDeleteSavePopup}");
            Mod.Log.Info?.Log($"  SkirmishAlwaysUnlimited:            {this.Fixes.SkirmishAlwaysUnlimited}");
            Mod.Log.Info?.Log($"  SkirmishReset:                      {this.Fixes.SkirmishReset}");
            Mod.Log.Info?.Log($"  SimGameDifficultyLabelsReplacer:    {this.Fixes.SimGameDifficultyLabelsReplacer}");
            Mod.Log.Info?.Log($"  SpawnProtection:                    {this.Fixes.SpawnProtection}");
            Mod.Log.Info?.Log($"  StreamlinedMainMenu:                {this.Fixes.StreamlinedMainMenu}");
            Mod.Log.Info?.Log($"   --| DisableRightNavStores:         {this.Fixes.StreamlinedMainMenu_DisableRightNavStores}");
            Mod.Log.Info?.Log($"  TurnDirectorStartFirstRoundFix:     {this.Fixes.TurnDirectorStartFirstRoundFix}");
            Mod.Log.Info?.Log($"  TgtComputerTonnageDisplay:          {this.Fixes.TgtComputerTonnageDisplay}");
            Mod.Log.Info?.Log($"  UrbanExplosionsFix:                 {this.Fixes.UrbanExplosionsFix}");
            Mod.Log.Info?.Log($"  WeaponTooltips:                     {this.Fixes.WeaponTooltip}");
            Mod.Log.Info?.Log($"  DamageReductionInCombatHud:         {this.Fixes.DamageReductionInCombatHud}");
            Mod.Log.Info?.Log($"  DeathChanceStat:                    {this.Fixes.DeathChanceStat}");

            Mod.Log.Info?.Log($"  DisableCTMaxInjureTags:                     {this.Combat.DisableCTMaxInjureTags}");
            Mod.Log.Info?.Log($"  TorsoMountStatName:                     {this.Combat.TorsoMountStatName}");
            Mod.Log.Info?.Log("  -- Called Shot --");
            Mod.Log.Info?.Log($"   Disable => AllLocations: {Combat.CalledShot.DisableAllLocations}  Headshots: {Combat.CalledShot.DisableHeadshots}");
            Mod.Log.Info?.Log($"   Enable => ComplexTacticsModifier: {Combat.CalledShot.EnableTacticsModifier}");
            Mod.Log.Info?.Log($"   BaseModifier:{Combat.CalledShot.BaseModifier}");
            foreach (KeyValuePair<string, int> kvp in Combat.CalledShot.PilotTags)
            {
                Mod.Log.Info?.Log($"   CalledShotPilotModifier - tag:{kvp.Key} modifier:{kvp.Value}");
            }
            Mod.Log.Info?.Log($"   CalledShotDefaultMod:{Combat.CalledShot.BaseModifier}");

            Mod.Log.Info?.Log("  -- Spawn Protection --");
            Mod.Log.Info?.Log($"   ApplyGuard:{Combat.SpawnProtection.ApplyGuard}  EvasionPips:{Combat.SpawnProtection.EvasionPips}");
            Mod.Log.Info?.Log($"   ApplyToEnemies:{Combat.SpawnProtection.ApplyToEnemies}  ApplyToAllies:{Combat.SpawnProtection.ApplyToAllies}  ApplyToNeutrals:{Combat.SpawnProtection.ApplyToNeutrals}  ");
            Mod.Log.Info?.Log($"   ApplyToReinforcements:{Combat.SpawnProtection.ApplyToReinforcements}");

            Mod.Log.Info?.Log("  -- Cheat Detection --");
            Mod.Log.Info?.Log($"   CheatDetection:{CheatDetection.CheatDetection}");
            Mod.Log.Info?.Log($"   CheatDetectionNotify:{CheatDetection.CheatDetectionNotify}");
            Mod.Log.Info?.Log($"   CheatDetectionStat:{CheatDetection.CheatDetectionStat}");

            Mod.Log.Info?.Log("  -- ObstructionTweaks --");
            Mod.Log.Info?.Log($"   DRMechLocs:{Combat.ObstructionTweaks.DRMechLocs}");
            Mod.Log.Info?.Log($"   DRVehicleLocs:{Combat.ObstructionTweaks.DRVehicleLocs}");
            Mod.Log.Info?.Log($"   QuadTags:{Combat.ObstructionTweaks.QuadTags}");
            Mod.Log.Info?.Log($"   ObstructionDRByTags:{Combat.ObstructionTweaks.ObstructionDRByTags}");

            Mod.Log.Info?.Log("  -- Store --");
            Mod.Log.Info?.Log($"   QuantityOnShift:{Store.QuantityOnShift}  QuantityOnControl:{Store.QuantityOnControl}");

            Mod.Log.Info?.Log("  -- Flexible Sensor Lock Options --");
            Mod.Log.Info?.Log($"   FreeActionWithAbility:{this.Combat.FlexibleSensorLock.FreeActionWithAbility}  AbilityId:{this.Abilities.FlexibleSensorLockId}");

            Mod.Log.Info?.Log("=== MOD CONFIG END ===");
        }

        public void Init()
        {

            Mod.Log.Info?.Log("== Mod Config Initialization Started == ");

            // Iterate scaled structure, setting max and min
            if (Mod.Config.Fixes.ScaleObjectiveBuildingStructure)
            {
                if (Combat.ScaledStructure.DifficultyScaling.Keys.Count <= 0)
                    Mod.Log.Warning?.Log($"ScaleObjectiveBuildingStructure enabled but configuration is empty!");

                if (Combat.ScaledStructure.DifficultyScaling.Keys.Count > 0)
                {
                    List<int> keys = [.. Combat.ScaledStructure.DifficultyScaling.Keys];
                    keys.Sort();
                    Combat.ScaledStructure.MinDifficulty = keys[0];
                    Combat.ScaledStructure.MaxDifficulty = keys[keys.Count - 1];
                    Mod.Log.Info?.Log($"ScaleObjectiveBuildingStructure has difficulties between {Combat.ScaledStructure.MinDifficulty} and {Combat.ScaledStructure.MaxDifficulty}");
                }

            }

            Mod.Log.Info?.Log("== Mod Config Initialization Complete == ");
        }
    }
}
