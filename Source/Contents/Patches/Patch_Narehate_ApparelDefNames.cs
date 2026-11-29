using HarmonyLib;
using Verse;

namespace UranvManosaba.Contents.Patches;

[HarmonyPatch(typeof(BackCompatibility), nameof(BackCompatibility.BackCompatibleDefName))]
public static class Patch_NarehateApparelDefNames
{
    public static void Prefix(System.Type defType, ref string defName)
    {
        defName = defName switch
        {
            "UmThingApparelNarehateMask" when defType == typeof(ThingDef) => nameof(ModDefOf.UmThingApparelNarehateHood),
            "UmThingApparelNarehateMantle" when defType == typeof(ThingDef) => nameof(ModDefOf.UmThingApparelNarehateRobe),
            "Make_UmThingApparelNarehateMask" when defType == typeof(RecipeDef) => "Make_" + nameof(ModDefOf.UmThingApparelNarehateHood),
            "Make_UmThingApparelNarehateMantle" when defType == typeof(RecipeDef) => "Make_" + nameof(ModDefOf.UmThingApparelNarehateRobe),
            _ => defName
        };
    }
}
