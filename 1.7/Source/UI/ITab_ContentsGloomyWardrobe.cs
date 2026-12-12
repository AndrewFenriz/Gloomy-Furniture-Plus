using System.Collections.Generic;
using System.Linq;
using GloomyFurniturePlus.Buildings;
using RimWorld;
using UnityEngine;
using Verse;

namespace GloomyFurniturePlus.UI;

public class ITab_ContentsGloomyWardrobe : ITab_ContentsBase
{
    private static readonly CachedTexture DropTex = new("UI/Buttons/Drop");

    public override IList<Thing> container => Wardrobe.GetDirectlyHeldThings().ToList();

    public override bool IsVisible => SelThing != null && base.IsVisible;

    public Building_GloomyWardrobe Wardrobe => SelThing as Building_GloomyWardrobe;

    public override bool VisibleInBlueprintMode => false;

    public ITab_ContentsGloomyWardrobe()
    {
        labelKey = "TabCasketContents";
        containedItemsKey = "TabCasketContents";
    }

    protected override void DoItemsLists(Rect inRect, ref float curY)
    {
        ListApparel(inRect, container, ref curY);
    }

    private void ListApparel(Rect inRect, IList<Thing> things, ref float curY)
    {
        GUI.BeginGroup(inRect);
        Widgets.ListSeparator(ref curY, inRect.width, containedItemsKey.Translate());
        var any = false;
        for (var i = 0; i < things.Count; i++)
        {
            if (things[i] is not Apparel apparel)
            {
                continue;
            }

            any = true;
            DoRow(apparel, inRect.width, i, ref curY);
        }

        if (!any)
        {
            Widgets.NoneLabel(ref curY, inRect.width);
        }

        GUI.EndGroup();
    }

    private void DoRow(Apparel apparel, float width, int index, ref float curY)
    {
        var rect = new Rect(0f, curY, width, 28f);
        Widgets.InfoCardButton(0f, curY, apparel);
        if (Mouse.IsOver(rect))
        {
            Widgets.DrawHighlightSelected(rect);
        }
        else if (index % 2 == 1)
        {
            Widgets.DrawLightHighlight(rect);
        }

        var dropRect = new Rect(rect.width - 24f, curY, 24f, 24f);
        if (Widgets.ButtonImage(dropRect, DropTex.Texture))
        {
            if (!(from cell in Wardrobe.OccupiedRect().AdjacentCells
                  where cell.Walkable(Wardrobe.Map)
                  select cell).TryRandomElement(out var position))
            {
                position = Wardrobe.Position;
            }

            Wardrobe.GetDirectlyHeldThings().TryDrop(apparel, position, Wardrobe.Map, ThingPlaceMode.Near, 1, out var dropped);
            if (dropped != null && dropped.TryGetComp(out CompForbiddable compForbiddable))
            {
                compForbiddable.Forbidden = true;
            }
        }
        else if (Widgets.ButtonInvisible(rect))
        {
            Find.Selector.ClearSelection();
            Find.Selector.Select(apparel);
        }

        TooltipHandler.TipRegionByKey(dropRect, "EjectApparelTooltip");
        Widgets.ThingIcon(new Rect(24f, curY, 28f, 28f), apparel);
        var labelRect = new Rect(60f, curY, rect.width - 36f, rect.height);
        labelRect.xMax = dropRect.xMin;
        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(labelRect, apparel.LabelCap.Truncate(labelRect.width));
        Text.Anchor = TextAnchor.UpperLeft;
        if (Mouse.IsOver(rect))
        {
            TargetHighlighter.Highlight(apparel, true, false);
            TooltipHandler.TipRegion(rect, apparel.DescriptionDetailed);
        }

        curY += 28f;
    }
}
