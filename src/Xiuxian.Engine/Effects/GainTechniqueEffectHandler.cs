using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class GainTechniqueEffectHandler : IEffectHandler
    {
        public string EffectType => "gainTechnique";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            var techniqueId = effect.Parameters["techniqueId"].ToString()!;
            if (!state.Techniques.Contains(techniqueId))
                state.Techniques.Add(techniqueId);
        }
    }
}
