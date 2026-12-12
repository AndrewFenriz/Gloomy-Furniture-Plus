using HarmonyLib;
using RimWorld;
using Verse;

namespace GloomyFurniturePlus.Patches;

[StaticConstructorOnStartup]
public static class MemoryThoughtHandlerPatch
{
    static MemoryThoughtHandlerPatch()
    {
        var harmony = new Harmony(GloomyDecoHarmonyPatches.Id);
        var memoryMethod = AccessTools.Method(typeof(MemoryThoughtHandler), nameof(MemoryThoughtHandler.TryGainMemoryFast),
            new[] { typeof(ThoughtDef), typeof(Precept) });
        harmony.Patch(memoryMethod,
            new HarmonyMethod(typeof(MemoryThoughtHandlerPatch), nameof(TryGainMemoryFastPrefix)));
    }

    private static bool TryGainMemoryFastPrefix(MemoryThoughtHandler __instance, ThoughtDef mem)
    {
        var pawn = __instance.pawn;
        return mem != ThoughtDefOf.SoakingWet || pawn?.Spawned != true ||
               pawn.Position.GetFirstBuilding(pawn.Map)?.def != GloomyDecoDefOf.GloomyDeco_Boat;
    }
}
