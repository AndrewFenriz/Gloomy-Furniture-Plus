using System.Collections.Generic;
using GloomyFurniturePlus.Components;
using Verse;
using Verse.AI;

namespace GloomyFurniturePlus.Jobs;

public class JobDriver_CleanGloomyDecoTrashCan : JobDriver
{
    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return ReservationUtility.Reserve(pawn, TargetA, job, 1, -1, null, errorOnFailed);
    }

    protected override IEnumerable<Toil> MakeNewToils()
    {
        ToilFailConditions.FailOnDespawnedNullOrForbidden<JobDriver_CleanGloomyDecoTrashCan>(this, TargetIndex.A);
        ToilFailConditions.FailOnBurningImmobile<JobDriver_CleanGloomyDecoTrashCan>(this, TargetIndex.A);
        yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

        var wait = Toils_General.Wait(240);
        wait = ToilFailConditions.FailOnDestroyedNullOrForbidden<Toil>(wait, TargetIndex.A);
        wait = ToilFailConditions.FailOnCannotTouch<Toil>(wait, TargetIndex.A, PathEndMode.Touch);
        yield return ToilEffects.WithProgressBarToilDelay(wait, TargetIndex.A, false, -0.5f);

        var cleanToil = new Toil
        {
            initAction = () => job.targetA.Thing.TryGetComp<CompGloomyDecoTrashCan>()?.Clean(),
            defaultCompleteMode = ToilCompleteMode.Instant
        };
        yield return cleanToil;
    }
}
