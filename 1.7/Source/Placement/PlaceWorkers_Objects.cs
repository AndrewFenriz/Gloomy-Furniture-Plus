using Verse;

namespace GloomyFurniturePlus.Placement;

public class PlaceWorker_PassableObject : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
    {
        return PlaceWorkerUtility.CheckPlacement(!loc.Impassable(map), "PassableObject_CantPass");
    }
}

public class PlaceWorker_StandableObject : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
    {
        return PlaceWorkerUtility.CheckPlacement(loc.Standable(map), "StandableObject_CantPass");
    }
}

internal static class PlaceWorkerUtility
{
    public static AcceptanceReport CheckPlacement(bool canPlace, string rejectionReason)
    {
        if (canPlace)
        {
            return true;
        }

        return rejectionReason.Translate();
    }
}
