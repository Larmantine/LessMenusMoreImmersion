using System;
using LessMenusMoreImmersion.Contacts;
using LessMenusMoreImmersion.Logging;
using LessMenusMoreImmersion.Settings;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.MountAndBlade;

namespace LessMenusMoreImmersion.Behaviors
{
    /// <summary>Whether your companions join a street brawl: the MCM value, or what you told them in this settlement.</summary>
    internal static class BrawlStance
    {
        private static bool? _override;
        private static string? _overrideIn;

        /// <summary>A spoken stance wins until you leave the settlement it was given in.</summary>
        internal static bool CompanionsJoin =>
            _override is bool spoken && _overrideIn != null && Settlement.CurrentSettlement?.StringId == _overrideIn
                ? spoken
                : LmmiSettingsProvider.CompanionsJoinBrawls;

        /// <summary>Only sets a flag: a team never changes inside a conversation callback.</summary>
        internal static void Set(bool join)
        {
            var here = Settlement.CurrentSettlement;
            if (here == null) return;
            _override = join;
            _overrideIn = here.StringId;
            LmmiLog.Info($"Brawl: companions {(join ? "will join" : "will stay out of")} a fight in {here.Name}.");
        }

        private static bool CompanionHere()
        {
            var hero = Hero.OneToOneConversationHero;
            return hero != null && hero != Hero.MainHero && hero.IsPlayerCompanion &&
                MobileParty.MainParty != null && hero.PartyBelongedTo == MobileParty.MainParty &&
                Settlement.CurrentSettlement != null && Mission.Current != null && LmmiSettingsProvider.EnableStreetEvents;
        }

        internal static void AddDialogs(CampaignGameStarter starter)
        {
            starter.AddPlayerLine("lmmi_brawl_stance_out", "hero_main_options", "lmmi_brawl_stance_out_reply",
                "{=lmmi_brawl_stance_out}If there's trouble here, stay out of it.",
                () => CompanionHere() && CompanionsJoin,
                () => Guard(() => Set(false)));
            starter.AddDialogLine("lmmi_brawl_stance_out_reply", "lmmi_brawl_stance_out_reply", "hero_main_options",
                "{=!}{LMMI_BRAWL_STANCE_OUT}",
                () => Flavor.Say("LMMI_BRAWL_STANCE_OUT",
                    "{=lmmi_brawl_stance_out_resp}As you say. I'll keep my hands to myself.",
                    "{=lmmi_brawl_stance_out_resp_2}If you're sure. I'll watch from the side."),
                null);

            starter.AddPlayerLine("lmmi_brawl_stance_in", "hero_main_options", "lmmi_brawl_stance_in_reply",
                "{=lmmi_brawl_stance_in}If there's trouble here, back me up.",
                () => CompanionHere() && !CompanionsJoin,
                () => Guard(() => Set(true)));
            starter.AddDialogLine("lmmi_brawl_stance_in_reply", "lmmi_brawl_stance_in_reply", "hero_main_options",
                "{=!}{LMMI_BRAWL_STANCE_IN}",
                () => Flavor.Say("LMMI_BRAWL_STANCE_IN",
                    "{=lmmi_brawl_stance_in_resp}Gladly. I was hoping you'd say that.",
                    "{=lmmi_brawl_stance_in_resp_2}With you, then. Whatever comes."),
                null);
        }

        private static void Guard(Action action)
        {
            try { action(); }
            catch (Exception ex) { LmmiLog.Error("Brawl: stance talk failed", ex); }
        }
    }
}
