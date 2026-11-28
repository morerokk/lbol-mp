using HarmonyLib;
using LBOLMP.Session;
using LBOLMP.Session.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBOLMP.Patches
{
    /// <summary>
    /// A player who is out of the fight stops drawing cards at the start of their turn.
    /// </summary>
    [HarmonyPatch(typeof(DrawManyCardAction), "ResolvePhase")]
    public static class DownedDrawPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(DrawManyCardAction __instance)
        {
            bool skip = MpSafe.Run("DownedDrawPatch", () =>
                MpSession.IsActive
                && MpBattleSync.InBattle
                && MpDownedPlayers.OutOfFight
                && __instance.Battle != null
                && __instance.Battle.StartTurnDrawing, false);

            return !skip;
        }
    }

    /// <summary>
    /// Prevent healing defeated players, sorry corpserunners
    /// </summary>
    [HarmonyPatch(typeof(Unit), nameof(Unit.Heal))]
    public static class DownedHealPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Unit __instance, ref int __result)
        {
            bool skip = MpSafe.Run("DownedHealPatch", () =>
                MpSession.IsActive && MpDownedPlayers.IsLocalDownedUnit(__instance), false);

            if (!skip)
            {
                return true;
            }

            __result = 0;
            return false;
        }
    }
}
