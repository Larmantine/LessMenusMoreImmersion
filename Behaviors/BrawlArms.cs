using System;
using LessMenusMoreImmersion.Logging;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace LessMenusMoreImmersion.Behaviors
{
    /// <summary>Hands a street brawler a club or a cheap steel weapon.</summary>
    internal static class BrawlArms
    {
        private static readonly string[] Steel = { "peasant_hatchet_1_t1", "peasant_sickle_1_t1", "peasant_hammer_1_t1" };

        private static ItemObject? Item(string id)
        {
            try { return Game.Current?.ObjectManager?.GetObject<ItemObject>(id); }
            catch (Exception ex) { LmmiLog.Error($"Brawl: looking up item '{id}' threw", ex); return null; }
        }

        /// <summary>False when no item was found or equipping failed (the caller falls back).</summary>
        internal static bool Give(Agent agent, bool club)
        {
            try
            {
                var weapon = club
                    ? Item("wooden_sword_t1") ?? Item("peasant_hammer_1_t1")
                    : Item(Steel[MBRandom.RandomInt(Steel.Length)]);
                if (weapon == null) { LmmiLog.Info($"Brawl: no {(club ? "club" : "steel weapon")} item found for {agent.Name}."); return false; }
                var w = new MissionWeapon(weapon, null, null);
                agent.EquipWeaponWithNewEntity(EquipmentIndex.Weapon0, ref w);
                agent.WieldInitialWeapons(Agent.WeaponWieldActionType.Instant, Equipment.InitialWeaponEquipPreference.MeleeForMainHand);
                return true;
            }
            catch (Exception ex)
            {
                LmmiLog.Error("Brawl: arming a fighter failed", ex);
                return false;
            }
        }
    }
}
