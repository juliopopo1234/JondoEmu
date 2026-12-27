#if JONDO_PROTOCOL_DECEMBER
using System.Reflection;
using Jondo.Unity.Protocol.Game;
using Jondo.Unity.Server;
using Jondo.Unity.Server.Handlers;
using Jondo.Unity.Server.Managers;
using Jondo.Unity.Server.Network;
using Jondo.Unity.World.Fights;
using Microsoft.Data.Sqlite;
using Xunit;

namespace Jondo.Unity.Tests.Combat;

[Collection("MapManager")]
public sealed class SourceJorisReturnFlowTests
{
    private const long Arena = 243013122, Statues = 243139843;
    private const int Arrival = 262;
    private static readonly MethodInfo Settle = typeof(FightHandler).GetMethod(
        "TerminarParaUnoAsync", BindingFlags.Static | BindingFlags.NonPublic)!;

    public static IEnumerable<object[]> Cases()
    {
        foreach (var (quest, step, terrace, reply, objective, tiamaReply) in new[]
        {
            (2568, 3253, 243013126L, 94414, 19697, 94468L),
            (2569, 3254, 243014150L, 83637, 19705, 94487L),
        })
        foreach (bool won in new[] { true, false })
        foreach (bool jorisAlive in new[] { true, false })
            yield return [quest, step, terrace, reply, objective, tiamaReply, won, jorisAlive];
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public Task Settlement_returns_winners_beside_Tiama_after_crediting_Zuhul_only(
        int quest, int step, long terrace, int reply, int objective, long tiamaReply, bool won, bool jorisAlive)
        => Jondo.Unity.Tests.World.SourceFrescoTests.WithCharacter(terrace, async (s, frames) =>
        {
            Npcs.Initialize();
            NpcFights.Forget();
            s.State.CharacterLevel = 200;
            s.State.Experience = ExperienceTable.LevelFloor(200);
            s.State.Quests!.Restore(2552, 0, "", true);
            var prior = Jondo.Unity.Server.Managers.Quests.Book!.Step(step)!.Objectives
                .TakeWhile(o => o.Id != objective).Select(o => o.Id);
            s.State.Quests.Restore(quest, step, string.Join(",", prior), false);
            var authored = Assert.IsType<NpcFights.Fight>(NpcFights.For(8035, terrace, reply));
            Assert.Equal(Statues, authored.WinMapId);
            Assert.Equal(Arrival, authored.WinCellId);
            Assert.Contains(Arrival, MapManager.WalkableCells[Statues]);
            Assert.DoesNotContain(Npcs.Of(Statues), n => n.Cell == Arrival);

            var fight = new FightInstance(s.CharacterId, terrace, Arena)
            {
                // Exercise settlement without random loot or defeat costs on the isolated test character.
                Reglas = FightRules.Entrenamiento,
                WinMapId = authored.WinMapId,
                WinCellId = authored.WinCellId,
            };
            fight.AddPlayer(new Fighter { Id = s.CharacterId, TeamId = 0, Level = 200,
                MaxHP = 1000, CurrentHP = won ? 1000 : 0, CellId = 300 });
            fight.AddPlayer(new Fighter { Id = -1, TeamId = 0, IsMonster = true, MonsterId = 8435,
                Level = 20, MaxHP = 130, CurrentHP = jorisAlive ? 130 : 0, CellId = 301 });
            fight.AddMonster(new Fighter { Id = -2, TeamId = 1, IsMonster = true, MonsterId = 8427,
                Level = 20, MaxHP = 720, CurrentHP = won ? 0 : 720, CellId = 166 });
            s.State.MapId = Arena;
            s.State.CellId = 300;
            s.State.RoleplayMapId = terrace;
            int beforeCell = MapManager.GetNearestWalkableCell(terrace, 242);
            s.State.RoleplayCellId = beforeCell;
            s.State.IsInFight = true;
            s.State.FightId = fight.FightId;
            frames.Clear();
            try
            {
                using var turn = await s.EnterTurnAsync();
                await ((Task)Settle.Invoke(null, [s, fight, won, won])!).WaitAsync(TimeSpan.FromSeconds(15));
                Assert.False(s.State.IsInFight);
                Assert.Equal(0, s.State.FightId);
                Assert.Equal(won ? Statues : terrace, s.MapId);
                Assert.Equal(won ? Arrival : beforeCell, s.State.CellId);
                Assert.Equal(won, s.State.Quests.ObjectiveDone(objective));
                Assert.False(s.State.Quests.Run(quest)!.Finished); // Tiama's final conversation still belongs to the player.
                var announced = Assert.Single(frames.OfType<MapCurrentEvent>());
                Assert.Equal(s.MapId, announced.MapId);
                // In this isolated settlement the fight is not in the live registry: quest UI
                // progress is queued while in the arena, then flushed by map-information delivery.
                await QuestStateService.FlushProgressAsync(s);
                var events = frames.ToArray();
                if (won)
                {
                    var credit = Assert.Single(frames.OfType<QuestObjectiveValidatedEvent>(), e => e.ObjectiveId == objective);
                    Assert.True(Array.IndexOf(events, announced) < Array.IndexOf(events, credit));
                    await QuestStateService.FlushProgressAsync(s);
                    Assert.Single(frames.OfType<QuestObjectiveValidatedEvent>(), e => e.ObjectiveId == objective);
                    using var db = new SqliteConnection(DatabaseManager.WorldConnectionString);
                    db.Open();
                    using var query = db.CreateCommand();
                    query.CommandText = "SELECT MapId, CellId FROM Characters WHERE Id=$id";
                    query.Parameters.AddWithValue("$id", s.CharacterId);
                    using (var reader = query.ExecuteReader())
                    {
                        Assert.True(reader.Read());
                        Assert.Equal(Statues, reader.GetInt64(0));
                        Assert.Equal(Arrival, reader.GetInt32(1));
                    }
                    query.CommandText = "SELECT Objectives FROM CharacterQuests WHERE CharacterId=$id AND QuestId=$quest";
                    query.Parameters.AddWithValue("$quest", quest);
                    Assert.Contains(objective.ToString(), Assert.IsType<string>(query.ExecuteScalar()).Split('|')[0].Split(','));
                    var tiama = Assert.Single(Npcs.OnMap(Statues), n => n.NpcId == 8079);
                    await NpcHandler.InteractAsync(s, new(Npcs.Talk, Statues, checked((int)tiama.ContextualId)));
                    Assert.Contains(tiamaReply, s.State.LastNpcReplies);
                    Assert.Null(NpcFights.For(8035, terrace, reply));
                }
                else
                {
                    Assert.DoesNotContain(frames.OfType<QuestObjectiveValidatedEvent>(), e => e.ObjectiveId == objective);
                    Assert.NotNull(NpcFights.For(8035, terrace, reply));
                }
            }
            finally
            {
                fight.CancelTurnTimer();
                fight.CancelPlacementTimer();
            }
        });
}
#endif
