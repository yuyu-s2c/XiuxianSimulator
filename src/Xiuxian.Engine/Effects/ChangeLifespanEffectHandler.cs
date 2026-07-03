using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class ChangeLifespanEffectHandler : IEffectHandler
    {
        public string EffectType => "changeLifespan";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            if (!effect.Parameters.TryGetValue("value", out var valueValue) ||
                !int.TryParse(valueValue?.ToString(), out var value))
            {
                return;
            }

            state.MaxLifespan += value;
            state.CurrentLifespan += value;

            if (state.MaxLifespan < 1) state.MaxLifespan = 1;
            if (state.CurrentLifespan > state.MaxLifespan) state.CurrentLifespan = state.MaxLifespan;
            if (state.CurrentLifespan < 0) state.CurrentLifespan = 0;
        }
    }
}
