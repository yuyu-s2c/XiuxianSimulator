using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class LifespanConditionEvaluator : IConditionEvaluator
    {
        public string ConditionType => "lifespan";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            if (!condition.Parameters.TryGetValue("operator", out var operatorValue) ||
                !condition.Parameters.TryGetValue("value", out var valueValue))
            {
                return false;
            }

            var op = operatorValue.ToString()!;
            if (!int.TryParse(valueValue.ToString(), out var value))
                return false;

            return ComparisonHelper.Compare(state.CurrentLifespan, op, value);
        }
    }
}
