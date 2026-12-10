using System;
using RimWorld;
using Verse;
using Verse.AI;
using HarmonyLib;

namespace Gloomylynx;

[StaticConstructorOnStartup]
public static class TantrumPatch
{
    private static readonly Type patchType = typeof(TantrumPatch);
    static TantrumPatch()
    {
        var harmonyInstance = new Harmony("com.Gloomylynx.rimworld.mod");
        harmonyInstance.Patch(AccessTools.Method(typeof(TantrumMentalStateUtility), "CanSmash"), null, new HarmonyMethod(patchType, "CanSmashPostfix"));
        harmonyInstance.Patch(AccessTools.Method(typeof(Pawn), "CheckForDisturbedSleep"), new HarmonyMethod(patchType, "CheckForDisturbedSleepPrefix"));
    }

    public static void CanSmashPostfix(ref bool __result, Thing thing)
    {
        if (thing is not Building_Locker && thing.Position.GetEdifice(thing.Map) is Building_Locker)
        {
            __result = false;
        }

    }
    public static bool CheckForDisturbedSleepPrefix(Pawn __instance)
    {
        return __instance?.CurrentBed() == null
               || __instance.CurrentBed().def == null
               || __instance.CurrentBed().def.defName != "GL_ClassyDoubleBed";
    }
}

[DefOf]
public static class WallDefOf
{
    public static ThingDef RGK_Wall;
    public static ThingDef GL_Wall;
}

public class GL_Building : Building;
