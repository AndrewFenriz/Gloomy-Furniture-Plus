using System.Collections.Generic;
using GloomyFurniturePlus.Components;
using RimWorld;
using Verse;
using Verse.AI;

namespace GloomyFurniturePlus.Jobs;

public class WorkGiver_CleanGloomyDecoTrashCan : WorkGiver_Scanner
{
    public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
    {
        return pawn.Map.listerBuildings.AllBuildingsColonistOfDef(GloomyDecoDefOf.GloomyDeco_TrashCan);
    }

    public override bool HasJobOnThing(Pawn pawn, Thing thing, bool forced = false)
    {
        var comp = thing.TryGetComp<CompGloomyDecoTrashCan>();
        if (comp == null || (!comp.NeedCleaning && !forced) || ForbidUtility.IsForbidden(thing, pawn))
        {
            return false;
        }

        if (!ReservationUtility.CanReserve(pawn, thing, 1, -1, null, forced) || thing.Faction != pawn.Faction)
        {
            return false;
        }

        return true;
    }

    public override Job JobOnThing(Pawn pawn, Thing thing, bool forced = false)
    {
        return new Job(GloomyDecoDefOf.GloomyDeco_JobDriver_CleaningTrashCan, thing);
    }
}
