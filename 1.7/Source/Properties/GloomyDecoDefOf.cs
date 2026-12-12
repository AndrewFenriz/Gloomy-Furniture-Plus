using RimWorld;
using Verse;

namespace GloomyFurniturePlus;

[DefOf]
public static class GloomyDecoDefOf
{
    public static ThingDef GloomyDeco_TrashCan;

    public static ThingDef GloomyDeco_Boat;

    public static JobDef GloomyDeco_JobDriver_CleaningTrashCan;

    static GloomyDecoDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(GloomyDecoDefOf));
    }
}
