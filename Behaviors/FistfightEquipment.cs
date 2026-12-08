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
        private MissionFightHandler? _handler;

        internal void Begin(MissionFightHandler handler, Agent player, IEnumerable<Agent> opponents)
        {
            Restore();
            _handler = handler;
            Disarm(player);
            foreach (var opponent in opponents) Disarm(opponent);
            DisarmFollowers();
        }

        private static bool IsPlayerCompanion(Agent agent)
        {
            // Followers can enter combat through FollowAgentBehavior without AddAgentToSide.
            return MobileParty.MainParty != null && agent.Character is CharacterObject character &&
                character.IsHero && character.HeroObject?.PartyBelongedTo == MobileParty.MainParty;
        }

        private void DisarmFollowers()
        {
            foreach (var agent in Mission.Agents)
                if (IsPlayerCompanion(agent)) Disarm(agent);
        }

        private void Disarm(Agent agent)
        {
            if (!agent.IsActive()) return;
            if (!_saved.ContainsKey(agent)) _saved.Add(agent, new SavedEquipment(agent));
            agent.IsItemUseDisabled = true;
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

        internal void OnJoiningFight(MissionFightHandler handler, Agent agent)
        {
            if (_handler == handler && handler.IsThereActiveFight()) Disarm(agent);
        }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (_handler != null && IsPlayerCompanion(agent)) Disarm(agent);
        }

        public override void OnMissionTick(float dt)
        {
            if (_handler == null) return;
            if (!_handler.IsThereActiveFight()) { Restore(); return; }
            DisarmFollowers();
            foreach (var agent in _handler.PlayerSideAgents) Disarm(agent);
            foreach (var agent in _handler.OpponentSideAgents) Disarm(agent);
            // Keep previously captured followers unarmed even if their team/party changes mid-fight.
            foreach (var agent in _saved.Keys) Disarm(agent);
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
        }

        protected override void OnEndMission() => Restore();
        public override void OnRemoveBehavior() => Restore();
    }

    // Native AddAgentToSide does not honor the weapon rules passed to StartCustomFight.
    [HarmonyPatch(typeof(MissionFightHandler), nameof(MissionFightHandler.AddAgentToSide))]
    internal static class FistfightJoinPatch
    {
        [HarmonyPrefix]
        private static void Prefix(MissionFightHandler __instance, Agent agent)
        {
            Mission.Current?.GetMissionBehavior<FistfightEquipment>()?.OnJoiningFight(__instance, agent);
        }
    }
}
