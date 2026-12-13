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
// ---- Brawl rules (checks written from docs/plans/S1-brawl-rules.md) ----
FistfightEquipment Fresh(out MissionFightHandler freshHandler, out Mission freshMission)
{
    freshMission = new Mission();
    Mission.Current = freshMission;
    var fresh = new FistfightEquipment { Mission = freshMission };
    freshMission.Behavior = fresh;
    freshHandler = new MissionFightHandler { Active = true };
    return fresh;
}
int armCalls = 0;
bool GiveKit(Agent agent, bool club) { armCalls++; agent.Equipment[EquipmentIndex.WeaponItemBeginSlot] = new MissionWeapon(club ? "club" : "steel"); return true; }
bool GiveNothing(Agent agent, bool club) { armCalls++; return false; }
bool OnlyWeapon(Agent agent, string id) => agent.Equipment[EquipmentIndex.WeaponItemBeginSlot].Id == id
    && Enumerable.Range(1, (int)EquipmentIndex.NumAllWeaponSlots - 1).All(i => agent.Equipment[(EquipmentIndex)i].IsEmpty);

{
    var eq = Fresh(out var h, out var m);
    var p = Armed("sword"); var e = Armed("axe"); var c = Armed("bow", companion: true);
    m.Agents.AddRange([p, e, c]); h.PlayerSideAgents.Add(p); h.OpponentSideAgents.Add(e);
    armCalls = 0;
    eq.Begin(h, p, [e], BrawlRules.Clubs, true, GiveKit);
    for (int i = 0; i < 3; i++) eq.OnMissionTick(0.1f);
    Check(OnlyWeapon(p, "club") && OnlyWeapon(e, "club") && OnlyWeapon(c, "club"), "Clubs: each fighter holds exactly one club, and the shield is gone.");
    Check(armCalls == 3, "Clubs: a club is handed out once per fighter, not on every tick.");
    Check(!p.IsItemUseDisabled && !e.IsItemUseDisabled, "Clubs: item use stays as it was.");
    eq.Restore();
    Check(p.Equipment[0].Id == "sword" && p.Equipment[0].Ammo == 17 && e.Equipment[0].Id == "axe" && c.Equipment[0].Id == "bow", "Clubs: restore returns the original weapons.");
    Check(p.Equipment[EquipmentIndex.ExtraWeaponSlot].Id == "shield" && !p.IsItemUseDisabled, "Clubs: restore returns the shield and the item-use flag.");
}
{
    var eq = Fresh(out var h, out var m);
    var p = Armed("sword"); var e = Armed("axe");
    m.Agents.AddRange([p, e]);
    armCalls = 0;
    eq.Begin(h, p, [e], BrawlRules.Clubs, true, GiveNothing);
    eq.OnMissionTick(0.1f);
    Check(Unarmed(p) && Unarmed(e), "Clubs: when no club can be given the fighter is bare-handed with item use disabled.");
    eq.Restore();
    Check(p.Equipment[0].Id == "sword" && !p.IsItemUseDisabled && e.Equipment[0].Id == "axe", "Clubs: a failed arm still restores the original kit.");
    eq.Begin(h, p, [e], BrawlRules.Clubs, true, null);
    Check(Unarmed(p) && Unarmed(e), "Clubs: with no arm delegate the fighters are bare-handed.");
    eq.Restore();
}
{
    var eq = Fresh(out var h, out var m);
    var p = Armed("sword"); var e = Armed("axe"); var thug = new Agent();
    m.Agents.AddRange([p, e, thug]);
    armCalls = 0; int sheaths = p.SheathCalls;
    eq.Begin(h, p, [e], BrawlRules.Steel, true, GiveKit);
    eq.OnMissionTick(0.1f);
    Check(e.Equipment[0].Id == "axe" && e.Equipment[EquipmentIndex.ExtraWeaponSlot].Id == "shield" && p.Equipment[0].Id == "sword" && p.Equipment[EquipmentIndex.ExtraWeaponSlot].Id == "shield", "Steel: armed fighters are not touched.");
    Check(!p.IsItemUseDisabled && p.SheathCalls == sheaths && armCalls == 0, "Steel: no flag change, no sheathing, no arming for armed fighters.");
    eq.Restore();
    var eq2 = Fresh(out var h2, out var m2);
    m2.Agents.AddRange([p, thug]);
    eq2.Begin(h2, p, [thug], BrawlRules.Steel, true, GiveKit);
    for (int i = 0; i < 3; i++) eq2.OnMissionTick(0.1f);
    Check(armCalls == 1 && thug.Equipment[0].Id == "steel", "Steel: an unarmed opponent is armed exactly once.");
    eq2.Restore();
    Check(thug.Equipment[0].IsEmpty && !thug.IsItemUseDisabled, "Steel: restore leaves the once-unarmed opponent unarmed.");
}
{
    var eq = Fresh(out var h, out var m);
    var p = Armed("sword", companion: true);   // the player is a hero of the main party too
    var e = Armed("axe"); var c1 = Armed("bow", companion: true); var c2 = Armed("spear", companion: true);
    m.Agents.AddRange([p, e, c1, c2]);
    var aside = new List<Agent>(); int back = 0;
    eq.Begin(h, p, [e], BrawlRules.Fists, false, null, aside.Add, () => back++);
    Check(aside.Count == 0, "Stance: Begin never stands a follower aside; only the tick does.");
    eq.OnMissionTick(0.1f); eq.OnMissionTick(0.1f);
    Check(aside.Count == 2 && aside.Contains(c1) && aside.Contains(c2) && !aside.Contains(p), "Stance: each follower stands aside exactly once, the player never.");
    Check(Unarmed(c1) && Unarmed(c2), "Stance: under fists the followers are bare-handed too.");
    eq.Restore(); eq.Restore();
    Check(back == 1, "Stance: the followers are brought back exactly once on restore, and not again on a second restore.");
    Check(c1.Equipment[0].Id == "bow" && c2.Equipment[0].Id == "spear", "Stance: followers regain their weapons.");

    var eq2 = Fresh(out var h2, out var m2);
    m2.Agents.AddRange([p, e, c1]);
    aside.Clear(); back = 0; armCalls = 0;
    eq2.Begin(h2, p, [e], BrawlRules.Steel, false, GiveKit, aside.Add, () => back++);
    eq2.OnMissionTick(0.1f);
    Check(c1.Equipment[0].Id == "bow" && aside.Count == 1 && armCalls == 0, "Stance: under steel a follower who stands aside keeps his weapons.");
    eq2.Restore();
    Check(back == 1, "Stance: the steel follower comes back too.");

    // The other end paths: the mission ends, or the handler reports the fight over on a tick.
    var eq3 = Fresh(out var h3, out var m3);
    m3.Agents.AddRange([p, e, c1]); aside.Clear(); back = 0;
    eq3.Begin(h3, p, [e], BrawlRules.Fists, false, null, aside.Add, () => back++);
    eq3.OnMissionTick(0.1f);
    eq3.EndMission();
    Check(back == 1 && c1.Equipment[0].Id == "bow", "Stance: the mission ending brings followers back with their weapons.");
    var eq4 = Fresh(out var h4, out var m4);
    m4.Agents.AddRange([p, e, c1]); aside.Clear(); back = 0;
    eq4.Begin(h4, p, [e], BrawlRules.Fists, false, null, aside.Add, () => back++);
    eq4.OnMissionTick(0.1f);
    h4.Active = false; eq4.OnMissionTick(0.1f);
    Check(back == 1 && c1.Equipment[0].Id == "bow" && p.Equipment[0].Id == "sword", "Stance: a fight the handler reports over restores everyone on the next tick.");
    eq4.OnMissionTick(0.1f);
    Check(back == 1, "Stance: nobody is brought back twice.");
}
{
    // Steel hands a weapon to an unarmed opponent only: your side fights with what it carries.
    var eq = Fresh(out var h, out var m);
    var p = new Agent { Character = new CharacterObject { IsHero = true, HeroObject = new Hero { PartyBelongedTo = MobileParty.MainParty } } };
    var e = Armed("axe"); var c = Armed("bow", companion: true);
    var bareCompanion = new Agent { Character = new CharacterObject { IsHero = true, HeroObject = new Hero { PartyBelongedTo = MobileParty.MainParty } } };
    m.Agents.AddRange([p, e, c, bareCompanion]); armCalls = 0;
    eq.Begin(h, p, [e], BrawlRules.Steel, true, GiveKit);
    for (int i = 0; i < 2; i++) eq.OnMissionTick(0.1f);
    Check(armCalls == 0 && p.Equipment[0].IsEmpty && bareCompanion.Equipment[0].IsEmpty, "Steel: an unarmed player or companion is not handed a weapon.");
    Check(c.Equipment[0].Id == "bow" && !c.IsItemUseDisabled, "Steel: a companion who joins keeps his weapons.");
    var lateThug = new Agent(); var lateFriend = new Agent();
    eq.OnJoiningFight(h, lateThug, isPlayerSide: false);
    eq.OnJoiningFight(h, lateFriend, isPlayerSide: true);
    Check(lateThug.Equipment[0].Id == "steel" && lateFriend.Equipment[0].IsEmpty && armCalls == 1, "Steel: a late unarmed opponent is armed, a late unarmed friend is not.");
    eq.Restore();
    Check(lateThug.Equipment[0].IsEmpty, "Steel: the late opponent's given weapon is taken back.");
}
{
    // Late joiners under clubs get the club treatment once.
    var eq = Fresh(out var h, out var m);
    var p = Armed("sword"); var e = Armed("axe"); var late = Armed("mace");
    m.Agents.AddRange([p, e]); armCalls = 0;
    eq.Begin(h, p, [e], BrawlRules.Clubs, true, GiveKit);
    eq.OnJoiningFight(h, late, isPlayerSide: false);
    h.OpponentSideAgents.Add(late);
    for (int i = 0; i < 2; i++) eq.OnMissionTick(0.1f);
    Check(OnlyWeapon(late, "club") && armCalls == 3, "Clubs: a late joiner gets one club, once.");
    eq.Restore();
    Check(late.Equipment[0].Id == "mace", "Clubs: the late joiner's own weapon comes back.");
}
Check(BrawlRulesMath.FromSetting(-1) == BrawlRules.Fists && BrawlRulesMath.FromSetting(0) == BrawlRules.Fists
    && BrawlRulesMath.FromSetting(1) == BrawlRules.Clubs && BrawlRulesMath.FromSetting(2) == BrawlRules.Steel && BrawlRulesMath.FromSetting(9) == BrawlRules.Steel,
    "Setting values map to Fists, Clubs and Steel.");
Check(BrawlRulesMath.StandingCost(BrawlRules.Fists, 3) == 0 && BrawlRulesMath.StandingCost(BrawlRules.Clubs, 3) == 0
    && BrawlRulesMath.CrimeCost(BrawlRules.Fists, 3) == 0 && BrawlRulesMath.CrimeCost(BrawlRules.Clubs, 3) == 0, "Fists and clubs cost nothing.");
Check(BrawlRulesMath.StandingCost(BrawlRules.Steel, 0) == 0 && BrawlRulesMath.StandingCost(BrawlRules.Steel, 1) == -2 && BrawlRulesMath.StandingCost(BrawlRules.Steel, 3) == -6, "Steel costs -2 standing per death.");
Check(BrawlRulesMath.CrimeCost(BrawlRules.Steel, 0) == 0 && BrawlRulesMath.CrimeCost(BrawlRules.Steel, 2) == 10 && BrawlRulesMath.CrimeCost(BrawlRules.Steel, 6) == 30
    && BrawlRulesMath.CrimeCost(BrawlRules.Steel, 20) == 30, "Steel adds 5 crime per death, capped at 30.");
Console.WriteLine($"PASS: {passed} fistfight equipment regression checks (engine doubles; no in-game combat simulation).");
