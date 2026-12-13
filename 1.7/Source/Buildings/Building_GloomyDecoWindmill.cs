using UnityEngine;
using Verse;

namespace GloomyFurniturePlus.Buildings;

public class Building_GloomyDecoWindmill : Building
{
    private static readonly Mesh WingMesh = new GraphicMeshSet(4f, 4f).MeshAt(Rot4.North);

    private static readonly Vector3 WingMeshCenter = WingMesh.bounds.center;

    private static readonly Vector3 WingMeshNormal = WingMesh.normals[0];

    private static readonly Vector3 FixedOffset = new(0.02f, 0.5f, 0.58f);

    private static readonly Quaternion WheelOrientation = Quaternion.Euler(-15f, 0f, 0f);

    private float rotation = Rand.Range(0f, 360f);

    private Material wingMaterial;

    protected override void Tick()
    {
        base.Tick();
        if (Map != null)
        {
            rotation = Mathf.Repeat(rotation + Map.windManager.WindSpeed, 360f);
        }
    }

    protected override void DrawAt(Vector3 drawLoc, bool flip = false)
    {
        base.DrawAt(drawLoc, flip);
        wingMaterial ??= GraphicDatabase.Get<Graphic_Single>("Things/Building/GloomyDeco/Outdoor/Windmill_Wing",
            ShaderDatabase.CutoutComplex, Vector2.zero, DrawColor).MatSingle;

        var wheelRotation = WheelOrientation * Quaternion.AngleAxis(-rotation, WingMeshNormal);
        Graphics.DrawMesh(WingMesh, drawLoc + FixedOffset - wheelRotation * WingMeshCenter, wheelRotation, wingMaterial, 0);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref rotation, "rotation");
    }
}
