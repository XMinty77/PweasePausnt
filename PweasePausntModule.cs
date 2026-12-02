using Monocle;

namespace Celeste.Mod.PauseCassette;

public sealed class PweasePausntModule : EverestModule
{
    public override void Load() => On.Celeste.Level.Update += UpdateLevel;

    public override void Unload() => On.Celeste.Level.Update -= UpdateLevel;

    private static void UpdateLevel(On.Celeste.Level.orig_Update orig, Level level)
    {
        if (level.Paused && !level.Transitioning && !level.SkippingCutscene)
        {
            UpdateCassetteBlocks(level);
        }

        orig(level);
    }

    private static void UpdateCassetteBlocks(Level level)
    {
        // No manager? 👉👈🥺
        CassetteBlockManager? manager = level.Tracker.GetEntity<CassetteBlockManager>();
        if (manager is not { Active: true })
        {
            return;
        }

        // Need to update the manager, and have each block update its own stuff
        manager.Update();
        foreach (Entity entity in level.Tracker.GetEntities<CassetteBlock>())
        {
            if (entity.Active)
            {
                entity.Update();
            }
        }
    }
}
