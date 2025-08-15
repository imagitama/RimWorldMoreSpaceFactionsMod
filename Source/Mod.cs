using HarmonyLib;
using Verse;

namespace RimWorldMoreSpaceFactionsMod
{
    [StaticConstructorOnStartup]
    public static class Main
    {
        static Main()
        {
            Logger.LogMessage("Starting up...");

            var harmony = new Harmony("imagitama.morespacefactions");
            harmony.PatchAll();
        }
    }
}
