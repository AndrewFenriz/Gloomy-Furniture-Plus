using RimWorld;
using Verse;

namespace GloomyFurniturePlus.Components;

public class CompProperties_SecondLayerFollow : CompProperties
{
    public GraphicData graphicData;

    public bool drawOnlySouth;

    public AltitudeLayer altitudeLayer = AltitudeLayer.MoteOverhead;

    public float Altitude => altitudeLayer.AltitudeFor();

    public CompProperties_SecondLayerFollow()
    {
        compClass = typeof(CompSecondLayerFollow);
    }
}

public class CompSecondLayerFollow : ThingComp
{
    private Graphic graphicInt;

    public CompProperties_SecondLayerFollow Props => (CompProperties_SecondLayerFollow)props;

    public virtual Graphic Graphic
    {
        get
        {
            if (graphicInt != null)
            {
                return graphicInt;
            }

            if (Props.graphicData == null)
            {
                Log.ErrorOnce($"[GloomyFurniture] {parent.def} has no SecondLayer graphicData but we are trying to access it.", 764532);
                return BaseContent.BadGraphic;
            }

            graphicInt = Props.graphicData.GraphicColoredFor(parent);
            return graphicInt;
        }
    }

    public override void PostDraw()
    {
        if (Props.drawOnlySouth && parent.Rotation != Rot4.South)
        {
            return;
        }

        Graphic.Draw(GenThing.TrueCenter(parent.Position, parent.Rotation, parent.def.size, Props.Altitude), parent.Rotation, parent);
    }
}
