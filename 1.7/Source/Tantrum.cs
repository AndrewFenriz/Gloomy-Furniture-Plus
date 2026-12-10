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
    }

    public static void CanSmashPostfix(ref bool __result, Thing thing)
    {
        if (thing is not Building_Locker && thing.Position.GetEdifice(thing.Map) is Building_Locker)
        {
            __result = false;
        }

    }
}

[DefOf]
public static class WallDefOf
{
    public static ThingDef RGK_Wall;
    public static ThingDef GL_Wall;
}

public class GL_Building : Building;
