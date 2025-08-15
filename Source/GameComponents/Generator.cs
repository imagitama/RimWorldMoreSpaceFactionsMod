using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RimWorldMoreSpaceFactionsMod
{
	public class MoreSpaceFactionsGenerator : GameComponent
	{
		private bool alreadyApplied;

		public MoreSpaceFactionsGenerator(Game game) { }

		public override void ExposeData()
		{
			Scribe_Values.Look(ref alreadyApplied, "moreSpaceFactionsGeneratorAlreadyApplied", false);
		}

		public override void StartedNewGame()
		{
			TryApply();
		}

		private void TryApply()
		{
			if (alreadyApplied)
			{
				Logger.LogMessage("Skipping - already applied");
				return;
			};

			Generate();

			alreadyApplied = true;
		}

		public static void Generate() {
			try
			{
				Logger.LogMessage("Generating...");

				var worldObjects = Find.WorldObjects?.AllWorldObjects;
				var factions = Find.FactionManager?.AllFactionsListForReading;
				if (worldObjects == null || factions == null) return;

				Logger.LogMessage($"Found {worldObjects.Count} world objects");
				Logger.LogMessage($"Found {factions.Count} factions");

				var platforms = worldObjects.Where(wo =>
						wo.def != null && wo.def.defName == "SpaceSettlement")
					.ToList();

				Logger.LogMessage($"Found {platforms.Count} orbital platforms:");

				foreach (var platform in platforms)
				{
					Logger.LogMessage($"  '{platform}'");
				}

				if (platforms.Count == 0) return;

				Faction initialSpaceFaction = platforms.Select(p => GetFaction(p)).FirstOrDefault(f => f != null);

				if (initialSpaceFaction == null || initialSpaceFaction.def == null) return;

				Logger.LogMessage($"Found initial space faction '{initialSpaceFaction}'");

				var newSpaceFactions = new List<Faction> { initialSpaceFaction };

				int numSpaceFactionsToGenerate = Mod_RimWorldMoreSpaceFactionsMod.Settings.numberOfSpaceFactions;

				Logger.LogMessage($"Generating {numSpaceFactionsToGenerate} factions...");

				for (int i = 0; i < numSpaceFactionsToGenerate; i++)
				{
					var faction = FactionGenerator.NewGeneratedFaction(new FactionGeneratorParms(initialSpaceFaction.def));

					// generating a faction automatically creates a settlement on the planet
					WorldObject factionSettlement = Find.WorldObjects.AllWorldObjects.FirstOrDefault(wo => GetFaction(wo) == faction);
					Find.WorldObjects.Remove(factionSettlement);

                    Find.FactionManager.Add(faction);

					// set neutral goodwill among the sibling guilds
					foreach (var otherFaction in newSpaceFactions)
					{
						otherFaction.TryAffectGoodwillWith(faction, 0);
						faction.TryAffectGoodwillWith(otherFaction, 0);
					}

					newSpaceFactions.Add(faction);

					Logger.LogMessage($"Generated faction '{faction.Name}'");
				}

				var rng = new System.Random(GenTicks.TicksGame);
				foreach (var platform in platforms)
				{
					var targetFaction = newSpaceFactions[rng.Next(newSpaceFactions.Count)];

					Logger.LogMessage($"Setting orbital platform '{platform}' to faction '{targetFaction}'");

					TrySetFaction(platform, targetFaction);
				}

				Logger.LogMessage("All done");
			}
			catch (Exception e)
			{
				Log.Error($"Failed to generate more space factions: {e}");
			}
		}

		private static Faction GetFaction(WorldObject wo)
		{
			var field = typeof(WorldObject).GetField("factionInt", BindingFlags.Instance | BindingFlags.NonPublic);
			return (Faction)field.GetValue(wo);
		}

		private static void TrySetFaction(WorldObject wo, Faction newFaction)
		{
			if (wo is MapParent mp)
			{
				mp.SetFaction(newFaction);
				return;
			}

			var mi = wo.GetType().GetMethod("SetFaction", new[] { typeof(Faction) });
			if (mi != null)
			{
				mi.Invoke(wo, new object[] { newFaction });
				return;
			}

			Logger.LogMessage("Failed to set faction");
		}
	}
}
