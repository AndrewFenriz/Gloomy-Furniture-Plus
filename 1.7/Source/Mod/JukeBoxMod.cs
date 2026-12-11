using Gloomylynx.Components;
using Verse;

namespace Gloomylynx.Mod;

[StaticConstructorOnStartup]
public class JukeBoxMod : Verse.Mod
{
    public JukeBoxMod(ModContentPack content) : base(content)
    {
        JukeBoxSongCatalog.SetModRootDirectory(Content.RootDir);
    }
}
