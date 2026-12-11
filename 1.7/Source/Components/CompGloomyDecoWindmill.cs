using UnityEngine;
using Verse;

namespace Gloomylynx.Components;

public class CompGloomyDecoWindmill : ThingComp
{
    private static readonly Vector3 FixedOffset = new(0.02f, 0.5f, 0.58f);

    private static readonly Quaternion Tilt = Quaternion.Euler(new Vector3(-15f, 0f, 0f));

    private float rotation = Rand.Range(0f, 360f);

    private Mesh mesh;

    private Material wingMaterial;

    public override void CompTick()
    {
        base.CompTick();
        rotation += parent.Map.windManager.WindSpeed;
        if (rotation >= 360f)
        {
            rotation %= 360f;
        }
    }

    public override void PostDraw()
    {
        base.PostDraw();
        mesh ??= new GraphicMeshSet(4f, 4f).MeshAt(Rot4.North);
        wingMaterial ??= GraphicDatabase.Get<Graphic_Single>("Things/Building/GloomyDeco/Outdoor/Windmill_Wing",
            ShaderDatabase.CutoutComplex, Vector2.zero, parent.DrawColor).MatSingle;

        Graphics.DrawMesh(mesh, parent.DrawPos + FixedOffset, Tilt * GenMath.ToQuat(-rotation), wingMaterial, 0);
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref rotation, "rotation");
    }
}