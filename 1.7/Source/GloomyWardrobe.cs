using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace Gloomylynx;

/// <summary>
/// 책장과 동일한 보관(ThingOwner) 패턴. IApparelSource + 기본 true로 의류 정책 자동 착용 허용, 지즈모로 끄면 저장 전용.
/// </summary>
public class Building_GloomyWardrobe : Building, IThingHolderEvents<Apparel>, IHaulEnroute,
    IStorageGroupMember, IHaulDestination, IHaulSource, IApparelSource,
    ISearchableContents, IBeautyContainer
{
    private ThingOwner<Apparel> innerContainer;

    private StorageSettings settings;

    private StorageGroup storageGroup;

    /// <summary>
    /// true면 의류 정책(JobGiver_OptimizeApparel)이 여기서 꺼내 입을 수 있음. false면 저장 전용(이전 무한 Wear 이슈 회피).
    /// </summary>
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
        if (!(t is Apparel))
        {
            return false;
        }

        if (HeldApparel.Count < MaximumApparel)
            return GetStoreSettings().AllowedToAccept(t) && innerContainer.CanAcceptAnyOf(t);

        var ap = t as Apparel;
        if (!innerContainer.InnerListForReading.Contains(ap))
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
            if (!(cachedBeauty < 0f)) return cachedBeauty - 0.001f;
            var outdoors = this.GetRoom().PsychologicallyOutdoors;
            cachedBeauty = HeldApparel.Aggregate(0f, (b, a) => b + a.GetBeauty(outdoors));
            return cachedBeauty - 0.001f;
        }
    }

    string IBeautyContainer.BeautyOffsetExplanation =>
        string.Format("{0}: {1}", "ContainedApparelBeauty".Translate(), BeautyOffset.ToStringWithSign());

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
            return;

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
            text += string.Format("{0}: {1} ", "StorageGroupLabel".Translate(), storageGroup.RenamableLabel.CapitalizeFirst());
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

public class ITab_ContentsGloomyWardrobe : ITab_ContentsBase
{
    private static readonly CachedTexture DropTex = new("UI/Buttons/Drop");

    public override IList<Thing> container =>
        Wardrobe.GetDirectlyHeldThings().ToList();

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
            if (things[i] is not Apparel ap)
                continue;

            any = true;
            DoRow(ap, inRect.width, i, ref curY);
        }
        if (!any)
        {
            Widgets.NoneLabel(ref curY, inRect.width);
        }
        GUI.EndGroup();
    }

    private void DoRow(Apparel apparel, float width, int i, ref float curY)
    {
        var rect = new Rect(0f, curY, width, 28f);
        Widgets.InfoCardButton(0f, curY, apparel);
        if (Mouse.IsOver(rect))
        {
            Widgets.DrawHighlightSelected(rect);
        }
        else if (i % 2 == 1)
        {
            Widgets.DrawLightHighlight(rect);
        }
        var rect2 = new Rect(rect.width - 24f, curY, 24f, 24f);
        if (Widgets.ButtonImage(rect2, DropTex.Texture))
        {
            if (!(from x in Wardrobe.OccupiedRect().AdjacentCells
                    where x.Walkable(Wardrobe.Map)
                    select x).TryRandomElement(out var position))
            {
                position = Wardrobe.Position;
            }
            Wardrobe.GetDirectlyHeldThings().TryDrop(apparel, position, Wardrobe.Map, ThingPlaceMode.Near, 1,
                out var dropped);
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
        TooltipHandler.TipRegionByKey(rect2, "EjectApparelTooltip");
        Widgets.ThingIcon(new Rect(24f, curY, 28f, 28f), apparel);
        var rect3 = new Rect(60f, curY, rect.width - 36f, rect.height);
        rect3.xMax = rect2.xMin;
        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(rect3, apparel.LabelCap.Truncate(rect3.width));
        Text.Anchor = TextAnchor.UpperLeft;
        if (Mouse.IsOver(rect))
        {
            TargetHighlighter.Highlight(apparel, true, false);
            TooltipHandler.TipRegion(rect, apparel.DescriptionDetailed);
        }
        curY += 28f;
    }
}