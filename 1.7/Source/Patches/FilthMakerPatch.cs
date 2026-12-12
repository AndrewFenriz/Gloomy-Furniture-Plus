using System.Collections.Generic;
using GloomyFurniturePlus.Components;
using HarmonyLib;
using RimWorld;
using Verse;

namespace GloomyFurniturePlus.Patches;

[StaticConstructorOnStartup]
public static class FilthMakerPatch
{
    static FilthMakerPatch()
    {
        var harmony = new Harmony(GloomyDecoHarmonyPatches.Id);
        var filthMethod = AccessTools.Method(typeof(FilthMaker), nameof(FilthMaker.TryMakeFilth),
            new[]
            {
                typeof(IntVec3), typeof(Map), typeof(ThingDef), typeof(IEnumerable<string>), typeof(bool),
                typeof(Filth).MakeByRefType(), typeof(FilthSourceFlags)
            });
        harmony.Patch(filthMethod, new HarmonyMethod(typeof(FilthMakerPatch), nameof(MakeFilthPrefix)));
    }

    private static bool MakeFilthPrefix(IntVec3 c, Map map, ThingDef filthDef)
    {
        if (filthDef != ThingDefOf.Filth_Trash)
        {
            return true;
        }

        var room = c.GetRoom(map);
        if (room?.ContainedAndAdjacentThings == null)
        {
            return true;
        }

        foreach (var thing in room.ContainedAndAdjacentThings)
        {
            if (thing.def != GloomyDecoDefOf.GloomyDeco_TrashCan || !c.InHorDistOf(thing.Position, 5f))
            {
                continue;
            }

            var comp = thing.TryGetComp<CompGloomyDecoTrashCan>();
            if (comp == null || !comp.CanInput())
            {
                continue;
            }

            comp.Input();
            return false;
        }

        return true;
    }
}
