using RimWorld;
using UnityEngine;
using Verse;

namespace GloomyFurniturePlus.Components;

[StaticConstructorOnStartup]
public class CompGloomyDecoTrashCan : ThingComp
{
    private static readonly Material FilledBarMaterial =
        SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.6f, 0.56f, 0.13f), false);

    private static readonly Material EmptyBarMaterial =
        SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.3f, 0.3f, 0.3f), false);

    private float trash;

    private Material fillGraphicMaterial;

    public bool IsDirty => trash >= 1f;

    public bool NeedCleaning => trash >= 0.8f;

    public bool CanInput() => trash < 1f;

    public void Input()
    {
        trash = Mathf.Min(1f, trash + 0.1f);
    }

    public void Clean()
    {
        trash = 0f;
    }

    public override float GetStatOffset(StatDef stat)
    {
        var offset = base.GetStatOffset(stat);
        if (IsDirty && (stat == StatDefOf.Cleanliness || stat == StatDefOf.Beauty))
        {
            offset -= 30f;
        }

        return offset;
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref trash, "trash");
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            trash = Mathf.Clamp01(trash);
        }
    }

    public override void PostDraw()
    {
        base.PostDraw();

        fillGraphicMaterial ??= GraphicDatabase.Get<Graphic_Single>("Things/Building/GloomyDeco/Storage/TrashCanFull",
            ShaderDatabase.CutoutComplex, Vector2.one, parent.DrawColor).MatAt(parent.Rotation, parent);

        if (NeedCleaning)
        {
            Graphics.DrawMesh(MeshPool.plane10, parent.DrawPos + new Vector3(0f, 0.01f, 0f),
                parent.Rotation.AsQuat, fillGraphicMaterial, 0);
        }

        var bar = new GenDraw.FillableBarRequest
        {
            center = parent.DrawPos + new Vector3(0f, 0.05f, -0.3f),
            size = new Vector2(0.6f, 0.06f),
            fillPercent = trash,
            filledMat = FilledBarMaterial,
            unfilledMat = EmptyBarMaterial,
            margin = 0.15f,
            rotation = Rot4.East
        };
        bar.rotation.Rotate((RotationDirection)1);
        GenDraw.DrawFillableBar(bar);
    }
}
