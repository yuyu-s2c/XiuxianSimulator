using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class GainTechniqueEffectHandler : IEffectHandler
    {
        public string EffectType => "gainTechnique";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            if (!effect.Parameters.TryGetValue("techniqueId", out var techniqueIdValue))
                return;

            var techniqueId = techniqueIdValue?.ToString();
            if (techniqueId == null)
                return;

            if (!state.Techniques.Contains(techniqueId))
                state.Techniques.Add(techniqueId);
        }
    }
}
