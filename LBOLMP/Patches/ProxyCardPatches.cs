using HarmonyLib;
using LBOLMP.Entities;
using LBoL.Core.Cards;

namespace LBOLMP.Patches
{
    /// <summary>
    /// Fixes the game throwing exceptions on proxy-played cards with Overdrive effects
    /// </summary>
    [HarmonyPatch(typeof(Card), nameof(Card.Overdrive))]
    internal static class ProxyCardOverdrivePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Card __instance, ref bool __result)
        {
            bool skip = MpSafe.Run("ProxyCardOverdrivePatch",
                () => __instance.Battle == null || MpProxyCardPayload.IsProxyCopy(__instance),
                false);

            if (!skip)
            {
                return true;
            }

            __result = false;
            return false;
        }
    }
}
