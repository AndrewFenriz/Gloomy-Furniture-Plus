using System;
using System.Collections.Generic;
using System.Reflection;
using Gloomylynx.Components;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Gloomylynx.Patches;

[StaticConstructorOnStartup]
public static class GloomyDecoHarmonyPatches
{
    private static readonly Type PatchType = typeof(GloomyDecoHarmonyPatches);

    static GloomyDecoHarmonyPatches()
    {
        var harmony = new Harmony("com.Gloomylynx.rimworld.mod");

        var filthMethod = AccessTools.Method(typeof(FilthMaker), "TryMakeFilth",
            new[]
            {
                typeof(IntVec3), typeof(Map), typeof(ThingDef), typeof(IEnumerable<string>), typeof(bool),
                typeof(Filth).MakeByRefType(), typeof(FilthSourceFlags)
            });
        harmony.Patch(filthMethod, new HarmonyMethod(PatchType, nameof(MakeFilthPrefix)));

        var statMethod = AccessTools.Method(typeof(StatExtension), "GetStatValue",
            new[] { typeof(Thing), typeof(StatDef), typeof(bool), typeof(int) });
        harmony.Patch(statMethod, postfix: new HarmonyMethod(PatchType, nameof(StatValuePostfix)));

        var memoryMethod = AccessTools.Method(typeof(MemoryThoughtHandler), "TryGainMemoryFast",
            new[] { typeof(ThoughtDef), typeof(Precept) });
        harmony.Patch(memoryMethod, new HarmonyMethod(PatchType, nameof(TryGainMemoryFastPrefix)));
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

    private static void StatValuePostfix(Thing thing, StatDef stat, ref float __result)
    {
        if (thing.def != GloomyDecoDefOf.GloomyDeco_TrashCan ||
            (stat != StatDefOf.Cleanliness && stat != StatDefOf.Beauty) ||
            thing.TryGetComp<CompGloomyDecoTrashCan>() is not { IsDirty: true })
        {
            return;
        }

        __result -= 30f;
    }

    private static bool TryGainMemoryFastPrefix(MemoryThoughtHandler __instance, ThoughtDef mem)
    {
        var pawn = __instance.pawn;
        return mem != ThoughtDefOf.SoakingWet || pawn?.Spawned != true ||
               pawn.Position.GetFirstBuilding(pawn.Map)?.def != GloomyDecoDefOf.GloomyDeco_Boat;
    }
}