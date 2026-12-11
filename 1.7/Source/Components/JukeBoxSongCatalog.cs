using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Verse;

namespace Gloomylynx.Components;

internal sealed class JukeBoxTrack
{
    public string Name { get; }
    public string ClipPath { get; }
    public AudioClip Clip { get; }

    public JukeBoxTrack(string name, string clipPath, AudioClip clip)
    {
        Name = name;
        ClipPath = clipPath;
        Clip = clip;
    }
}

internal static class JukeBoxSongCatalog
{
    private static readonly List<JukeBoxTrack> tracks = new();
    private static string modRootDirectory;
    private static bool initialized;

    public static void SetModRootDirectory(string rootDirectory)
    {
        modRootDirectory = rootDirectory;
    }

    private static void EnsureInitialized()
    {
        if (initialized)
            return;

        initialized = true;
        if (string.IsNullOrEmpty(modRootDirectory))
        {
            Log.Error("[GloomyFurniture] Cannot scan songs before the mod content is initialized.");
            return;
        }

        var songsDirectory = Path.Combine(modRootDirectory, "Sounds", "Songs");
        if (!Directory.Exists(songsDirectory))
        {
            Log.ErrorOnce($"[GloomyFurniture] Song directory not found: {songsDirectory}", 41071532);
            return;
        }

        try
        {
            foreach (var file in Directory.GetFiles(songsDirectory, "*.*", SearchOption.AllDirectories))
            {
                var extension = Path.GetExtension(file).ToLowerInvariant();
                if (extension != ".ogg" && extension != ".wav" && extension != ".mp3")
                    continue;

                var relativePath = Path.ChangeExtension(Path.GetRelativePath(songsDirectory, file), null)
                    .Replace('\\', '/');
                var clipPath = "Songs/" + relativePath;
                var clip = ContentFinder<AudioClip>.Get(clipPath);
                if (clip != null && clip.length > 0f)
                    tracks.Add(new JukeBoxTrack(Path.GetFileNameWithoutExtension(relativePath), clipPath, clip));
            }
        }
        catch (Exception exception)
        {
            Log.Error("[GloomyFurniture] Failed to scan jukebox songs: " + exception);
        }
    }

    public static JukeBoxTrack GetRandomTrack(JukeBoxTrack currentTrack)
    {
        EnsureInitialized();
        var availableTrackCount = 0;
        foreach (var track in tracks)
        {
            if (track != currentTrack)
                availableTrackCount++;
        }

        if (availableTrackCount == 0)
            return currentTrack?.Clip != null ? currentTrack : null;

        var selectedIndex = Rand.Range(0, availableTrackCount);
        foreach (var track in tracks)
        {
            if (track == currentTrack)
                continue;

            if (selectedIndex-- == 0)
                return track;
        }

        return null;
    }

    public static JukeBoxTrack FindByPath(string clipPath)
    {
        EnsureInitialized();
        foreach (var track in tracks)
        {
            if (string.Equals(track.ClipPath, clipPath, StringComparison.OrdinalIgnoreCase))
                return track;
        }

        return null;
    }
}
