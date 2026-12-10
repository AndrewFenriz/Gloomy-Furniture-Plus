using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace Gloomylynx;

/// <summary>
/// 글루미 책장: 남향일 때만 2열(1층 5권·2층 5권) 등 이미지.
/// 기본은 drawLoc + bookOriginOffset(1권) + bookAlongStep×슬롯. matchVanillaBookcaseMetrics=true면 바닐라 책장 수식 + bookOriginOffset 추가.
/// </summary>
public class Building_GloomyBookshelf : Building_Bookcase
{
    private static readonly Vector3 VanillaBookDrawOffset = new(0f, 0.018292684f, 0f);

    protected override void DrawAt(Vector3 drawLoc, bool flip = false)
    {
        if (def.drawerType == DrawerType.RealtimeOnly || !Spawned)
        {
            Graphic.Draw(drawLoc, flip ? Rotation.Opposite : Rotation, this);
        }

        SilhouetteUtility.DrawGraphicSilhouette(this, drawLoc);

        var comp = this.TryGetComp<Comp_GloomyBookshelfVisual>();
        if (comp == null || Rotation != Rot4.South)
        {
            return;
        }

        var p = comp.Props;
        var spine = comp.SpineGraphic;
        if (spine == null)
        {
            return;
        }

        var bookRot = BookRotationForDraw();

        var count = HeldBooks.Count;
        for (var i = 0; i < count; i++)
        {
            var slotInRow = i % p.booksPerRow;
            var secondRow = i >= p.booksPerRow;
            var loc = SlotWorldPosition(drawLoc, p, slotInRow, secondRow);
            spine.Draw(loc, bookRot, this);
        }
    }

    private Vector3 SlotWorldPosition(Vector3 drawLoc, CompProperties_GloomyBookshelfVisual p, int slotInRow, bool secondRow)
    {
        var rowShift = secondRow ? p.secondFloorOffset : Vector3.zero;

        if (!p.matchVanillaBookcaseMetrics)
            return drawLoc + p.bookOriginOffset + (p.bookAlongStep * slotInRow) + rowShift;

        var rot = Rotation.Rotated(RotationDirection.Counterclockwise);
        var num = p.EffectiveSpacingAlong();
        var a = rot.FacingCell.ToVector3() * num;
        var bRow = rot.FacingCell.ToVector3() * (-(float)p.booksPerRow * num * 0.5f);
        var b2 = RotOffsets[Rotation.AsInt];
        return drawLoc + bRow + b2 + VanillaBookDrawOffset + (a * slotInRow) + rowShift + p.bookOriginOffset;

    }

    private Rot4 BookRotationForDraw()
    {
        var opposite = Rotation.Opposite;
        if (opposite == Rot4.East || opposite == Rot4.West)
        {
            opposite = opposite.Opposite;
        }

        return opposite;
    }

    public override void Notify_ColorChanged()
    {
        this.TryGetComp<Comp_GloomyBookshelfVisual>()?.InvalidateSpineGraphic();
        base.Notify_ColorChanged();
    }
}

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
                return spineGraphicInt;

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
            var vg = bookProps?.verticalGraphic;
            baseSize = vg is { drawSize.sqrMagnitude: > 0.0001f } ? vg.drawSize : ThingDefOf.TextBook.graphicData.drawSize;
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

    /// <summary>true면 바닐라 책장 bRow·축·RotOffsets·DrawOffset; bookAlongStep·bookOriginOffset(일반 모드의 “첫 권”)은 무시.</summary>
    public bool matchVanillaBookcaseMetrics = false;

    /// <summary>
    /// 인접 슬롯 간 거리(월드). matchVanillaBookcaseMetrics 경로. 음수면 0.155 고정(이 책장은 남향에서만 책 표시). 0 이상이면 그 값.
    /// </summary>
    public float bookSpacingAlong = -1f;

    public string bookSpineTexPath = "Things/Building/Furniture/GL_BookBox_book";

    /// <summary>bookSpacingAlong &lt; 0이면 0.155 사용.</summary>
    public bool UseVanillaBookSpacing => bookSpacingAlong < 0f;

    public float EffectiveSpacingAlong()
    {
        return !UseVanillaBookSpacing ? bookSpacingAlong : 0.155f;
    }

    /// <summary>일반 모드: 1권(슬롯1) 중심 = drawLoc + 이 값. 바닐라 모드: 바닐라 좌표에 더함.</summary>
    public Vector3 bookOriginOffset = new(-0.38f, 0.018292684f, 0.07f);

    /// <summary>일반 모드: 슬롯마다 더하는 벡터(슬롯1→2→…).</summary>
    public Vector3 bookAlongStep = new(0.155f, 0f, 0f);

    /// <summary>2층(슬롯 6~10)에 더하는 오프셋.</summary>
    public Vector3 secondFloorOffset = new(0f, 0.012f, -0.13f);

    public float bookScale = 1f;

    public int booksPerRow = 5;

    /// <summary>텍스처에 마스크가 있으면 true. false면 바닐라 책 VerticalGraphic과 같은 Cutout.</summary>
    public bool useCutoutComplexShader = false;

    /// <summary>책이 없을 때 VerticalGraphic drawSize를 못 쓰면 이 값(보조).</summary>
    public Vector2 bookSpineBaseDrawSize = new(0.8f, 0.8f);

    public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
    {
        foreach (var err in base.ConfigErrors(parentDef))
        {
            yield return err;
        }

        if (booksPerRow <= 0)
        {
            yield return $"{parentDef.defName} CompProperties_GloomyBookshelfVisual: booksPerRow must be > 0.";
        }
    }
}
