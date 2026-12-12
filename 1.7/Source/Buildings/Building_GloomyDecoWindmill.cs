using UnityEngine;
using Verse;

namespace Gloomylynx.Buildings;

public class Building_GloomyDecoWindmill : Building
{
    private static readonly Vector3 FixedOffset = new(0.02f, 0.5f, 0.58f);

    private static readonly Quaternion Tilt = Quaternion.Euler(new Vector3(-15f, 0f, 0f));

    private float rotation = Rand.Range(0f, 360f);

    private Mesh mesh;

    private Material wingMaterial;

    protected override void Tick()
    {
        base.Tick();
        if (Map != null)
        {
            rotation = (rotation + Map.windManager.WindSpeed) % 360f;
        }
    }

    protected override void DrawAt(Vector3 drawLoc, bool flip = false)
    {
        base.DrawAt(drawLoc, flip);
        mesh ??= new GraphicMeshSet(4f, 4f).MeshAt(Rot4.North);
        wingMaterial ??= GraphicDatabase.Get<Graphic_Single>("Things/Building/GloomyDeco/Outdoor/Windmill_Wing",
            ShaderDatabase.CutoutComplex, Vector2.zero, DrawColor).MatSingle;

        Graphics.DrawMesh(mesh, drawLoc + FixedOffset, Tilt * Quaternion.Euler(0f, 0f, -rotation), wingMaterial, 0);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref rotation, "rotation");
    }
}