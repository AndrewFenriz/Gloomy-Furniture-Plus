using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace GloomyFurniturePlus.Components;

public class Gizmo_GloomyDecoSign : Command
{
    private readonly List<CompGloomyDecoSign> connectedComps = new();

    public CompGloomyDecoSign comp;

    public List<ThingDef> thingDefs;

    public ThingDef thingDef;

    public override void ProcessInput(Event ev)
    {
        base.ProcessInput(ev);
        AddComp(comp);

        Find.WindowStack.Add(new Window_GloomyDecoSign
        {
            forcePause = true,
            soundAppear = SoundDefOf.CommsWindow_Open,
            soundClose = SoundDefOf.CommsWindow_Close,
            comps = new List<CompGloomyDecoSign>(connectedComps),
            thingDefs = thingDefs,
            thingDef = thingDef
        });
    }

    public override bool InheritInteractionsFrom(Gizmo other)
    {
        if (other is Gizmo_GloomyDecoSign signGizmo)
        {
            AddComp(signGizmo.comp);
        }

        return false;
    }

    private void AddComp(CompGloomyDecoSign signComp)
    {
        if (signComp != null && !connectedComps.Contains(signComp))
        {
            connectedComps.Add(signComp);
        }
    }
}
