using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Gloomylynx.Components;

public class CompJukeBox : ThingComp
{
    private CompPowerTrader compPowerTrader;
    private CompFlickable compFlickable;
    private Sustainer playingSustainer;
    private JukeBoxTrack currentTrack;
    private string currentTrackPath;
    private bool isPlaying;

    private bool IsOperational => compPowerTrader is { PowerOn: true } && (compFlickable == null || compFlickable.SwitchIsOn);

    public bool IsPlaying => isPlaying && IsOperational;

    public override void PostSpawnSetup(bool respawningAfterLoad)
    {
        base.PostSpawnSetup(respawningAfterLoad);
        compPowerTrader = parent.GetComp<CompPowerTrader>();
        compFlickable = parent.GetComp<CompFlickable>();
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref isPlaying, "isPlaying");
        Scribe_Values.Look(ref currentTrackPath, "currentTrackPath");
    }

    public override void PostDeSpawn(Map map, DestroyMode destroying)
    {
        StopSong();
        base.PostDeSpawn(map, destroying);
    }

    public override void ReceiveCompSignal(string signal)
    {
        base.ReceiveCompSignal(signal);
        if (signal is "PowerTurnedOff" or "FlickedOff")
        {
            StopSong();
        }
    }

    public override void CompTick()
    {
        base.CompTick();
        if (!isPlaying)
            return;

        if (!IsOperational)
        {
            StopSong();
            return;
        }

        if (playingSustainer is null || playingSustainer.Ended)
        {
            var track = currentTrack ?? JukeBoxSongCatalog.FindByPath(currentTrackPath) ?? JukeBoxSongCatalog.GetRandomTrack(null);
            if (track == null)
            {
                StopSong();
                return;
            }

            StartSong(track);
            return;
        }

        playingSustainer?.Maintain();
    }

    public void PlaySong()
    {
        if (!IsOperational)
            return;

        var track = JukeBoxSongCatalog.GetRandomTrack(currentTrack);
        if (track == null)
        {
            Log.ErrorOnce("[GloomyFurniture] No playable songs found in Sounds/Songs.", 41071531);
            StopSong();
            return;
        }

        StartSong(track);
    }

    public void NextSong()
    {
        if (!IsPlaying)
            return;

        var track = JukeBoxSongCatalog.GetRandomTrack(currentTrack);
        if (track != null)
        {
            StartSong(track);
        }
    }

    public void StopSong()
    {
        isPlaying = false;
        currentTrack = null;
        currentTrackPath = null;
        playingSustainer?.End();
        playingSustainer = null;
    }

    private void StartSong(JukeBoxTrack track)
    {
        playingSustainer?.End();
        playingSustainer = null;

        var subSound = new SubSoundDef
        {
            name = track.Name,
            grains = new List<AudioGrain>
            {
                new AudioGrain_Clip { clipPath = track.ClipPath }
            },
            volumeRange = new FloatRange(12f, 12f),
            distRange = new FloatRange(0f, 12f),
            sustainLoop = true,
            sustainLoopDurationRange = new FloatRange(track.Clip.length, track.Clip.length),
            muteWhenPaused = true
        };
        var soundDef = new SoundDef
        {
            defName = $"GloomyFurniture_JukeBox_{parent.thingIDNumber}_{track.Name}",
            sustain = true,
            context = SoundContext.MapOnly,
            maxVoices = 1,
            maxSimultaneous = 1,
            subSounds = new List<SubSoundDef> { subSound }
        };

        try
        {
            soundDef.ResolveReferences();
            var soundInfo = SoundInfo.InMap(parent, MaintenanceType.PerTick);
            soundInfo.volumeFactor = 0.5f;
            playingSustainer = SoundStarter.TrySpawnSustainer(soundDef, soundInfo);
            if (playingSustainer == null)
            {
                Log.Error($"[GloomyFurniture] Failed to start jukebox track '{track.ClipPath}'.");
                StopSong();
                return;
            }

            currentTrack = track;
            currentTrackPath = track.ClipPath;
            isPlaying = true;
        }
        catch (Exception exception)
        {
            StopSong();
            Log.Error($"[GloomyFurniture] Failed to play jukebox track '{track.ClipPath}': {exception}");
        }
    }

    public override string CompInspectStringExtra()
    {
        if (!IsOperational) return string.Empty;
        string str = "State".Translate() + ": ";
        if (IsPlaying)
        {
            str += "Play".Translate();
        }
        else
        {
            str += "Pause".Translate();
        }
        return str;
    }

    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        foreach (var c in base.CompGetGizmosExtra())
        {
            yield return c;
        }

        if (!IsOperational) yield break;
        if (IsPlaying)
        {
            yield return new Command_Action
            {
                defaultLabel = "nextSong".Translate(),
                defaultDesc = "nextSongDesc".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Commands/Next"),
                action = NextSong
            };
        }
        if (!IsPlaying)
        {
            yield return new Command_Action
            {
                defaultLabel = "playSong".Translate(),
                defaultDesc = "playSongDesc".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Commands/Play"),
                action = PlaySong
            };
        }
        else
        {
            yield return new Command_Action
            {
                defaultLabel = "stopSong".Translate(),
                defaultDesc = "stopSongDesc".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Commands/Stop"),
                action = StopSong
            };
        }
    }
}
