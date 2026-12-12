using System.Collections.Generic;
using GloomyFurniturePlus.Components;
using Verse;
using Verse.AI;

namespace GloomyFurniturePlus.Jobs;

public class JobDriver_CleanGloomyDecoTrashCan : JobDriver
{
    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return pawn.Reserve(TargetA, job, 1, -1, null, errorOnFailed);
    }

    protected override IEnumerable<Toil> MakeNewToils()
    {
        this.FailOnDespawnedNullOrForbidden<JobDriver_CleanGloomyDecoTrashCan>(TargetIndex.A);
        this.FailOnBurningImmobile<JobDriver_CleanGloomyDecoTrashCan>(TargetIndex.A);
        yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

        var wait = Toils_General.Wait(240);
        wait = wait.FailOnDestroyedNullOrForbidden<Toil>(TargetIndex.A);
        wait = wait.FailOnCannotTouch<Toil>(TargetIndex.A, PathEndMode.Touch);
        yield return wait.WithProgressBarToilDelay(TargetIndex.A, false, -0.5f);

        var cleanToil = new Toil
        {
            initAction = () => job.targetA.Thing.TryGetComp<CompGloomyDecoTrashCan>()?.Clean(),
            defaultCompleteMode = ToilCompleteMode.Instant
        };
        yield return cleanToil;
    }
}