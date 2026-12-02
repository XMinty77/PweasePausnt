using FMOD;
using FMOD.Studio;
using Monocle;

namespace Celeste.Mod.PauseCassette;

public sealed class PweasePausntModule : EverestModule
{
    public override void Load()
    {
        On.Celeste.Level.Update += UpdateLevel;
        On.Celeste.Audio.Play_string += PlaySound;
    }

    public override void Unload()
    {
        On.Celeste.Audio.Play_string -= PlaySound;
        On.Celeste.Level.Update -= UpdateLevel;
    }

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

    private static EventInstance? PlaySound(On.Celeste.Audio.orig_Play_string orig, string path)
    {
        // yo RoundWindow|.....||||... wazzup

        if (path is not ("event:/game/general/cassette_block_switch_1" or "event:/game/general/cassette_block_switch_2")
            || Engine.Scene is not Level { Paused: true } || !Audio.PauseGameplaySfx) return orig(path);

        // how u doin

        EventDescription? sound = Audio.GetEventDescription(path);
        if (sound == null || sound.createInstance(out EventInstance click) != RESULT.OK) return null;

        // hope ur having a lovely day ^-^

        click.setVolume(Audio.SfxVolume);
        // the gameplay bus holds the click until its group can go to output
        if (click.start() != RESULT.OK || Audio.System.flushCommands() != RESULT.OK
            || click.getChannelGroup(out ChannelGroup source) != RESULT.OK
            || Audio.System.getLowLevelSystem(out FMOD.System mixer) != RESULT.OK
            || mixer.getMasterChannelGroup(out ChannelGroup output) != RESULT.OK
            || output.addGroup(source, propagatedspclock: true, out _) != RESULT.OK)
            // Stops a late click
            click.stop(STOP_MODE.IMMEDIATE);

        click.release();

        // idk I have nothing to end off with
        // 6 7 or sth

        return click;
    }
}
