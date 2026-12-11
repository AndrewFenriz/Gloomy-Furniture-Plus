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
        yield return MakeCommand("GD_AllLabel", "GD_AllDesc",
            "GloomyDeco/MailBoxIcon/All", null);
        yield return MakeCommand("GD_RedLabel", "GD_RedDesc",
            "GloomyDeco/MailBoxIcon/Red", LetterDefOf.ThreatBig);
        yield return MakeCommand("GD_PinkLabel", "GD_PinkDesc",
            "GloomyDeco/MailBoxIcon/Pink", LetterDefOf.ThreatSmall);
        yield return MakeCommand("GD_YellowLabel", "GD_YellowDesc",
            "GloomyDeco/MailBoxIcon/Yellow", LetterDefOf.NegativeEvent);
        yield return MakeCommand("GD_GrayLabel", "GD_GrayDesc",
            "GloomyDeco/MailBoxIcon/Gray", LetterDefOf.NeutralEvent);
        yield return MakeCommand("GD_BlueLabel", "GD_BlueDesc",
            "GloomyDeco/MailBoxIcon/Blue", LetterDefOf.PositiveEvent);
    }

    private static Command_Action MakeCommand(string labelKey, string descriptionKey, string iconPath, LetterDef letterDef)
    {
        return new Command_Action
        {
            defaultLabel = Translator.Translate(labelKey),
            defaultDesc = Translator.Translate(descriptionKey),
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