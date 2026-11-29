using Verse;

namespace UranvManosaba.Contents.Comps;

public class CompProperties_NarehateHood : CompProperties
{
    public CompProperties_NarehateHood()
    {
        compClass = typeof(Comp_NarehateHood);
    }
}

public class Comp_NarehateHood : ThingComp
{
    internal static bool IsWornBy(Pawn pawn) =>
        pawn.apparel?.GetDirectlyHeldThings().Contains(ModDefOf.UmThingApparelNarehateHood) == true;

    public override void Notify_Equipped(Pawn pawn)
    {
        HediffComp_MutantDraft.Sync(pawn);
    }

    public override void Notify_Unequipped(Pawn pawn)
    {
        HediffComp_MutantDraft.Sync(pawn);
    }
}
