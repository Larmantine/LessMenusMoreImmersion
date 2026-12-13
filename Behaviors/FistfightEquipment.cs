using System;
using System.Collections.Generic;
using HarmonyLib;
using LessMenusMoreImmersion.Logging;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace LessMenusMoreImmersion.Behaviors
{
    /// <summary>Owns temporary equipment changes for LMMI fistfights, including followers.</summary>
    internal sealed class FistfightEquipment : MissionLogic
    {
        private sealed class SavedEquipment
        {
            internal readonly MissionEquipment Weapons = new MissionEquipment();
            internal readonly bool ItemUseDisabled;

            internal SavedEquipment(Agent agent)
            {
                Weapons.FillFrom(agent.Equipment);
                ItemUseDisabled = agent.IsItemUseDisabled;
            }
        }

        private readonly Dictionary<Agent, SavedEquipment> _saved = new Dictionary<Agent, SavedEquipment>();
        private readonly HashSet<Agent> _treated = new HashSet<Agent>();      // Clubs and Steel: kit decided once per agent
        private readonly HashSet<Agent> _bare = new HashSet<Agent>();         // Clubs: no club could be given, so fists
        private readonly HashSet<Agent> _stoodAside = new HashSet<Agent>();
        private readonly HashSet<Agent> _opponents = new HashSet<Agent>();    // Steel: only an unarmed opponent is handed a weapon
        private MissionFightHandler? _handler;
        private Agent? _player;
        private BrawlRules _rules = BrawlRules.Fists;
        private bool _companionsJoin = true;
        private Func<Agent, bool, bool>? _arm;
        private Action<Agent>? _standAside;
        private Action? _comeBack;

        /// <param name="arm">Hands out a weapon (a club, or a steel one) and returns false if it could not.</param>
        /// <param name="standAside">Takes a follower out of the fight; called from the mission tick only.</param>
        /// <param name="comeBack">Puts everyone who stood aside back, once, after the weapons are restored.</param>
        internal void Begin(MissionFightHandler handler, Agent player, IEnumerable<Agent> opponents,
            BrawlRules rules = BrawlRules.Fists, bool companionsJoin = true, Func<Agent, bool, bool>? arm = null,
            Action<Agent>? standAside = null, Action? comeBack = null)
        {
            Restore();
            _handler = handler;
            _player = player;
            _rules = rules;
            _companionsJoin = companionsJoin;
            _arm = arm;
            _standAside = standAside;
            _comeBack = comeBack;
            Treat(player);
            foreach (var opponent in opponents) { _opponents.Add(opponent); Treat(opponent); }
            TreatFollowers();
        }

        private static bool IsPlayerCompanion(Agent agent)
        {
            // Followers can enter combat through FollowAgentBehavior without AddAgentToSide.
            return MobileParty.MainParty != null && agent.Character is CharacterObject character &&
                character.IsHero && character.HeroObject?.PartyBelongedTo == MobileParty.MainParty;
        }

        // The player is a hero of his own party too, so he is told apart here.
        private bool IsFollower(Agent agent) => agent != _player && IsPlayerCompanion(agent);

        private void TreatFollowers()
        {
            foreach (var agent in Mission.Agents)
                if (IsFollower(agent)) Treat(agent);
        }

        private void StandFollowersAside()
        {
            if (_companionsJoin || _standAside == null) return;
            foreach (var agent in Mission.Agents)
            {
                if (!IsFollower(agent) || !agent.IsActive() || !_stoodAside.Add(agent)) continue;
                try { _standAside(agent); }
                catch (Exception ex) { LmmiLog.Error("Fistfight: standing a companion aside failed", ex); }
            }
        }

        /// <summary>The kit of the active rules for one agent.</summary>
        private void Treat(Agent agent)
        {
            if (!agent.IsActive()) return;
            if (IsFollower(agent) && !_companionsJoin)
            {
                // He stands aside (from the tick). Under steel he keeps his weapons; otherwise he is bare-handed, no club.
                if (_rules != BrawlRules.Steel) Disarm(agent);
                return;
            }
            switch (_rules)
            {
                case BrawlRules.Clubs: GiveClub(agent); break;
                case BrawlRules.Steel: GiveSteel(agent); break;
                default: Disarm(agent); break;
            }
        }

        private void Save(Agent agent)
        {
            if (!_saved.ContainsKey(agent)) _saved.Add(agent, new SavedEquipment(agent));
        }

        private bool TryArm(Agent agent, bool club)
        {
            if (_arm == null) return false;
            try { return _arm(agent, club); }
            catch (Exception ex) { LmmiLog.Error("Fistfight: arming a fighter failed", ex); return false; }
        }

        private void GiveClub(Agent agent)
        {
            if (_bare.Contains(agent)) { Disarm(agent); return; }
            if (!_treated.Add(agent)) return;
            Save(agent);
            Strip(agent);
            if (!TryArm(agent, true)) { _bare.Add(agent); Disarm(agent); }
        }

        private void GiveSteel(Agent agent)
        {
            // Your side fights with what it carries, or with nothing: nobody is handed a weapon he never owned.
            if (!_opponents.Contains(agent) || !_treated.Add(agent) || HasWeapon(agent) || _arm == null) return;
            Save(agent);
            TryArm(agent, false);
        }

        private static bool HasWeapon(Agent agent)
        {
            for (var slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.NumAllWeaponSlots; slot++)
                if (!agent.Equipment[slot].IsEmpty) return true;
            return false;
        }

        private void Disarm(Agent agent)
        {
            if (!agent.IsActive()) return;
            Save(agent);
            agent.IsItemUseDisabled = true;
            Strip(agent);
        }

        private static void Strip(Agent agent)
        {
            for (var slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.NumAllWeaponSlots; slot++)
            {
                if (agent.Equipment[slot].IsEmpty) continue;
                agent.TryToSheathWeaponInHand(Agent.HandIndex.OffHand, Agent.WeaponWieldActionType.Instant);
                agent.TryToSheathWeaponInHand(Agent.HandIndex.MainHand, Agent.WeaponWieldActionType.Instant);
                break;
            }
            for (var slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.NumAllWeaponSlots; slot++)
                if (!agent.Equipment[slot].IsEmpty) agent.RemoveEquippedWeapon(slot);
        }

        internal void OnJoiningFight(MissionFightHandler handler, Agent agent, bool isPlayerSide = true)
        {
            if (_handler != handler || !handler.IsThereActiveFight()) return;
            if (!isPlayerSide) _opponents.Add(agent);
            Treat(agent);
        }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (_handler != null && IsFollower(agent)) Treat(agent);
        }

        public override void OnMissionTick(float dt)
        {
            if (_handler == null) return;
            if (!_handler.IsThereActiveFight()) { Restore(); return; }
            TreatFollowers();
            StandFollowersAside();
            foreach (var agent in _handler.PlayerSideAgents) Treat(agent);
            foreach (var agent in _handler.OpponentSideAgents) { _opponents.Add(agent); Treat(agent); }
            // Keep previously captured followers in their kit even if their team/party changes mid-fight.
            foreach (var agent in _saved.Keys) Treat(agent);
        }

        internal void Restore()
        {
            _handler = null;
            foreach (var entry in _saved)
            {
                var agent = entry.Key;
                try
                {
                    if (!agent.IsActive()) continue;
                    try
                    {
                        for (var slot = EquipmentIndex.WeaponItemBeginSlot; slot < EquipmentIndex.NumAllWeaponSlots; slot++)
                        {
                            if (!agent.Equipment[slot].IsEmpty) agent.RemoveEquippedWeapon(slot);
                            var weapon = entry.Value.Weapons[slot];
                            if (!weapon.IsEmpty) agent.EquipWeaponWithNewEntity(slot, ref weapon);
                        }
                    }
                    finally { agent.IsItemUseDisabled = entry.Value.ItemUseDisabled; }
                }
                catch (Exception ex) { LmmiLog.Error("Fistfight: restoring weapons failed", ex); }
            }
            _saved.Clear();
            if (_stoodAside.Count > 0)
            {
                try { _comeBack?.Invoke(); }
                catch (Exception ex) { LmmiLog.Error("Fistfight: bringing the companions back failed", ex); }
            }
            _stoodAside.Clear();
            _opponents.Clear();
            _treated.Clear();
            _bare.Clear();
            _player = null;
            _rules = BrawlRules.Fists;
            _companionsJoin = true;
            _arm = null;
            _standAside = null;
            _comeBack = null;
        }

        protected override void OnEndMission() => Restore();
        public override void OnRemoveBehavior() => Restore();
    }

    // Native AddAgentToSide does not honor the weapon rules passed to StartCustomFight.
    [HarmonyPatch(typeof(MissionFightHandler), nameof(MissionFightHandler.AddAgentToSide))]
    internal static class FistfightJoinPatch
    {
        [HarmonyPrefix]
        private static void Prefix(MissionFightHandler __instance, Agent agent, bool isPlayerSide)
        {
            Mission.Current?.GetMissionBehavior<FistfightEquipment>()?.OnJoiningFight(__instance, agent, isPlayerSide);
        }
    }
}
