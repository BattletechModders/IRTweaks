using Localize;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace IRTweaks
{
    public static class ModStats
    {
        public const string CalledShot_AlwaysAllow = "IRTCalledShotAlwaysAllow";
        public const string CalledShot_AttackMod = "IRTCalledShotMod";

        public const string EnableMultiTarget = "IRAllowMultiTarget";

        public const string IgnoreHeadInjuries = "IRIgnoreHeadInjuries";

        public const string HBS_AmmoBox_CurrentAmmo = "CurrentAmmo";
        public const string HBS_FactionRep = "FactionReputation";
        public const string HBS_MaxTargets = "MaxTargets";
        public const string HBS_RandomMechs = "StartingRandomMechLists";
        public const string HBS_StrayShotValidTargets = "StrayShotValidTargets";
        public const string HBS_StrayShotEnabler = "StrayShotsEnabled";
        public const string HBS_StrayShotHitsUnits = "StrayShotsHitUnits";

        public const string HBS_Building_Structure = "Structure";

    }

    public enum DmgModType
    {
        NOT_SET,
        Stability,
        Heat,
        AP,
        Standard
    }

    public class ActiveDmgMod(string weaponGUID, DmgModType type, float mult, Text txt)
    {
        public string WeaponGUID = weaponGUID;
        public DmgModType Type = type;
        public float Mult = mult;
        public Text Txt = txt;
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

}
