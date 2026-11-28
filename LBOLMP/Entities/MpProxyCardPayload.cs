using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LBOLMP.Net;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBOLMP.Entities
{
    /// <summary>
    /// Payload used to play a card on behalf of another player.
    /// </summary>
    public sealed class MpProxyCardPayload : MpEffectPayload
    {
        public string CardId;
        public bool Upgraded;

        /// <summary>
        /// Copies made by <see cref="Play"/>, so patches can tell a partner's proxy play apart from
        /// the receiver's own cards (and from vanilla play-twice tokens).
        /// </summary>
        private static readonly ConditionalWeakTable<Card, object> ProxyCopies = new ConditionalWeakTable<Card, object>();

        /// <summary>
        /// Whether this card is a copy played from another player.
        /// </summary>
        public static bool IsProxyCopy(Card card) => card != null && ProxyCopies.TryGetValue(card, out _);

        /// <summary>
        /// Plays the card named here on the local client.
        /// </summary>
        /// <remarks>
        /// The copy is a PlayTwiceToken, so that it can't be double-played itself, and so that a
        /// non-Ability cards don't litter the receiver's discard/exile pile.
        /// </remarks>
        public IEnumerable<BattleAction> Play(int senderId)
        {
            var copy = Library.TryCreateCard(CardId, Upgraded);
            if (copy == null)
            {
                MpPlugin.Log.LogWarning($"Cannot play '{CardId}' for player {senderId}; unknown card");
                yield break;
            }

            copy.IsPlayTwiceToken = true;
            ProxyCopies.Add(copy, null);

            yield return new PlayCardAction(copy);
        }
    }
}
