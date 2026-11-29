using Verse;

namespace UranvManosaba.Contents.Visuals;

public class PawnRenderNodeWorker_NarehateRobe : PawnRenderNodeWorker_Body
{
    public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
    {
        return parms.flags.FlagSet(PawnRenderFlags.Clothes) && base.CanDrawNow(node, parms);
    }
}
