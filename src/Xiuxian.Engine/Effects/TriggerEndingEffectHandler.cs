using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class TriggerEndingEffectHandler : IEffectHandler
    {
        public string EffectType => "triggerEnding";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            var outcomeId = effect.Parameters["outcomeId"].ToString()!;
            state.ActiveOutcomeId = outcomeId;
        }
    }
}
