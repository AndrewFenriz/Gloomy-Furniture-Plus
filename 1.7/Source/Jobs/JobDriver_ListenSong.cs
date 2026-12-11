using Gloomylynx.Components;
using RimWorld;
using Verse;
using Verse.AI;

namespace Gloomylynx.Jobs;

public class JobDriver_ListenSong : JobDriver_WatchBuilding
{
    protected override void WatchTickAction(int ticks)
    {
        if (TargetA.Thing.TryGetComp<CompJukeBox>() is not { IsPlaying: true })
        {
            EndJobWith(JobCondition.Incompletable);
            return;
        }

        base.WatchTickAction(ticks);
    }
}
