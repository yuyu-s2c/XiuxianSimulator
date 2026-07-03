using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class TriggerEndingEffectHandler : IEffectHandler
    {
        public string EffectType => "triggerEnding";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            if (!effect.Parameters.TryGetValue("outcomeId", out var outcomeIdValue))
                return;

            var outcomeId = outcomeIdValue?.ToString();
            if (outcomeId == null)
                return;

            state.ActiveOutcomeId = outcomeId;
        }
    }
}
