using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace GloomyFurniturePlus.Components;

public class Window_GloomyDecoSign : Window
{
    private const float FooterHeight = 40f;

    private const float SearchHeight = 32f;

    public List<CompGloomyDecoSign> comps = new();

    public List<ThingDef> thingDefs = new();

    public ThingDef thingDef;

    private Vector2 scrollPosition;

    private string search = string.Empty;

    public override Vector2 InitialSize => new(Verse.UI.screenWidth / 3f, Verse.UI.screenHeight / 2f);

    public override void DoWindowContents(Rect inRect)
    {
        var gridWidth = inRect.width * 0.62f;
        var searchRect = new Rect(inRect.x, inRect.y, gridWidth, SearchHeight);
        search = Widgets.TextField(searchRect, search);

        var listHeight = inRect.height - SearchHeight - FooterHeight;
        var listRect = new Rect(inRect.x, searchRect.yMax + 4f, gridWidth, listHeight);
        var infoRect = new Rect(listRect.xMax + 8f, inRect.y, inRect.width - gridWidth - 8f, listHeight);

        var filteredDefs = thingDefs
            .Where(def => string.IsNullOrEmpty(search) ||
                          def.label.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();

        var cellSize = Mathf.Clamp(gridWidth / 5f, 48f, 72f);
        var columns = Mathf.Max(1, Mathf.FloorToInt(gridWidth / cellSize));
        var rows = Mathf.CeilToInt(filteredDefs.Count / (float)columns);
        var viewRect = new Rect(0f, 0f, listRect.width - 16f, rows * cellSize);
        Widgets.BeginScrollView(listRect, ref scrollPosition, viewRect, true);

        var previewDef = thingDef;
        for (var i = 0; i < filteredDefs.Count; i++)
        {
            var def = filteredDefs[i];
            var column = i % columns;
            var row = i / columns;
            var buttonRect = new Rect(column * cellSize, row * cellSize, cellSize, cellSize);

            if (Mouse.IsOver(buttonRect))
            {
                previewDef = def;
            }

            if (def == thingDef)
            {
                Widgets.DrawHighlightSelected(buttonRect);
            }

            TooltipHandler.TipRegion(buttonRect, $"{def.LabelCap}\n{def.description}");
            if (Widgets.ButtonImage(buttonRect, def.uiIcon, def.graphic.Color, true))
            {
                SoundStarter.PlayOneShotOnCamera(SoundDefOf.Mouseover_Command, null);
                thingDef = def;
            }
        }

        Widgets.EndScrollView();

        if (previewDef != null)
        {
            Widgets.Label(new Rect(infoRect.x, infoRect.y, infoRect.width, infoRect.height),
                $"{previewDef.LabelCap}\n\n{previewDef.description}");
        }

        var buttonWidth = (inRect.width - 8f) / 2f;
        var applyRect = new Rect(inRect.x, inRect.yMax - FooterHeight, buttonWidth, FooterHeight - 4f);
        var cancelRect = new Rect(applyRect.xMax + 8f, applyRect.y, buttonWidth, applyRect.height);

        if (Widgets.ButtonText(applyRect, "GD_Apply".Translate()))
        {
            foreach (var signComp in comps)
            {
                signComp.SetThingDef(thingDef);
            }

            Close();
        }

        if (Widgets.ButtonText(cancelRect, "GD_Cancel".Translate()))
        {
            Close();
        }
    }
}
