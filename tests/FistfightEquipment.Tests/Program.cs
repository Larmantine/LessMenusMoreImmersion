using LessMenusMoreImmersion.Behaviors;
using LessMenusMoreImmersion.Logging;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

int passed = 0;
void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
    passed++;
}
Agent Armed(string weapon, bool companion = false, bool disabled = false)
{
    var agent = new Agent { IsItemUseDisabled = disabled };
    agent.Equipment[EquipmentIndex.WeaponItemBeginSlot] = new MissionWeapon(weapon, 17);
    agent.Equipment[EquipmentIndex.ExtraWeaponSlot] = new MissionWeapon("shield");
    if (companion) agent.Character = new CharacterObject { IsHero = true, HeroObject = new Hero { PartyBelongedTo = MobileParty.MainParty } };
    return agent;
}
bool Unarmed(Agent agent) => Enumerable.Range(0, (int)EquipmentIndex.NumAllWeaponSlots)
    .All(i => agent.Equipment[(EquipmentIndex)i].IsEmpty) && agent.IsItemUseDisabled;

MobileParty.MainParty = new MobileParty();
var mission = new Mission();
Mission.Current = mission;
var equipment = new FistfightEquipment { Mission = mission };
mission.Behavior = equipment;
var handler = new MissionFightHandler();
var player = Armed("sword");
var enemy = Armed("axe");
var companion = Armed("bow", companion: true, disabled: true);
var bystander = Armed("town guard");
mission.Agents.AddRange([player, enemy, companion, bystander]);

equipment.OnMissionTick(0.1f);
Check(!Unarmed(companion), "Companions must keep weapons outside LMMI fistfights.");
equipment.Begin(handler, player, [enemy]);
handler.Active = true;
Check(Unarmed(player) && Unarmed(enemy) && Unarmed(companion), "Existing followers must be disarmed before the fight starts.");
Check(bystander.Equipment[0].Id == "town guard", "Uninvolved NPC equipment must stay intact.");

var lateCompanion = Armed("late sword", companion: true);
mission.Agents.Add(lateCompanion);
equipment.OnAgentBuild(lateCompanion, new Banner());
Check(Unarmed(lateCompanion), "Followers built during a fistfight must immediately be unarmed.");
var reassignedCompanion = Armed("new party member");
mission.Agents.Add(reassignedCompanion);
reassignedCompanion.Character = new CharacterObject { IsHero = true, HeroObject = new Hero { PartyBelongedTo = MobileParty.MainParty } };
equipment.OnMissionTick(0.1f);
Check(Unarmed(reassignedCompanion), "A companion joining the party in-scene must be caught without a build or fight-handler callback.");
var joiningEnemy = Armed("joining mace");
equipment.OnJoiningFight(new MissionFightHandler { Active = true }, joiningEnemy);
Check(joiningEnemy.Equipment[0].Id == "joining mace", "Another handler must not inherit this fistfight's rules.");
equipment.OnJoiningFight(handler, joiningEnemy);
Check(Unarmed(joiningEnemy), "Late participants must be disarmed before the handler arms its combat AI.");

companion.Equipment[EquipmentIndex.WeaponItemBeginSlot] = new MissionWeapon("picked up sword");
companion.IsItemUseDisabled = false;
equipment.OnMissionTick(0.1f);
Check(Unarmed(companion), "Re-equipped weapons and item-use changes must not bypass fistfight rules.");
int sheathCalls = companion.SheathCalls;
equipment.OnMissionTick(0.1f);
Check(companion.SheathCalls == sheathCalls, "Unarmed fighters must not receive repeated sheath animations.");

equipment.Restore();
Check(player.Equipment[0].Id == "sword" && !player.IsItemUseDisabled, "Player equipment and item-use state must be restored.");
Check(companion.Equipment[0].Id == "bow" && companion.Equipment[0].Ammo == 17 && companion.IsItemUseDisabled,
    "Companion's original weapon, ammunition and disabled flag must survive repeated enforcement.");
Check(companion.Equipment[EquipmentIndex.ExtraWeaponSlot].Id == "shield", "The extra weapon slot must be restored.");
Check(lateCompanion.Equipment[0].Id == "late sword" && joiningEnemy.Equipment[0].Id == "joining mace", "Late arrivals must regain original equipment.");
equipment.Restore();
Check(player.Equipment[0].Id == "sword", "Cleanup must be safe to repeat.");

foreach (var end in new Action[] { equipment.Restore, equipment.EndMission, equipment.OnRemoveBehavior, () => equipment.OnMissionTick(0.1f) })
{
    equipment.Begin(handler, player, [enemy]);
    handler.Active = false;
    end();
    Check(player.Equipment[0].Id == "sword" && companion.Equipment[0].Id == "bow", "Completion, failed startup and mission teardown must restore weapons.");
}

equipment.Begin(handler, player, [enemy]);
enemy.Active = false;
equipment.Restore();
Check(player.Equipment[0].Id == "sword", "A defeated participant must not prevent other equipment being restored.");
enemy.Active = true;
equipment.Begin(handler, player, [enemy]);
player.FailRestore = true;
equipment.Restore();
Check(companion.Equipment[0].Id == "bow" && LmmiLog.Errors.Count == 1, "One failed restore must not prevent restoring companions.");
Check(!player.IsItemUseDisabled, "Item-use state must be restored even if restoring a weapon fails.");
player.FailRestore = false;

var armedNewcomer = Armed("armed fight sword", companion: true);
equipment.OnJoiningFight(handler, armedNewcomer);
equipment.OnAgentBuild(armedNewcomer, new Banner());
Check(armedNewcomer.Equipment[0].Id == "armed fight sword", "Subsequent armed fights must keep their equipment.");
Console.WriteLine($"PASS: {passed} fistfight equipment regression checks (engine doubles; no in-game combat simulation).");
