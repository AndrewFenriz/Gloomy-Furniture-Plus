using UnityEngine;
using Verse;

namespace GloomyFurniturePlus.Buildings;

public class Building_GloomyDecoScarecrow : Building
{
    private static readonly Mesh OverlayMesh = new GraphicMeshSet(1.4f, 1.4f).MeshAt(Rot4.North);

    private static readonly Vector3 OverlayOffset = new(0f, 0.1f, 0f);

    private Graphic overlayGraphic;

    protected override void DrawAt(Vector3 drawLoc, bool flip = false)
    {
        base.DrawAt(drawLoc, flip);

        overlayGraphic ??= GraphicDatabase.Get<Graphic_Multi>("Things/Building/GloomyDeco/Outdoor/ScarecrowUP");
        Graphics.DrawMesh(OverlayMesh, drawLoc + OverlayOffset, Rot4.North.AsQuat,
            overlayGraphic.MatAt(Rotation, this), 0);
    }
}
