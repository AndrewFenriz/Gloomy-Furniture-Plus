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
        //harmonyInstance.Patch(AccessTools.Method(typeof(GenSpawn), "SpawningWipes"), new HarmonyMethod(patchType, "SpawningWipesPrefix", null));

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
    [Obsolete]
    public static bool SpawningWipesPrefix(ref bool __result, BuildableDef newEntDef, BuildableDef oldEntDef)
    {
        var newThingDef = newEntDef as ThingDef;
        var oldThingDef = oldEntDef as ThingDef;
        if (newThingDef == null || oldThingDef == null
            || newThingDef.category == ThingCategory.Attachment
            || newThingDef.category == ThingCategory.Mote
            || newThingDef.category == ThingCategory.Filth
            || newThingDef.category == ThingCategory.Projectile
            || !oldThingDef.destroyable 
            || newThingDef.category == ThingCategory.Plant)
        {
            __result = false;
            return false;
        }

        if (oldThingDef.category == ThingCategory.Filth && newThingDef.passability != Traversability.Standable
            || oldThingDef.category == ThingCategory.Item && newThingDef.passability == Traversability.Impassable && newThingDef.surfaceType == SurfaceType.None
            || newThingDef.EverTransmitsPower && oldThingDef == ThingDefOf.PowerConduit
            || newThingDef.IsFrame && GenSpawn.SpawningWipes(newThingDef.entityDefToBuild, oldEntDef))
        {
            __result = true;
            return false;
        }

        var newBuildableDef = GenConstruct.BuiltDefOf(newThingDef);
        var oldBuildableDef2 = GenConstruct.BuiltDefOf(oldThingDef);
        if (newBuildableDef == null || oldBuildableDef2 == null)
        {
            __result = false;
            return false;
        }
            
        var newBuildEntityDef = newThingDef.entityDefToBuild as ThingDef;
        if (oldThingDef.IsBlueprint)
        {
            if (newThingDef.IsBlueprint)
            {
                if (newBuildEntityDef != null && newBuildEntityDef.building != null && newBuildEntityDef.building.canPlaceOverWall && oldThingDef.entityDefToBuild is ThingDef && ((ThingDef)oldThingDef.entityDefToBuild == ThingDefOf.Wall || ((ThingDef)oldThingDef.entityDefToBuild).thingClass == typeof(GL_Building) ))
                {
                    __result = true;
                    return false;
                }
                if (oldThingDef.entityDefToBuild is TerrainDef)
                {
                    if (newThingDef.entityDefToBuild is ThingDef && ((ThingDef)newThingDef.entityDefToBuild).coversFloor || newThingDef.entityDefToBuild is TerrainDef)
                    {
                        __result = true;
                        return false;
                    }
                }
            }
            __result = oldThingDef.entityDefToBuild == ThingDefOf.PowerConduit && newThingDef.entityDefToBuild is ThingDef && ((ThingDef)newThingDef.entityDefToBuild).EverTransmitsPower;
            return false;
        }
        if ((oldThingDef.IsFrame || oldThingDef.IsBlueprint) && oldThingDef.entityDefToBuild is TerrainDef)
        {
            if (newBuildableDef is ThingDef thingDef4 && !thingDef4.CoexistsWithFloors)
            {
                __result = true;
                return false;
            }
        }
        if (oldThingDef == ThingDefOf.ActiveDropPod)
        {
            __result = false;
            return false;
        }
        if (newThingDef == ThingDefOf.ActiveDropPod)
        {
            __result = oldThingDef != ThingDefOf.ActiveDropPod && (oldThingDef.category == ThingCategory.Building && oldThingDef.passability == Traversability.Impassable);
            return false;
        }
        if (newThingDef.IsEdifice())
        {
            if (newThingDef.blockPlants && oldThingDef.category == ThingCategory.Plant || newBuildableDef is not TerrainDef && oldBuildableDef2.IsEdifice())
            {
                __result = true;
                return false;
            }
        }
        __result = false;
        return false;
    }
}
[DefOf]
public static class WallDefOf
{
    public static ThingDef RGK_Wall;
    public static ThingDef GL_Wall;
}
public class GL_Building : Building;
