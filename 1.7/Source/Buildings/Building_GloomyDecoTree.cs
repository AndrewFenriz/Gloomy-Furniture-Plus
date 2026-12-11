using System;
using UnityEngine;
using Verse;

namespace Gloomylynx.Buildings;

public class Building_GloomyDecoTree : Building
{
    private static readonly Mesh TreeMesh = new GraphicMeshSet(4f, 4f).MeshAt(Rot4.North);

    private static readonly Vector3 TrunkOffset = new(0f, 0f, 0.8f);

    private static readonly Vector3 LeavesOffset = new(0f, 0.5f, 0.8f);

    private static readonly Color[] LeafColors =
    [
        new(0.3803f, 0.4352f, 0.1451f),
        new(0.6823f, 0.7921f, 0.4549f),
        new(0.7725f, 0.7686f, 0.4588f),
        new(0.7333f, 0.7333f, 0.4705f),
        new(0.745f, 0.7176f, 0.4745f),
        new(0.9058f, 0.6666f, 0.3372f)
    ];

    private Material trunkMaterial;

    private Material leavesMaterial;

    private int cachedLeafColorIndex = -1;

    private int ticksUntilLeafFall = -1;

    protected override void Tick()
    {
        base.Tick();

        if (ticksUntilLeafFall < 0)
        {
            ticksUntilLeafFall = Rand.Range(30, 300);
        }
        else if (ticksUntilLeafFall-- <= 0)
        {
            ticksUntilLeafFall = Rand.Range(30, 300);
            MakeFallLeaf();
        }
    }

    protected override void DrawAt(Vector3 drawLoc, bool flip = false)
    {
        trunkMaterial ??= GraphicDatabase.Get<Graphic_Single>("GloomyDeco/Tree", ShaderDatabase.Cutout,
            Vector2.one, DrawColor).MatSingle;

        var colorIndex = GetLeafColorIndex(Map.mapTemperature.OutdoorTemp);
        if (colorIndex != cachedLeafColorIndex)
        {
            leavesMaterial = GraphicDatabase.Get<Graphic_Single>("GloomyDeco/TreeLeaf", ShaderDatabase.Cutout,
                Vector2.one, LeafColors[colorIndex]).MatSingle;
            cachedLeafColorIndex = colorIndex;
        }

        Graphics.DrawMesh(TreeMesh, drawLoc + TrunkOffset, Rotation.AsQuat, trunkMaterial, 0);
        Graphics.DrawMesh(TreeMesh, drawLoc + LeavesOffset, Rotation.AsQuat, leavesMaterial, 0);
        Graphic.ShadowGraphic?.Draw(DrawPos, Rotation, this);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref ticksUntilLeafFall, "ticksUntilLeafFall", -1);
    }

    private void MakeFallLeaf()
    {
        var outdoorTemperature = Map.mapTemperature.OutdoorTemp;
        var leafIndex = GetLeafColorIndex(outdoorTemperature);
        var leafDef = DefDatabase<ThingDef>.GetNamed($"GloomyDeco_Mote_Tree{leafIndex + 1}Leaf");
        var leaf = (MoteThrown)ThingMaker.MakeThing(leafDef);
        leaf.Scale = Rand.Range(0.4f, 0.6f);
        leaf.rotationRate = Rand.Range(-90f, 90f);
        leaf.exactPosition = DrawPos + new Vector3(Rand.Range(-1.2f, 1.2f), 0f, Rand.Range(0.4f, 1.6f));
        leaf.SetVelocity(Rand.Range(150, 210), Rand.Range(0.4f, 0.8f));
        GenSpawn.Spawn(leaf, Position, Map, WipeMode.Vanish);
    }

    private static int GetLeafColorIndex(float temperature)
    {
        if (temperature >= 21f)
        {
            return 0;
        }

        if (temperature >= 16f)
        {
            return 1;
        }

        if (temperature >= 11f)
        {
            return 2;
        }

        if (temperature >= 6f)
        {
            return 3;
        }

        return temperature >= 1f ? 4 : 5;
    }
}