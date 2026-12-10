using Verse;

namespace Gloomylynx;

public class PlaceWorker_WallAttachmentNearby : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
    {
        /*
         * 맵 이내여야함
         * 조리대 위치쪽도 맵이내여야함
         *
         */
        //GenThing.TrueCenter(loc, rot, checkingDef.Size, checkingDef.Altitude)

        AcceptanceReport result = false;

        var cellRect = GenAdj.OccupiedRect(loc, rot, checkingDef.Size);

        var needWallFlag = false;
        var isInBound = true;
        foreach (var c in cellRect)
        {
            var addonTarget = c - rot.FacingCell;

            if (!c.Impassable(map))
            {
                result = "WallAttachment_WarningNeedWall".Translate();
                needWallFlag = true;
            }
            if (!c.InBounds(map) || !addonTarget.InBounds(map))
            {
                result = "OutOfBounds".Translate();
                isInBound = false;
            }

            if ((!c.InNoBuildEdgeArea(map) && !addonTarget.InNoBuildEdgeArea(map)) || DebugSettings.godMode)
                continue;

            result = "TooCloseToMapEdge".Translate();
            isInBound = false;
        }
        if (!needWallFlag && isInBound)
        {
            result = true;
        }  
        return result;
    }
}
