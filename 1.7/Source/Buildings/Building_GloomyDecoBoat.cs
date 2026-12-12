using RimWorld;
using UnityEngine;
using Verse;

namespace GloomyFurniturePlus.Buildings;

public class Building_GloomyDecoBoat : Building
{
    private Vector3 drawOffset;

    private float bobPhase = Rand.Range(0f, Mathf.PI * 2f);

    private int ticksUntilSplash;

    protected override void Tick()
    {
        base.Tick();

        if (ticksUntilSplash <= 0)
        {
            var splashPosition = DrawPos;
            if (Rotation == Rot4.East || Rotation == Rot4.West)
            {
                splashPosition.z -= 0.6f;
            }

            FleckMaker.WaterSplash(splashPosition, Map, 4f, 1f);
            ticksUntilSplash = 120;
        }
        else
        {
            ticksUntilSplash--;
        }

        bobPhase += 0.02f;
        if (bobPhase >= Mathf.PI * 2f)
        {
            bobPhase = 0f;
        }

        drawOffset.z = 0.08f * Mathf.Sin(bobPhase);
    }

    protected override void DrawAt(Vector3 drawLoc, bool flip = false)
    {
        base.DrawAt(drawLoc + drawOffset, flip);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref bobPhase, "bobPhase");
        Scribe_Values.Look(ref ticksUntilSplash, "ticksUntilSplash");
    }
}
