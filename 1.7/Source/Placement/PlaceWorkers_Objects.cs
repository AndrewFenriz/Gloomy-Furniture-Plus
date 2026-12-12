using Verse;

namespace GloomyFurniturePlus.Placement;

public class PlaceWorker_PassableObject : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
    {
        if (loc.Impassable(map))
        {
            return "PassableObject_CantPass".Translate();
        }

        return true;
    }
}

public class PlaceWorker_StandableObject : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
    {
        if (!loc.Standable(map))
        {
            return "StandableObject_CantPass".Translate();
        }

        return true;
    }
}
