using System;
using System.Collections.Generic;
using RimWorld;
using System.IO;
using Verse;
using UnityEngine;

namespace Gloomylynx;

public class CompJukeBox : ThingComp
{
    public static bool currentState;
    public CompPowerTrader compPowerTrader;

    public override void PostSpawnSetup(bool respawningAfterLoad)
    {
        base.PostSpawnSetup(respawningAfterLoad);
        JukeBoxCore.AddJukeBox(this);
        compPowerTrader = parent.GetComp<CompPowerTrader>();
    }
    public override void PostDeSpawn(Map map, DestroyMode destroying)
    {
        base.PostDeSpawn(map, destroying);
        JukeBoxCore.RemoveJukeBox(this);
        //마지막 한대면 복구
    }
    public override void PostExposeData()
    {
        //이미 존재하는 개체
        base.PostExposeData();
        if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
        {
            if(JukeBoxCore.orignalSongList.Count>0)
            {
                DefDatabase<SongDef>.Clear();
                DefDatabase<SongDef>.Add(JukeBoxCore.orignalSongList);
            }
            JukeBoxCore.jukeBoxList.Clear();
        }

        if (Scribe.mode != LoadSaveMode.PostLoadInit)
            return;

        compPowerTrader = parent.GetComp<CompPowerTrader>();
        if (compPowerTrader.PowerOn)
        {
            JukeBoxCore.AddJukeBox(this);
        }

        currentState = false;
    }
    public override void ReceiveCompSignal(string signal)
    {
        base.ReceiveCompSignal(signal);
        if (signal == "PowerTurnedOff")
        {
            if(JukeBoxCore.orignalSongList.Count<=0)
            {
                JukeBoxCore.orignalSongList.AddRange(DefDatabase<SongDef>.AllDefs);
            }
            JukeBoxCore.RemoveJukeBox(this);
        }
        if (signal == "PowerTurnedOn")
        {
            JukeBoxCore.AddJukeBox(this);
        }
    }
    public void PlaySong()
    {
        currentState = true;
        if(JukeBoxCore.orignalSongList.Count<=0)
        {
            JukeBoxCore.orignalSongList.AddRange(DefDatabase<SongDef>.AllDefs);
        }
        if(JukeBoxCore.customSongList.Count<=0)
        {
            JukeBoxCore.Scanning();
            if (JukeBoxCore.customSongList.Count <= 0)
            {
                Log.Error("Songs Folder is Empty");
                return;
            }
        }
        DefDatabase<SongDef>.Clear();
        DefDatabase<SongDef>.Add(JukeBoxCore.customSongList);
        Find.MusicManagerPlay.ForcePlaySong(DefDatabase<SongDef>.GetRandom(),false);
    }
    public void NextSong()
    {
        if(currentState)
        {
            Find.MusicManagerPlay.ForcePlaySong(DefDatabase<SongDef>.GetRandom(), false);
        }
    }
    public void StopSong()
    {
        try
        {
            currentState = false;
            if (JukeBoxCore.orignalSongList.Count <= 0)
            {
                JukeBoxCore.orignalSongList.AddRange(DefDatabase<SongDef>.AllDefs);                    
                //Log.Message("OriginalSongList is Empty");
            }
            DefDatabase<SongDef>.Clear();
            DefDatabase<SongDef>.Add(JukeBoxCore.orignalSongList);
            Find.MusicManagerPlay.ForcePlaySong(((CompProperties_JukeBox)props).stopSong, false);
        }
        catch(Exception ee)
        {
            Log.Error(ee.ToString());
        }
    }
    public void Synchronize()
    {
        JukeBoxCore.Scanning();
    }
    public override string CompInspectStringExtra()
    {
        if (compPowerTrader is not { PowerOn: true }) return string.Empty;
        string str = "State".Translate() + ": ";
        if (currentState)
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

        if (!compPowerTrader.PowerOn) yield break;
        yield return new Command_Action
        {
            defaultLabel = "nextSong".Translate(),
            defaultDesc = "nextSongDesc".Translate(),
            icon = ContentFinder<Texture2D>.Get("UI/Commands/Next"),
            action = delegate
            {
                try
                {
                    NextSong();
                }
                catch (Exception ee)
                {
                    Log.Error("NextSong " + ee);
                }
            }
        };
        if(!currentState)
        {
            yield return new Command_Action
            {
                defaultLabel = "playSong".Translate(),
                defaultDesc = "playSongDesc".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Commands/Play"),
                action = delegate
                {
                    try
                    {
                        PlaySong();
                    }
                    catch (Exception ee)
                    {
                        Log.Error("PlaySong " + ee);
                    }
                }
            };
        }
        else
        {
            yield return new Command_Action
            {
                defaultLabel = "stopSong".Translate(),
                defaultDesc = "stopSongDesc".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Commands/Stop"),
                action = delegate
                {
                    try
                    {
                        StopSong();
                    }
                    catch(Exception ee)
                    {
                        Log.Error("StopSong " + ee);
                    }                            
                }
            };
        }
        /*yield return new Command_Action
            {
                defaultLabel = "synchronize".Translate(),
                defaultDesc = "synchronizeDesc".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Commands/Sync", true),
                action = delegate ()
                {
                    Synchronize();
                }
            };*/
    }
}

