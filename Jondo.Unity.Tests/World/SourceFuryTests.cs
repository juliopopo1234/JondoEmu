#if JONDO_PROTOCOL_DECEMBER
using System.Collections.Concurrent;
using Jondo.Unity.Protocol.Game;
using Jondo.Unity.Server;
using Jondo.Unity.Server.Handlers;
using Jondo.Unity.Server.Managers;
using Jondo.Unity.Server.Network;
using Xunit;

namespace Jondo.Unity.Tests.World;

[Collection("MapManager")]
public sealed class SourceFuryTests
{
    private const string BeforeBoss = "19689,19690,19691";
    private const string AfterBoss = BeforeBoss + ",19692";
    private const string AfterHeart = AfterBoss + ",19693";
    private const string AfterDam = AfterHeart + ",19694";
    private const string AfterFight = AfterDam + ",19695,19696,19697";

    private static void Load()
    {
        Npcs.Initialize();
        TeleportManager.Initialize();
        MapStagings.Forget();
    }

    private static Task Click(GameSession s, int e)
        => InteractiveActionHandler.UseAsync(s, new(Interactives.SkillInstanceOf(e), e, null));
    private static int[] Stages(ConcurrentQueue<GameEvent> frames)
        => frames.OfType<StagingEvent>().Select(e => e.StagingId).ToArray();
    private static async Task Talk(GameSession s, int id)
    {
        var npc = Assert.Single(Npcs.OnMap(s.MapId), n => n.NpcId == id);
        await NpcHandler.InteractAsync(s, new(Npcs.Talk, s.MapId, checked((int)npc.ContextualId)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task Arena_admission_waits_for_the_cauldron_even_if_the_marker_is_already_owned(bool cauldronDone)
        => SourceFrescoTests.WithCharacter(244974849, async (s, frames) =>
        {
            Load();
            DungeonManager.Initialize();
            DungeonDoor.Initialize();
            s.State.CharacterLevel = 200;
            s.State.Quests!.Restore(2568, 3253, cauldronDone ? BeforeBoss : "19689,19690", false);
            Assert.True(await Equipment.GiveAsync(s, 35016, 1));
            await Talk(s, 8087);
            Assert.Equal(cauldronDone, s.State.LastNpcReplies.Contains(94297));
            await NpcHandler.ReplyAsync(s, new(94297));
            if (cauldronDone) Assert.Contains(94311L, s.State.LastNpcReplies);
            await NpcHandler.ReplyAsync(s, new(94311));
            Assert.Equal(cauldronDone ? DungeonManager.Get(211)!.FirstRoom : 244974849, s.MapId);
        });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task Heart_is_hidden_only_after_an_accepted_pickup_and_cannot_be_duplicated(bool bossBeaten)
        => SourceFrescoTests.WithCharacter(245631236, async (s, frames) =>
        {
            Load();
            s.State.Quests!.Restore(2568, 3253, bossBeaten ? AfterBoss : BeforeBoss, false);
            Assert.DoesNotContain(1, MapStagings.OnArrival(s.MapId));
            await Click(s, 542980);
            Assert.Equal(bossBeaten ? new[] { 1 } : [], Stages(frames));
            Assert.Equal(bossBeaten ? 1 : 0, Equipment.HowMany(s, 34975));
            Assert.Equal(bossBeaten, s.State.Quests.ObjectiveDone(19693));
            Assert.Equal(bossBeaten, MapStagings.OnArrival(s.MapId).Contains(1));
            frames.Clear();
            await Click(s, 542980);
            Assert.Empty(Stages(frames));
            Assert.Equal(bossBeaten ? 1 : 0, Equipment.HowMany(s, 34975));
        });

    [Fact]
    public Task Dam_requires_the_heart_consumes_it_once_and_reveals_Guira()
        => SourceFrescoTests.WithCharacter(243140865, async (s, frames) =>
        {
            Load();
            s.State.Quests!.Restore(2568, 3253, AfterHeart, false);
            Assert.DoesNotContain(Npcs.OnMap(s.MapId), n => n.NpcId == 8094);
            await Click(s, 542981);
            Assert.Empty(Stages(frames));
            Assert.False(s.State.Quests.ObjectiveDone(19694));
            Assert.DoesNotContain(201, MapStagings.OnArrival(s.MapId));
            Assert.True(await Equipment.GiveAsync(s, 34975, 1));
            frames.Clear();
            await Click(s, 542981);
            Assert.Equal(new[] { 201 }, Stages(frames));
            Assert.True(s.State.Quests.ObjectiveDone(19694));
            Assert.Equal(0, Equipment.HowMany(s, 34975));
            Assert.Contains(201, MapStagings.OnArrival(s.MapId));
            Assert.Contains(Npcs.OnMap(s.MapId), n => n.NpcId == 8094);
            frames.Clear();
            await Click(s, 542981);
            Assert.Empty(Stages(frames));
            Assert.Empty(frames.OfType<QuestObjectiveValidatedEvent>());
        });

    [Fact]
    public Task Spirit_leaves_after_her_last_reply_and_stays_gone_on_return()
        => SourceFrescoTests.WithCharacter(243140865, async (s, frames) =>
        {
            Load();
            s.State.Quests!.Restore(2568, 3253, AfterDam, false);
            await Talk(s, 8094);
            await NpcHandler.ReplyAsync(s, new(94451));
            await NpcHandler.ReplyAsync(s, new(94450));
            Assert.Contains(Npcs.OnMap(s.MapId), n => n.NpcId == 8094);
            frames.Clear();
            await NpcHandler.ReplyAsync(s, new(94452));
            Assert.True(s.State.Quests.ObjectiveDone(19695));
            Assert.Single(frames.OfType<ContextRemoveElementEvent>());
            Assert.DoesNotContain(Npcs.OnMap(s.MapId), n => n.NpcId == 8094);
            Assert.Contains(201, MapStagings.OnArrival(s.MapId));
            s.State.MapId = 243139843;
            s.State.MapId = 243140865;
            Assert.DoesNotContain(Npcs.OnMap(s.MapId), n => n.NpcId == 8094);
        });

    [Fact]
    public Task Tiama_finishes_on_the_reply_that_lights_the_statue_and_unlocks_its_teleport()
        => SourceFrescoTests.WithCharacter(243139843, async (s, frames) =>
        {
            Load();
            s.State.Quests!.Restore(2552, 0, "", true);
            s.State.Quests.Restore(2568, 3253, AfterFight, false);
            Assert.DoesNotContain(40, MapStagings.OnArrival(s.MapId));
            await TeleportHandler.UseAsync(s, 542982, 300);
            Assert.Equal(243139843, s.MapId);
            await Talk(s, 8079);
            await NpcHandler.ReplyAsync(s, new(94468));
            Assert.False(s.State.Quests.Run(2568)!.Finished);
            Assert.Contains(frames.OfType<NpcDialogQuestionEvent>(), e => e.MessageId == 71500);
            frames.Clear();
            await NpcHandler.ReplyAsync(s, new(94486));
            Assert.True(s.State.Quests.Run(2568)!.Finished);
            Assert.Equal(new[] { 40 }, Stages(frames));
            Assert.Contains(40, MapStagings.OnArrival(s.MapId));
            frames.Clear();
            await NpcHandler.ReplyAsync(s, new(94486));
            Assert.Empty(Stages(frames));
            Assert.Empty(frames.OfType<QuestObjectiveValidatedEvent>());
            // Closing the window between the completed quest and its successor must not strand the player.
            await NpcHandler.CloseAsync(s);
            await Talk(s, 8079);
            Assert.Contains(94475L, s.State.LastNpcReplies);
            await NpcHandler.ReplyAsync(s, new(94475));
            await NpcHandler.ReplyAsync(s, new(94479));
            await NpcHandler.ReplyAsync(s, new(94478));
            Assert.True(s.State.Quests.Active(2569));
            await TeleportHandler.UseAsync(s, 542982, 300);
            Assert.Equal(244974849, s.MapId);
        });

    [Fact]
    public Task Finished_quest_restores_heart_dam_and_statue_without_giving_items_again()
        => SourceFrescoTests.WithCharacter(243140865, (s, frames) =>
        {
            Load();
            s.State.Quests!.Restore(2568, 0, "", true);
            Assert.Contains(201, MapStagings.OnArrival(s.MapId));
            Assert.DoesNotContain(Npcs.OnMap(s.MapId), n => n.NpcId == 8094);
            s.State.MapId = 245631236;
            Assert.Contains(1, MapStagings.OnArrival(s.MapId));
            s.State.MapId = 243139843;
            Assert.Contains(40, MapStagings.OnArrival(s.MapId));
            Assert.Equal(0, Equipment.HowMany(s, 34975));
            Assert.Empty(frames.OfType<QuestObjectiveValidatedEvent>());
            return Task.CompletedTask;
        });

    [Fact]
    public Task Cauldron_refuses_five_pieces_and_consumes_six_only_once()
        => SourceFrescoTests.WithCharacter(244976128, async (s, frames) =>
        {
            Load();
            s.State.Quests!.Restore(2568, 3253, "19689,19690", false);
            Assert.True(await Equipment.GiveAsync(s, 35015, 5));
            await Click(s, 543127);
            Assert.Equal(5, Equipment.HowMany(s, 35015));
            Assert.Equal(0, Equipment.HowMany(s, 35016));
            Assert.False(s.State.Quests.ObjectiveDone(19691));
            Assert.True(await Equipment.GiveAsync(s, 35015, 1));
            await Click(s, 543127);
            Assert.True(s.State.Quests.ObjectiveDone(19691));
            Assert.Equal(0, Equipment.HowMany(s, 35015));
            Assert.Equal(1, Equipment.HowMany(s, 35016));
            await Click(s, 543127);
            Assert.Equal(1, Equipment.HowMany(s, 35016));
        });
}
#endif
