using Microsoft.Extensions.Logging;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class ChangeAttributeEffectHandler : IEffectHandler
    {
        private readonly ILogger<ChangeAttributeEffectHandler> _logger;

        public ChangeAttributeEffectHandler(ILogger<ChangeAttributeEffectHandler> logger)
        {
            _logger = logger;
        }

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

            if (!state.Attributes.IsKnownAttribute(attrName))
            {
                _logger.LogWarning("Unknown attribute name '{AttributeName}' in effect; skipping.", attrName);
                return;
            }

            state.Attributes.ModifyAttribute(attrName, value);
            state.Attributes.Clamp();
        }
    }
}
