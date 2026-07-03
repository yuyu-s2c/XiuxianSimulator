using Microsoft.Extensions.Logging;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class AttributeConditionEvaluator : IConditionEvaluator
    {
        private readonly ILogger<AttributeConditionEvaluator> _logger;

        public AttributeConditionEvaluator(ILogger<AttributeConditionEvaluator> logger)
        {
            _logger = logger;
        }

        public string ConditionType => "attribute";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            if (!condition.Parameters.TryGetValue("attribute", out var attributeValue) ||
                !condition.Parameters.TryGetValue("operator", out var operatorValue) ||
                !condition.Parameters.TryGetValue("value", out var valueValue))
            {
                return false;
            }

            var attrName = attributeValue.ToString()!;
            var op = operatorValue.ToString()!;
            if (!int.TryParse(valueValue.ToString(), out var value))
                return false;

            if (!state.Attributes.IsKnownAttribute(attrName))
            {
                _logger.LogWarning("Unknown attribute name '{AttributeName}' in condition; treating as not matched.", attrName);
                return false;
            }

            var current = state.Attributes.GetAttribute(attrName);
            return ComparisonHelper.Compare(current, op, value);
        }
    }
}
