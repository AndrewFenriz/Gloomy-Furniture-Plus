using Gloomylynx.Components;
using RimWorld;
using Verse;
using Verse.AI;

namespace Gloomylynx.Jobs;

public class JoyGiver_ListenSong : JoyGiver_InteractBuilding
{
    protected override bool CanInteractWith(Pawn pawn, Thing thing, bool inBed)
    {
        if (!base.CanInteractWith(pawn, thing, inBed))
        {
            return false;
        }

        if (thing.TryGetComp<CompJukeBox>() is not { IsPlaying: true })
        {
            return false;
        }

        if (!inBed)
        {
            return true;
        }

        var bed = pawn.CurrentBed();
        return WatchBuildingUtility.CanWatchFromBed(pawn, bed, thing);
    }

    protected override Job TryGivePlayJob(Pawn pawn, Thing thing)
    {
        return !WatchBuildingUtility.TryFindBestWatchCell(thing, pawn, def.desireSit, out var cell, out var target)
            ? null
            : new Job(def.jobDef, thing, cell, target);
    }
}
