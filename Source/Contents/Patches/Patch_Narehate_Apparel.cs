using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace UranvManosaba.Contents.Patches;

[HarmonyPatch(typeof(ApparelUtility), nameof(ApparelUtility.HasPartsToWear))]
public static class Patch_NarehateApparelWear
{
    public static void Postfix(Pawn p, ThingDef apparel, ref bool __result)
    {
        if (apparel == ModDefOf.UmThingApparelNarehateHood)
            __result = p.RaceProps.Humanlike && p.health.hediffSet.HasHead;
        else if (apparel == ModDefOf.UmThingApparelNarehateRobe)
            __result = p.RaceProps.Humanlike;
    }
}

[HarmonyPatch(typeof(ApparelProperties), nameof(ApparelProperties.GetInterferingBodyPartGroups))]
public static class Patch_NarehateApparelSlots
{
    public static void Postfix(ApparelProperties __instance, ref BodyPartGroupDef[] __result)
    {
        // The cosmetic groups have no anatomical coverage, but each still occupies one apparel slot.
        if (__instance.layers.Contains(ModDefOf.UmApparelLayerNarehateOverlay))
            __result = __instance.bodyPartGroups.ToArray();
    }
}

[HarmonyPatch(typeof(PawnRenderNode), nameof(PawnRenderNode.AppendRequests))]
public static class Patch_NarehateApparelHideSkin
{
    public static void Prefix(List<PawnGraphicDrawRequest> requests, out int __state)
    {
        __state = requests.Count;
    }

    public static void Postfix(PawnRenderNode __instance, PawnDrawParms parms, List<PawnGraphicDrawRequest> requests,
        int __state)
    {
        var tag = __instance.Props.tagDef;
        if (tag != PawnRenderNodeTagDefOf.Head && tag != PawnRenderNodeTagDefOf.Body) return;
        var worn = parms.pawn.apparel?.WornApparel;
        if (worn == null) return;

        // Hide the skin only when the hood or robe is drawn over it.
        var covered = tag == PawnRenderNodeTagDefOf.Head
            ? PawnRenderNodeWorker_Apparel_Head.HeadgearVisible(parms) &&
              worn.Any(apparel => apparel.def == ModDefOf.UmThingApparelNarehateHood)
            : tag == PawnRenderNodeTagDefOf.Body && parms.flags.FlagSet(PawnRenderFlags.Clothes) &&
              worn.Any(apparel => apparel.def == ModDefOf.UmThingApparelNarehateRobe) &&
              worn.All(apparel => apparel.def != ModDefOf.UmThingApparelYukiDress);
        if (!covered) return;

        // The subtree also holds skin layers from other mods, such as Facial Animation face parts.
        // Keep apparel and overlays such as wounds, firefoam, and status icons.
        for (var i = requests.Count - 1; i >= __state; i--)
        {
            var node = requests[i].node;
            if (node.Props is PawnRenderNodeProperties_Overlay) continue;

            var underApparel = false;
            for (var ancestor = node; ancestor != __instance; ancestor = ancestor.parent)
            {
                if (ancestor.Props.tagDef != PawnRenderNodeTagDefOf.ApparelHead &&
                    ancestor.Props.tagDef != PawnRenderNodeTagDefOf.ApparelBody) continue;
                underApparel = true;
                break;
            }

            if (!underApparel) requests.RemoveAt(i);
        }
    }
}

[HarmonyPatch]
public static class Patch_NarehateApparelRendering
{
    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(
            typeof(DynamicPawnRenderNodeSetup_Apparel), nameof(DynamicPawnRenderNodeSetup_Apparel.GetDynamicNodes)));
        yield return AccessTools.Method(typeof(PawnRenderTree), "AdjustParms");
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        // Use one apparel list for the render nodes and the flags that can hide hair or eyes.
        return instructions.MethodReplacer(
            AccessTools.PropertyGetter(typeof(Pawn_ApparelTracker), nameof(Pawn_ApparelTracker.WornApparel)),
            AccessTools.Method(typeof(Patch_NarehateApparelRendering), nameof(VisibleApparel)));
    }

    private static List<Apparel> VisibleApparel(Pawn_ApparelTracker tracker)
    {
        var worn = tracker.WornApparel;
        var hideHeadgear = worn.Any(apparel => apparel.def == ModDefOf.UmThingApparelNarehateHood);
        var wearsDress = worn.Any(apparel => apparel.def == ModDefOf.UmThingApparelYukiDress);
        var hideBodyApparel = wearsDress || worn.Any(apparel => apparel.def == ModDefOf.UmThingApparelNarehateRobe);
        if (!hideHeadgear && !hideBodyApparel) return worn;

        return worn.Where(apparel =>
        {
            // A saved outfit can contain both items from before they shared a slot.
            if (wearsDress && apparel.def == ModDefOf.UmThingApparelNarehateRobe) return false;
            if (apparel.def.apparel.layers.Contains(ModDefOf.UmApparelLayerNarehateOverlay)) return true;

            // Same head or body choice as DynamicPawnRenderNodeSetup_Apparel.ProcessApparel.
            var props = apparel.def.apparel;
            var headgear = props.parentTagDef == PawnRenderNodeTagDefOf.ApparelHead ||
                           props.parentTagDef != PawnRenderNodeTagDefOf.ApparelBody &&
                           (props.LastLayer == ApparelLayerDefOf.Overhead || props.LastLayer == ApparelLayerDefOf.EyeCover);
            return !(headgear ? hideHeadgear : hideBodyApparel);
        }).ToList();
    }
}
