// These doubles exercise equipment ownership without starting Bannerlord's native engine.
namespace HarmonyLib
{
    [AttributeUsage(AttributeTargets.Class)]
    internal sealed class HarmonyPatch(Type type, string method) : Attribute
    {
        internal Type TargetType { get; } = type;
        internal string TargetMethod { get; } = method;
    }
    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class HarmonyPrefix : Attribute { }
}

namespace LessMenusMoreImmersion.Logging
{
    internal static class LmmiLog
    {
        internal static readonly List<Exception> Errors = [];
        internal static void Error(string message, Exception exception) => Errors.Add(exception);
    }
}

namespace TaleWorlds.CampaignSystem.Party
{
    internal sealed class MobileParty
    {
        internal static MobileParty? MainParty { get; set; }
    }
}

namespace TaleWorlds.CampaignSystem
{
    internal sealed class Hero
    {
        internal Party.MobileParty? PartyBelongedTo { get; set; }
    }
    internal sealed class CharacterObject
    {
        internal bool IsHero { get; set; }
        internal Hero? HeroObject { get; set; }
    }
}

namespace TaleWorlds.Core
{
    internal enum EquipmentIndex { WeaponItemBeginSlot, Weapon1, Weapon2, Weapon3, ExtraWeaponSlot, NumAllWeaponSlots }
    internal struct MissionWeapon(string id, int ammo = 0)
    {
        internal string? Id = id;
        internal int Ammo = ammo;
        internal readonly bool IsEmpty => Id == null;
    }
    internal sealed class MissionEquipment
    {
        private readonly MissionWeapon[] _weapons = new MissionWeapon[(int)EquipmentIndex.NumAllWeaponSlots];
        internal MissionWeapon this[EquipmentIndex slot] { get => _weapons[(int)slot]; set => _weapons[(int)slot] = value; }
        internal void FillFrom(MissionEquipment source) => Array.Copy(source._weapons, _weapons, _weapons.Length);
    }
    internal sealed class Banner { }
}

namespace TaleWorlds.MountAndBlade
{
    using TaleWorlds.Core;
    internal sealed class Agent
    {
        internal enum HandIndex { OffHand, MainHand }
        internal enum WeaponWieldActionType { Instant }
        internal object? Character { get; set; }
        internal bool Active = true;
        internal bool IsItemUseDisabled { get; set; }
        internal MissionEquipment Equipment { get; } = new();
        internal bool FailRestore;
        internal int SheathCalls;
        internal bool IsActive() => Active;
        internal void TryToSheathWeaponInHand(HandIndex hand, WeaponWieldActionType action) => SheathCalls++;
        internal void RemoveEquippedWeapon(EquipmentIndex slot) => Equipment[slot] = default;
        internal void EquipWeaponWithNewEntity(EquipmentIndex slot, ref MissionWeapon weapon)
        {
            if (FailRestore) throw new InvalidOperationException("Simulated removed weapon entity");
            Equipment[slot] = weapon;
        }
    }
    internal sealed class Mission
    {
        internal static Mission? Current { get; set; }
        internal readonly List<Agent> Agents = [];
        internal MissionLogic? Behavior;
        internal T? GetMissionBehavior<T>() where T : MissionLogic => Behavior as T;
    }
    internal abstract class MissionLogic
    {
        internal Mission Mission { get; set; } = null!;
        public virtual void OnAgentBuild(Agent agent, Banner banner) { }
        public virtual void OnMissionTick(float dt) { }
        protected virtual void OnEndMission() { }
        public virtual void OnRemoveBehavior() { }
        internal void EndMission() => OnEndMission();
    }
}

namespace SandBox.Missions.MissionLogics
{
    using TaleWorlds.MountAndBlade;
    internal sealed class MissionFightHandler
    {
        internal bool Active;
        internal readonly List<Agent> PlayerSideAgents = [];
        internal readonly List<Agent> OpponentSideAgents = [];
        internal bool IsThereActiveFight() => Active;
        internal void AddAgentToSide(Agent agent, bool isPlayerSide) { }
    }
}
