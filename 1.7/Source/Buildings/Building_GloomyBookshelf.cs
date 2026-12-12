using GloomyFurniturePlus.Components;
using RimWorld;
using UnityEngine;
using Verse;

namespace GloomyFurniturePlus.Buildings;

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
        {
            return drawLoc + p.bookOriginOffset + (p.bookAlongStep * slotInRow) + rowShift;
        }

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
