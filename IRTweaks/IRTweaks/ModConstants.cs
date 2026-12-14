using Localize;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace IRTweaks
{

    public static class ModConsts
    {
        public const string BUTTON_STORE_LABEL = "Store";
        public const string BUTTON_HIRING_HALL_LABEL = "Hiring Hall";
        public const string BUTTON_CMD_STAFF_LABEL = "CMD Staff";
        public const string BUTTON_MEMORIAL_LABEL = "Memorial";
    }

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

}
