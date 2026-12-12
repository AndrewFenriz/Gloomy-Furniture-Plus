using System.Collections.Generic;
using RimWorld;
using Verse;

namespace GloomyFurniturePlus.Components;

[StaticConstructorOnStartup]
public class CompFireOverlayRotatable : CompFireOverlay
{
    private List<Rot4> showList = [];

    public CompFlickable compFlickable;

    public CompPowerTrader compPower;

    public override void PostDraw()
    {
        foreach (var rotation in showList)
        {
            if (rotation != parent.Rotation)
            {
                continue;
            }

            if (compPower != null)
            {
                if (compPower.PowerOn)
                {
                    DrawCall();
                }
            }
            else if (refuelableComp != null)
            {
                if (refuelableComp.HasFuel && compFlickable.SwitchIsOn)
                {
                    DrawCall();
                }
            }
            else if (compFlickable.SwitchIsOn)
            {
                DrawCall();
            }

            return;
        }
    }

    public void DrawCall()
    {
        var drawPosition = parent.DrawPos;
        drawPosition.y += 0.046875f;
        FireGraphic.Draw(drawPosition, Rot4.North, parent);
    }

    public override void PostSpawnSetup(bool respawningAfterLoad)
    {
        base.PostSpawnSetup(respawningAfterLoad);
        showList = ((CompProperties_FireOverlayRotatable)props).showRotateList;
        compFlickable = parent.GetComp<CompFlickable>();
        compPower = parent.GetComp<CompPowerTrader>();
    }
}

public class CompProperties_FireOverlayRotatable : CompProperties_FireOverlay
{
    public List<Rot4> showRotateList = new();

    public override void ResolveReferences(ThingDef parentDef)
    {
        base.ResolveReferences(parentDef);
        if (showRotateList.Count > 0)
        {
            return;
        }

        showRotateList.Add(Rot4.North);
        showRotateList.Add(Rot4.South);
        showRotateList.Add(Rot4.East);
        showRotateList.Add(Rot4.West);
    }
}
