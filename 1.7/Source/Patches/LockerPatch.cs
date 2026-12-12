using System;
using GloomyFurniturePlus.Buildings;
using HarmonyLib;
using RimWorld;
using Verse;

namespace GloomyFurniturePlus.Patches;

[StaticConstructorOnStartup]
public static class LockerPatch
{
    private static readonly Type patchType = typeof(LockerPatch);

    static LockerPatch()
    {
        var harmonyInstance = new Harmony("com.GloomyFurniturePlus.rimworld.mod");
        harmonyInstance.Patch(
            AccessTools.Method(typeof(Fire), "DoFireDamage"),
            new HarmonyMethod(patchType, "DoFireDamagePrefix"));
    }

    public static bool DoFireDamagePrefix(Thing targ)
    {
        if (targ is Pawn or Building_Locker)
        {
            return true;
        }

        return targ.Position.GetEdifice(targ.Map) is not Building_Locker;
    }
}
