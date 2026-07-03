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
            var attrName = condition.Parameters["attribute"].ToString()!;
            var op = condition.Parameters["operator"].ToString()!;
            var value = Convert.ToInt32(condition.Parameters["value"]);

            var current = state.Attributes.GetAttribute(attrName);
            return ComparisonHelper.Compare(current, op, value);
        }
    }
}
