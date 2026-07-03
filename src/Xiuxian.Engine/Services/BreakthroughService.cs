using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Services
{
    public sealed class BreakthroughService : IBreakthroughService
    {
        private readonly IReadOnlyList<Realm> _realms;
        private readonly IRandomService _random;

        public BreakthroughService(IReadOnlyList<Realm> realms, IRandomService random)
        {
            _realms = realms;
            _random = random;
        }

        public bool TryBreakthrough(PlayerState state)
        {
            var current = _realms.FirstOrDefault(r => r.Type == state.CurrentRealm);
            if (current == null || current.IsMax) return false;

            if (state.Cultivation < current.RequiredCultivation)
                return false;

            var chance = CalculateBreakthroughChance(state);
            var roll = _random.Next(100);
            if (roll < chance)
            {
                state.CurrentRealm = (RealmType)((int)state.CurrentRealm + 1);
                state.Cultivation = 0;
                ApplyRealmBonuses(state);
                return true;
            }

            state.Cultivation = (int)(state.Cultivation * 0.5);
            state.Attributes.Health -= 10;
            state.Attributes.Clamp();
            return false;
        }

        public int CalculateBreakthroughChance(PlayerState state)
        {
            var current = _realms.FirstOrDefault(r => r.Type == state.CurrentRealm);
            if (current == null) return 0;

            var chance = current.BreakthroughBaseChance
                + state.Attributes.Comprehension / 2
                + state.Attributes.Luck / 4
                + state.Attributes.Merit / 4;

            if (chance > 95) chance = 95;
            if (chance < 5) chance = 5;
            return chance;
        }

        private void ApplyRealmBonuses(PlayerState state)
        {
            var current = _realms.FirstOrDefault(r => r.Type == state.CurrentRealm);
            if (current == null) return;

            state.MaxLifespan += current.LifespanBonus;
            state.CurrentLifespan += current.LifespanBonus;
            state.Attributes.Health += 20;
            state.Attributes.Clamp();
        }
    }
}
