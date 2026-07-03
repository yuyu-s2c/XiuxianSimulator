using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class AttributeConditionEvaluator : IConditionEvaluator
    {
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

            var current = state.Attributes.GetAttribute(attrName);
            return ComparisonHelper.Compare(current, op, value);
        }
    }
}