[StaticConstructorOnStartup]
public class JukeBoxMod : Mod
{
    public string RootDirectory => Content.RootDir;

    public JukeBoxMod(ModContentPack content) : base(content)
    {
        JukeBoxCore.jukeBoxMod = this;
    }
}
public class JukeBoxCore
{
    public static bool isInitialized;
    public static JukeBoxMod jukeBoxMod;
    public static List<SongDef> customSongList = new();
    public static List<SongDef> orignalSongList=new();
    public static HashSet<CompJukeBox> jukeBoxList = new();

    public JukeBoxCore()
    {
        Current.Root_Play.musicManagerPlay = new MusicManagerPlay();
    }
    public static void Scanning()
    {
        isInitialized = true;
        customSongList ??= new List<SongDef>();
        try
        {
            var files = Directory.GetFiles(jukeBoxMod.RootDirectory + @"\Sounds\Songs", "*.*", SearchOption.AllDirectories);
            for (var index = 0; index < files.Length; index++)
            {
                files[index] = Path.GetFileName(files[index]).Split('.')[0];
            }
            customSongList.Clear();
            foreach (var s in files)
            {
                var songDef = new SongEntry(@"Songs/" + s)
                {
                    tense = false,
                    playOnMap = true
                };
                customSongList.Add(songDef);
            }
            foreach (var s in files)
            {
                var songDef = new SongEntry(@"Songs/" + s);
                songDef.defName = songDef.defName + "_tense";
                songDef.playOnMap = true;
                songDef.tense = true;
                customSongList.Add(songDef);
            }
            if (customSongList.Count<=0)
            {
                customSongList.AddRange(DefDatabase<SongDef>.AllDefs);
            }
        }
        catch (Exception ee)
        {
            Log.Error("Scanning Error - " + ee);
        }
    }
    public static void AddJukeBox(CompJukeBox comp)
    {
        jukeBoxList.Add(comp);
    }
    public static void RemoveJukeBox(CompJukeBox comp)
    {
        if (jukeBoxList.Count ==1)
        {
            comp.StopSong();
        }
        jukeBoxList.Remove(comp);
    }
}
public class SongEntry : SongDef, IExposable
{
    public SongEntry(string path)
    {
        clipPath = path;
        if (defName == "UnnamedDef")
        {
            var array = clipPath.Split(new char[]
            {
                '/',
                '\\'
            });
            defName = array[array.Length - 1];
        }
        clip = clip = ContentFinder<AudioClip>.Get(clipPath);
    }
    public override void PostLoad()
    {
        base.PostLoad();
        if (defName != "UnnamedDef")
            return;

        var array = clipPath.Split(new char[]
        {
            '/',
            '\\'
        });
        defName = array[array.Length - 1];
    }

    public void ExposeData()
    {
        Scribe_Values.Look(ref clipPath, "clipPath");
        Scribe_Values.Look(ref defName, "defName");
        Scribe_Collections.Look(ref allowedSeasons, "allowedSeasons", LookMode.Undefined, new object[0]);
        Scribe_Values.Look(ref allowedTimeOfDay, "allowedTimeOfDay", TimeOfDay.Any);
        Scribe_Values.Look(ref tense, "tense");
        Scribe_Values.Look(ref commonality, "commonality", 1f);
        Scribe_Values.Look(ref playOnMap, "playOnMap", true);
        Scribe_Values.Look(ref volume, "volume", 1f);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            PostLoad();
        }
        if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
        {
            ResolveReferences();
        }
    }
    public override void ResolveReferences()
    {
        base.ResolveReferences();
        LongEventHandler.ExecuteWhenFinished(delegate
        {
            clip = ContentFinder<AudioClip>.Get(clipPath);
        });
    }
}
