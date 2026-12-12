using System;
using GloomyFurniturePlus.Buildings;
using HarmonyLib;
using Verse;
using Verse.AI;

namespace GloomyFurniturePlus.Patches;

[StaticConstructorOnStartup]
public static class TantrumPatch
{
    private static readonly Type patchType = typeof(TantrumPatch);

    static TantrumPatch()
    {
        var harmonyInstance = new Harmony("com.GloomyFurniturePlus.rimworld.mod");
        harmonyInstance.Patch(
            AccessTools.Method(typeof(TantrumMentalStateUtility), "CanSmash"),
            null,
            new HarmonyMethod(patchType, "CanSmashPostfix"));
    }

    public static void CanSmashPostfix(ref bool __result, Thing thing)
    {
        if (thing is not Building_Locker && thing.Position.GetEdifice(thing.Map) is Building_Locker)
        {
            __result = false;
        }
    }
}
