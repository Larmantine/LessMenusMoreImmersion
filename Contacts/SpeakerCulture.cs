using LessMenusMoreImmersion.Settings;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace LessMenusMoreImmersion.Contacts
{
    /// <summary>
    /// Whose culture speaks. A settlement keeps the culture it was founded with, but its garrison serves whoever holds
    /// it now: after the Empire takes an Aserai town, the guards on the gate are the Empire's men. Guards, castellans,
    /// masters-at-arms and garrison soldiers judge you as their own people would; townsfolk and notables stay local.
    /// </summary>
    internal static class SpeakerCulture
    {
        /// <summary>The garrison man speaking: his own culture if we can see him, else his lord's, else the settlement's.</summary>
        public static CultureObject? OfGarrison(Settlement? settlement, Agent? speaker = null)
        {
            var character = (speaker?.Character as CharacterObject) ?? ConversationSoldier();
            return character?.Culture ?? settlement?.OwnerClan?.Culture ?? settlement?.Culture;
        }

        /// <summary>The player's people hold this place (owner clan's or its realm's culture is the player's).</summary>
        public static bool RulersArePlayersPeople(Settlement? settlement)
        {
            var mine = Hero.MainHero?.Culture;
            if (settlement == null || mine == null) return false;
            return settlement.OwnerClan?.Culture == mine || settlement.OwnerClan?.Kingdom?.Culture == mine;
        }

        /// <summary>How much the garrison resents the player's kind: 0 for their own people, scaled by the prejudice setting.</summary>
        public static float GarrisonResentment(Settlement? settlement, Agent? speaker = null)
        {
            var theirs = OfGarrison(settlement, speaker);
            var mine = Hero.MainHero?.Culture;
            if (theirs == null || mine == null || theirs == mine) return 0f;
            // A guard does not sneer at the people his own lord belongs to, whatever village he was raised in.
            if (RulersArePlayersPeople(settlement)) return 0f;
            return CultureRelations.Multiplier(theirs.StringId, mine.StringId) * LmmiSettingsProvider.ForeignerPrejudicePercent / 100f;
        }

        /// <summary>The soldier in the current one-to-one conversation, if there is one (never a hero).</summary>
        private static CharacterObject? ConversationSoldier()
        {
            if (Campaign.Current?.ConversationManager?.IsConversationInProgress != true) return null;
            var partner = CharacterObject.OneToOneConversationCharacter;
            return partner != null && !partner.IsHero && partner.IsSoldier ? partner : null;
        }
    }
}
