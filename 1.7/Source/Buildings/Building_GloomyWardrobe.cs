using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace GloomyFurniturePlus.Buildings;

public class Building_GloomyWardrobe : Building, IThingHolderEvents<Apparel>, IHaulEnroute,
    IStorageGroupMember, IHaulDestination, IHaulSource, IApparelSource,
    ISearchableContents, IBeautyContainer
{
    private ThingOwner<Apparel> innerContainer;

    private StorageSettings settings;

    private StorageGroup storageGroup;

    private bool allowAutoWearFromWardrobe = true;

    private float cachedBeauty = -1f;

    public int MaximumApparel => def.building.maxItemsInCell * def.size.Area;

    public IReadOnlyList<Apparel> HeldApparel => innerContainer.InnerListForReading;

    public ThingOwner SearchableContents => innerContainer;

    public bool StorageTabVisible => true;

    public bool HaulSourceEnabled => true;

    public bool HaulDestinationEnabled => true;

    bool IApparelSource.ApparelSourceEnabled => allowAutoWearFromWardrobe;

    public bool RemoveApparel(Apparel apparel)
    {
        return innerContainer.Remove(apparel);
    }

    public Building_GloomyWardrobe()
    {
        innerContainer = new ThingOwner<Apparel>(this, false);
    }

    public void GetChildHolders(List<IThingHolder> outChildren)
    {
        ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings());
    }

    public ThingOwner GetDirectlyHeldThings()
    {
        return innerContainer;
    }

    public StorageSettings GetStoreSettings()
    {
        return storageGroup != null ? storageGroup.GetStoreSettings() : settings;
    }

    public StorageSettings GetParentStoreSettings()
    {
        return def.building.fixedStorageSettings;
    }

    public void Notify_SettingsChanged()
    {
        if (!Spawned)
        {
            return;
        }
        MapHeld.listerHaulables.Notify_HaulSourceChanged(this);
    }

    public bool Accepts(Thing t)
    {
        if (t is not Apparel apparel)
        {
            return false;
        }

        if (HeldApparel.Count >= MaximumApparel && !innerContainer.InnerListForReading.Contains(apparel))
        {
            return false;
        }

        return GetStoreSettings().AllowedToAccept(t) && innerContainer.CanAcceptAnyOf(t);
    }

    public int SpaceRemainingFor(ThingDef def)
    {
        return def is not { IsApparel: true } ? 0 : Mathf.Max(0, MaximumApparel - HeldApparel.Count);
    }

    StorageGroup IStorageGroupMember.Group
    {
        get => storageGroup;
        set => storageGroup = value;
    }

    bool IStorageGroupMember.DrawConnectionOverlay => Spawned;

    Map IStorageGroupMember.Map => MapHeld;

    string IStorageGroupMember.StorageGroupTag => def.building.storageGroupTag;

    StorageSettings IStorageGroupMember.StoreSettings => GetStoreSettings();

    StorageSettings IStorageGroupMember.ParentStoreSettings => GetParentStoreSettings();

    StorageSettings IStorageGroupMember.ThingStoreSettings => settings;

    bool IStorageGroupMember.DrawStorageTab => true;

    bool IStorageGroupMember.ShowRenameButton => Faction == Faction.OfPlayer;

    public float BeautyOffset
    {
        get
        {
            if (!(cachedBeauty < 0f))
            {
                return cachedBeauty - 0.001f;
            }

            var outdoors = this.GetRoom().PsychologicallyOutdoors;
            cachedBeauty = HeldApparel.Aggregate(0f, (b, a) => b + a.GetBeauty(outdoors));
            return cachedBeauty - 0.001f;
        }
    }

    string IBeautyContainer.BeautyOffsetExplanation => $"{"ContainedApparelBeauty".Translate()}: {BeautyOffset.ToStringWithSign()}";

    public void Notify_ItemAdded(Apparel item)
    {
        cachedBeauty = -1f;
        DirtyRoomStats();
        if (Spawned)
        {
            MapHeld.listerHaulables.Notify_AddedThing(item);
        }
    }

    public void Notify_ItemRemoved(Apparel item)
    {
        cachedBeauty = -1f;
        DirtyRoomStats();
    }

    public override void SpawnSetup(Map map, bool respawningAfterLoad)
    {
        base.SpawnSetup(map, respawningAfterLoad);
        if (storageGroup == null || map == storageGroup.Map)
        {
            return;
        }

        var storeSettings = storageGroup.GetStoreSettings();
        storageGroup.RemoveMember(this);
        storageGroup = null;
        settings.CopyFrom(storeSettings);
    }

    public override void PostMake()
    {
        base.PostMake();
        settings = new StorageSettings(this);
        if (def.building.defaultStorageSettings != null)
        {
            settings.CopyFrom(def.building.defaultStorageSettings);
        }
        DirtyRoomStats();
    }

    public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
    {
        if (storageGroup != null)
        {
            storageGroup.RemoveMember(this);
            storageGroup = null;
        }
        if (mode != DestroyMode.WillReplace)
        {
            innerContainer.TryDropAll(Position, base.Map, ThingPlaceMode.Near);
        }
        base.DeSpawn(mode);
    }

    public override void DrawExtraSelectionOverlays()
    {
        base.DrawExtraSelectionOverlays();
        if (Find.Selector.SingleSelectedThing == this)
        {
            var room = this.GetRoom();
            if (room is { ProperRoom: true })
            {
                room.DrawFieldEdges();
            }
        }
        StorageGroupUtility.DrawSelectionOverlaysFor(this);
    }

    public override string GetInspectString()
    {
        var text = base.GetInspectString();
        if (!Spawned)
        {
            return text;
        }
        if (!string.IsNullOrEmpty(text))
        {
            text += "\n";
        }
        if (storageGroup != null)
        {
            text += $"{"StorageGroupLabel".Translate()}: {storageGroup.RenamableLabel.CapitalizeFirst()} ";
            if (storageGroup.MemberCount > 1)
            {
                text += "(" + "NumBuildings".Translate(storageGroup.MemberCount).CapitalizeFirst() + ")\n";
            }
            else
            {
                text += "(" + "OneBuilding".Translate() + ")\n";
            }
        }
        text += "GL_WardrobeStoredInspect".Translate(HeldApparel.Count, MaximumApparel);
        text += "\n" + (allowAutoWearFromWardrobe
            ? "GL_Wardrobe_AutoWearOnInspect".Translate()
            : "GL_Wardrobe_AutoWearOffInspect".Translate());
        return text;
    }

    public override IEnumerable<Gizmo> GetGizmos()
    {
        foreach (var gizmo in base.GetGizmos())
        {
            yield return gizmo;
        }
        foreach (var gizmo2 in StorageSettingsClipboard.CopyPasteGizmosFor(GetStoreSettings()))
        {
            yield return gizmo2;
        }
        if (StorageTabVisible && MapHeld != null)
        {
            foreach (var gizmo3 in StorageGroupUtility.StorageGroupMemberGizmos(this))
            {
                yield return gizmo3;
            }
        }
        if (Faction == Faction.OfPlayer)
        {
            yield return new Command_Toggle
            {
                defaultLabel = "GL_Wardrobe_AutoWearLabel".Translate(),
                defaultDesc = "GL_Wardrobe_AutoWearDesc".Translate(),
                icon = allowAutoWearFromWardrobe ? TexCommand.ForbidOff : TexCommand.ForbidOn,
                isActive = () => allowAutoWearFromWardrobe,
                toggleAction = delegate
                {
                    allowAutoWearFromWardrobe = !allowAutoWearFromWardrobe;
                    if (Spawned && MapHeld != null)
                    {
                        MapHeld.listerHaulables.RecalculateAllInHaulSource(this);
                    }
                }
            };
        }
    }

    public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn selPawn)
    {
        foreach (var floatMenuOption in HaulSourceUtility.GetFloatMenuOptions(this, selPawn))
        {
            yield return floatMenuOption;
        }
        foreach (var ap in HeldApparel)
        {
            foreach (var floatMenuOption2 in ap.GetFloatMenuOptions(selPawn))
            {
                yield return floatMenuOption2;
            }
        }
        foreach (var floatMenuOption3 in base.GetFloatMenuOptions(selPawn))
        {
            yield return floatMenuOption3;
        }
    }

    private void DirtyRoomStats()
    {
        var room = this.GetRoom();
        room?.Notify_ContainedThingSpawnedOrDespawned(this);
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Deep.Look(ref innerContainer, "innerContainer", new object[] { this });
        Scribe_Deep.Look(ref settings, "settings", new object[] { this });
        Scribe_References.Look(ref storageGroup, "storageGroup");
        Scribe_Values.Look(ref allowAutoWearFromWardrobe, "allowAutoWearFromWardrobe", true);
    }
}
