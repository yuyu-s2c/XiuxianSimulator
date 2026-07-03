using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class ChangeAttributeEffectHandler : IEffectHandler
    {
        public string EffectType => "changeAttribute";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            var attrName = effect.Parameters["attribute"].ToString()!;
            var value = Convert.ToInt32(effect.Parameters["value"]);

            state.Attributes.ModifyAttribute(attrName, value);
            state.Attributes.Clamp();
        }
    }
}
