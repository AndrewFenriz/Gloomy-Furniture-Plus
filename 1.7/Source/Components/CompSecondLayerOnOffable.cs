using RimWorld;
using Verse;

namespace GloomyFurniturePlus.Components;

public class CompProperties_SecondLayerOnOffable : CompProperties
{
    public GraphicData graphicDataOn;

    public GraphicData graphicDataOff;

    public AltitudeLayer altitudeLayer = AltitudeLayer.MoteOverhead;

    public float Altitude => altitudeLayer.AltitudeFor();

    public CompProperties_SecondLayerOnOffable()
    {
        compClass = typeof(CompSecondLayerOnOffable);
    }
}

public class CompSecondLayerOnOffable : ThingComp
{
    public CompRefuelable refuelableComp;

    public CompFlickable compFlickable;

    public Graphic graphicIntOn;

    public Graphic graphicIntOff;

    public CompProperties_SecondLayerOnOffable Props => (CompProperties_SecondLayerOnOffable)props;

    public virtual Graphic GraphicOn
    {
        get
        {
            if (graphicIntOn != null)
            {
                return graphicIntOn;
            }

            if (Props.graphicDataOn == null)
            {
                Log.ErrorOnce($"[GloomyFurniture] {parent.def} has no SecondLayerOnOffable graphicData but we are trying to access it.", 764532);
                return BaseContent.BadGraphic;
            }

            graphicIntOn = Props.graphicDataOn.Graphic;
            return graphicIntOn;
        }
    }

    public virtual Graphic GraphicOff
    {
        get
        {
            if (graphicIntOff != null)
            {
                return graphicIntOff;
            }

            if (Props.graphicDataOff == null)
            {
                Log.ErrorOnce($"[GloomyFurniture] {parent.def} - has no SecondLayerOnOffable graphicData but we are trying to access it.", 764532);
                return BaseContent.BadGraphic;
            }

            graphicIntOff = Props.graphicDataOff.Graphic;
            return graphicIntOff;
        }
    }

    public override void PostSpawnSetup(bool respawningAfterLoad)
    {
        base.PostSpawnSetup(respawningAfterLoad);
        refuelableComp = parent.GetComp<CompRefuelable>();
        compFlickable = parent.GetComp<CompFlickable>();
    }

    public override void PostDraw()
    {
        if (compFlickable.SwitchIsOn && refuelableComp.HasFuel)
        {
            DrawCallOn();
        }
        else
        {
            DrawCallOff();
        }
    }

    public void DrawCallOn()
    {
        GraphicOn.Draw(GenThing.TrueCenter(parent.Position, parent.Rotation, parent.def.size, Props.Altitude), parent.Rotation, parent);
    }

    public void DrawCallOff()
    {
        GraphicOff.Draw(GenThing.TrueCenter(parent.Position, parent.Rotation, parent.def.size, Props.Altitude), parent.Rotation, parent);
    }
}
