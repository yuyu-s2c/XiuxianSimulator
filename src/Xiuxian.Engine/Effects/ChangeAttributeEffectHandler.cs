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
            if (!effect.Parameters.TryGetValue("attribute", out var attributeValue) ||
                !effect.Parameters.TryGetValue("value", out var valueValue))
            {
                return;
            }

            var attrName = attributeValue?.ToString();
            if (attrName == null || !int.TryParse(valueValue?.ToString(), out var value))
                return;

            state.Attributes.ModifyAttribute(attrName, value);
            state.Attributes.Clamp();
        }
    }
}
