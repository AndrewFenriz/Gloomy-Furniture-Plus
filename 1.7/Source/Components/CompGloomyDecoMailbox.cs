using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Gloomylynx.Components;

public class CompGloomyDecoMailbox : ThingComp
{
    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        yield return MakeCommand("Clear all letters", "Remove all letters from the letter stack.",
            "GloomyDeco/MailBoxIcon/All", null);
        yield return MakeCommand("Clear threats", "Remove major threat letters.",
            "GloomyDeco/MailBoxIcon/Red", LetterDefOf.ThreatBig);
        yield return MakeCommand("Clear minor threats", "Remove minor threat letters.",
            "GloomyDeco/MailBoxIcon/Pink", LetterDefOf.ThreatSmall);
        yield return MakeCommand("Clear negative events", "Remove negative event letters.",
            "GloomyDeco/MailBoxIcon/Yellow", LetterDefOf.NegativeEvent);
        yield return MakeCommand("Clear neutral events", "Remove neutral event letters.",
            "GloomyDeco/MailBoxIcon/Gray", LetterDefOf.NeutralEvent);
        yield return MakeCommand("Clear positive events", "Remove positive event letters.",
            "GloomyDeco/MailBoxIcon/Blue", LetterDefOf.PositiveEvent);
    }

    private static Command_Action MakeCommand(string label, string description, string iconPath, LetterDef letterDef)
    {
        return new Command_Action
        {
            defaultLabel = label,
            defaultDesc = description,
            icon = ContentFinder<Texture2D>.Get(iconPath),
            action = () => ClearLetters(letterDef)
        };
    }

    private static void ClearLetters(LetterDef letterDef)
    {
        SoundStarter.PlayOneShotOnCamera(SoundDefOf.CommsWindow_Close, null);
        var letters = Find.LetterStack.LettersListForReading
            .Where(letter => letterDef == null || letter.def == letterDef)
            .ToList();

        foreach (var letter in letters)
        {
            Find.LetterStack.RemoveLetter(letter);
        }
    }
}