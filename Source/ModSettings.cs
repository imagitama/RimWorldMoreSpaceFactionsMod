using UnityEngine;
using Verse;
using RimWorld;

namespace RimWorldMoreSpaceFactionsMod
{
    public class ModSettings_RimWorldMoreSpaceFactionsMod : ModSettings
    {
        public int numberOfSpaceFactions = 3;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref numberOfSpaceFactions, "numberOfSpaceFactions", 3);
            base.ExposeData();
        }
    }

    public class Mod_RimWorldMoreSpaceFactionsMod : Mod
    {
        public static ModSettings_RimWorldMoreSpaceFactionsMod Settings;

        public Mod_RimWorldMoreSpaceFactionsMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<ModSettings_RimWorldMoreSpaceFactionsMod>();
        }

        public override string SettingsCategory()
        {
            return "More Space Factions";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            string buffer = Settings.numberOfSpaceFactions.ToString();
            listing.Label("Number of space factions:");
            listing.IntEntry(ref Settings.numberOfSpaceFactions, ref buffer);

            listing.GapLine();

            listing.Label("For existing saves:");
            if (Widgets.ButtonText(listing.GetRect(30f), "Re-assign all existing platforms"))
            {
                Find.WindowStack.Add(
                    Dialog_MessageBox.CreateConfirmation(
                        "Are you sure you want to do this? It will randomly generate new factions and is intended for existing saves only!",
                        () =>
                        {
                            if (Current.Game != null)
                            {
                                MoreSpaceFactionsGenerator.Generate();
                            }
                            else
                            {
                                Messages.Message("No active game to modify", MessageTypeDefOf.RejectInput);
                            }
                        },
                        destructive: true
                    )
                );
            }

            listing.End();
        }
    }
}
