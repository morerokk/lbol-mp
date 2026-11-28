using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Reimu;
using LBoLEntitySideloader;
using LBoLEntitySideloader.Attributes;
using UnityEngine;

namespace LBOLMP.Entities.StatusEffects
{
    public sealed class MpHatefulOrbsSeDefinition : LbolMpStatusEffectTemplate
    {
        public override IdContainer GetId() => nameof(MpHatefulOrbsSe);

        // TODO: Give this its own icon.
        public override Sprite LoadSprite() => null;

        public override StatusEffectConfig MakeConfig()
        {
            var config = DefaultConfig();
            config.Type = StatusEffectType.Positive;
            config.HasLevel = true;
            config.HasDuration = false;

            return config;
        }
    }

    [EntityLogic(typeof(MpHatefulOrbsSeDefinition))]
    public sealed class MpHatefulOrbsSe : StatusEffect
    {
        /// <summary>
        /// Enemies each orb has hit so far, in the order it hit them
        /// </summary>
        private readonly Dictionary<Card, List<EnemyUnit>> _hit = new Dictionary<Card, List<EnemyUnit>>();

        protected override void OnAdded(Unit unit)
        {
            HandleOwnerEvent(Owner.DamageDealt, OnDamageDealt);
            ReactOwnerEvent(Battle.CardUsed, new EventSequencedReactor<CardUsingEventArgs>(OnCardDone));
            ReactOwnerEvent(Battle.CardPlayed, new EventSequencedReactor<CardUsingEventArgs>(OnCardDone));
        }

        private void OnDamageDealt(DamageEventArgs args)
        {
            if (!(args.ActionSource is YinyangCardBase orb)
                || !(args.Target is EnemyUnit enemy)
                || args.DamageInfo.DamageType != DamageType.Attack)
            {
                return;
            }

            if (!_hit.TryGetValue(orb, out var hit))
            {
                hit = new List<EnemyUnit>();
                _hit[orb] = hit;
            }

            if (!hit.Contains(enemy))
            {
                hit.Add(enemy);
            }
        }

        // After the orb is done, so its own hit is not boosted by the Vulnerable
        private IEnumerable<BattleAction> OnCardDone(CardUsingEventArgs args)
        {
            if (!(args.Card is YinyangCardBase orb) || !_hit.TryGetValue(orb, out var hit))
            {
                yield break;
            }

            _hit.Remove(orb);
            var targets = hit.Where(enemy => enemy.IsAlive).ToList();

            if (Battle.BattleShouldEnd || targets.Count == 0)
            {
                yield break;
            }

            NotifyActivating();

            foreach (var enemy in targets)
            {
                yield return new ApplyStatusEffectAction<Weak>(enemy, duration: Level, occupationTime: 0.1f);
                yield return new ApplyStatusEffectAction<Vulnerable>(enemy, duration: Level, occupationTime: 0.1f);
            }
        }
    }
}
