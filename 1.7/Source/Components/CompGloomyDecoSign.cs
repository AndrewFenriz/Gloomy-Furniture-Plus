using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace GloomyFurniturePlus.Components;

[StaticConstructorOnStartup]
public class CompGloomyDecoSign : ThingComp
{
    private static readonly Dictionary<ThingDef, Material> CropMaterials = new();

    private static readonly Mesh CropMesh = new GraphicMeshSet(0.34f, 0.34f).MeshAt(Rot4.North);

    private static readonly Mesh SignMesh = new GraphicMeshSet(1.5f, 1.5f).MeshAt(Rot4.North);

    private static readonly Texture2D SelectCropIcon = ContentFinder<Texture2D>.Get("UI/Commands/SetPlantToGrow");

    private static List<ThingDef> allowedThingDefs;

    public ThingDef thingDef = ThingDefOf.RawPotatoes;

    private Material cropMaterial;

    private Material signMaterial;

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Defs.Look(ref thingDef, "thingDef");
        if (Scribe.mode == LoadSaveMode.PostLoadInit && thingDef == null)
        {
            thingDef = ThingDefOf.RawPotatoes;
        }
    }

    public override void PostDraw()
    {
        base.PostDraw();

        cropMaterial ??= GetCropMaterial(thingDef);
        signMaterial ??= GraphicDatabase.Get<Graphic_Single>("Things/Building/GloomyDeco/Props/SignUP",
            ShaderDatabase.CutoutComplex, Vector2.zero, parent.DrawColor).MatAt(parent.Rotation, parent);

        Graphics.DrawMesh(CropMesh, parent.DrawPos + new Vector3(0f, 0.1f, 0.2f),
            parent.Rotation.AsQuat, cropMaterial, 0);
        Graphics.DrawMesh(SignMesh, parent.DrawPos + new Vector3(0f, 0.09f, 0f),
            parent.Rotation.AsQuat, signMaterial, 0);
    }

    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        yield return new Gizmo_GloomyDecoSign
        {
            comp = this,
            thingDefs = AllowedThingDefs(),
            thingDef = thingDef,
            defaultLabel = Translator.Translate("GD_SelectCropLabel"),
            defaultDesc = Translator.Translate("GD_SelectCropDesc"),
            icon = SelectCropIcon
        };
    }

    private static List<ThingDef> AllowedThingDefs()
    {
        return allowedThingDefs ??= DefDatabase<ThingDef>.AllDefsListForReading
            .Where(def => def.plant is { Sowable: true, harvestedThingDef: not null })
            .Select(def => def.plant.harvestedThingDef)
            .Distinct()
            .ToList();
    }

    private static Material GetCropMaterial(ThingDef cropDef)
    {
        if (CropMaterials.TryGetValue(cropDef, out var material))
            return material;

        material = new Material(cropDef.graphic.MatSouth) { shader = ShaderDatabase.Cutout };
        CropMaterials.Add(cropDef, material);

        return material;
    }

    public void SetThingDef(ThingDef newThingDef)
    {
        thingDef = newThingDef;
        cropMaterial = null;
    }
}
