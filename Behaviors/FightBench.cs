using System;
using System.Collections.Generic;
using LessMenusMoreImmersion.Logging;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace LessMenusMoreImmersion.Behaviors
{
    /// <summary>
    /// Takes an agent off the player's team for a fight and puts him back after. A follower fights any enemy of his team
    /// within a few paces, and the fight handler makes your opponent your team's enemy, so a companion left on your team
    /// joins in. Off the team, he is neither a fighter nor fair game. Call <see cref="StandAside"/> from a mission tick,
    /// never from a conversation callback.
    /// </summary>
    internal static class FightBench
    {
        internal static void StandAside(Mission mission, Agent agent, Dictionary<Agent, Team> saved)
        {
            try
            {
                if (!saved.ContainsKey(agent))
                {
                    saved[agent] = agent.Team;
                    LmmiLog.Info($"Fight: {agent.Name} stands aside.");
                }
                // A team of no side, built the way the fight handler itself rebuilds teams after a fight.
                agent.SetTeam(new Team(MBTeam.InvalidTeam, BattleSideEnum.None, mission), true);
                agent.SetWatchState(Agent.WatchState.Patrolling);
                agent.InvalidateTargetAgent();
            }
            catch (Exception ex) { LmmiLog.Error("Fight: standing a companion aside threw", ex); }
        }

        internal static void ComeBack(Dictionary<Agent, Team> saved)
        {
            foreach (var kv in saved)
            {
                try { if (kv.Key.IsActive()) kv.Key.SetTeam(kv.Value, true); }
                catch (Exception ex) { LmmiLog.Error("Fight: bringing a companion back threw", ex); }
            }
            saved.Clear();
        }
    }
}
