using System.Collections.Generic;
using GloomyFurniturePlus.Buildings;
using RimWorld;
using UnityEngine;
using Verse;

namespace GloomyFurniturePlus.Components;

public class Comp_GloomyBookshelfVisual : ThingComp
{
    private Graphic spineGraphicInt;

    private int lastFirstHeldBookId = int.MinValue;

    private Vector2 lastDrawSizeUsed = Vector2.zero;

    public CompProperties_GloomyBookshelfVisual Props => (CompProperties_GloomyBookshelfVisual)props;

    public Graphic SpineGraphic
    {
        get
        {
            if (parent is not Building_GloomyBookshelf shelf || string.IsNullOrEmpty(Props.bookSpineTexPath))
            {
                return null;
            }

            var firstId = shelf.HeldBooks.Count > 0 ? shelf.HeldBooks[0].thingIDNumber : 0;
            var drawSize = ResolveSpineDrawSize(shelf);

            if (spineGraphicInt != null && firstId == lastFirstHeldBookId && !((lastDrawSizeUsed - drawSize).sqrMagnitude > 1E-06f))
            {
                return spineGraphicInt;
            }

            var shader = Props.useCutoutComplexShader ? ShaderDatabase.CutoutComplex : ShaderDatabase.Cutout;
            spineGraphicInt = GraphicDatabase.Get<Graphic_Single>(
                Props.bookSpineTexPath,
                shader,
                drawSize,
                parent.DrawColor);
            lastFirstHeldBookId = firstId;
            lastDrawSizeUsed = drawSize;

            return spineGraphicInt;
        }
    }

    private Vector2 ResolveSpineDrawSize(Building_GloomyBookshelf shelf)
    {
        Vector2 baseSize;

        if (shelf.HeldBooks.Count > 0)
        {
            baseSize = shelf.HeldBooks[0].VerticalGraphic.drawSize;
        }
        else
        {
            var bookProps = ThingDefOf.TextBook.GetCompProperties<CompProperties_Book>();
            var verticalGraphic = bookProps?.verticalGraphic;
            baseSize = verticalGraphic is { drawSize.sqrMagnitude: > 0.0001f }
                ? verticalGraphic.drawSize
                : ThingDefOf.TextBook.graphicData.drawSize;
        }

        if (shelf.HeldBooks.Count == 0 &&
            (baseSize.sqrMagnitude < 0.0001f ||
             (Mathf.Abs(baseSize.x - 1f) < 0.001f && Mathf.Abs(baseSize.y - 1f) < 0.001f)))
        {
            baseSize = Props.bookSpineBaseDrawSize;
        }

        return baseSize * Props.bookScale;
    }

    public void InvalidateSpineGraphic()
    {
        spineGraphicInt = null;
        lastFirstHeldBookId = int.MinValue;
        lastDrawSizeUsed = Vector2.zero;
    }
}

public class CompProperties_GloomyBookshelfVisual : CompProperties
{
    public CompProperties_GloomyBookshelfVisual()
    {
        compClass = typeof(Comp_GloomyBookshelfVisual);
    }

    public bool matchVanillaBookcaseMetrics = false;

    public float bookSpacingAlong = -1f;

    public string bookSpineTexPath = "Things/Building/Furniture/BookBox_book";

    public bool UseVanillaBookSpacing => bookSpacingAlong < 0f;

    public float EffectiveSpacingAlong()
    {
        return !UseVanillaBookSpacing ? bookSpacingAlong : 0.155f;
    }

    public Vector3 bookOriginOffset = new(-0.38f, 0.018292684f, 0.07f);

    public Vector3 bookAlongStep = new(0.155f, 0f, 0f);

    public Vector3 secondFloorOffset = new(0f, 0.012f, -0.13f);

    public float bookScale = 1f;

    public int booksPerRow = 5;

    public bool useCutoutComplexShader = false;

    public Vector2 bookSpineBaseDrawSize = new(0.8f, 0.8f);

    public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
    {
        foreach (var error in base.ConfigErrors(parentDef))
        {
            yield return error;
        }

        if (booksPerRow <= 0)
        {
            yield return $"{parentDef.defName} CompProperties_GloomyBookshelfVisual: booksPerRow must be > 0.";
        }
    }
}
