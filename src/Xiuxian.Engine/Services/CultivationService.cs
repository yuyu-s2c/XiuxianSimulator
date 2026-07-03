using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Services
{
    public sealed class CultivationService : ICultivationService
    {
        private readonly IReadOnlyList<Realm> _realms;

        public CultivationService(IReadOnlyList<Realm> realms)
        {
            _realms = realms;
        }

        public void ApplyMonthlyCultivation(PlayerState state)
        {
            var gain = CalculateCultivationGain(state);
            state.Cultivation += gain;

            var currentRealm = GetRealm(state.CurrentRealm);
            if (currentRealm == null || currentRealm.IsMax) return;

            if (state.Cultivation >= currentRealm.RequiredCultivation)
            {
                state.Cultivation = currentRealm.RequiredCultivation;
            }
        }

        public int CalculateCultivationGain(PlayerState state)
        {
            var baseGain = state.Attributes.RootBone + state.Attributes.Comprehension / 2;
            if (baseGain < 1) baseGain = 1;

            var currentRealm = GetRealm(state.CurrentRealm);
            var realmMultiplier = currentRealm?.CultivationMultiplier ?? 1.0;

            var techniqueBonus = 1 + state.Techniques.Count * 0.1;

            var fateModifier = state.SelectedFate?.CultivationSpeedModifier ?? 1.0;

            return (int)(baseGain * realmMultiplier * techniqueBonus * fateModifier);
        }

        private Realm? GetRealm(Core.Enums.RealmType type) => _realms.FirstOrDefault(r => r.Type == type);
    }
}
