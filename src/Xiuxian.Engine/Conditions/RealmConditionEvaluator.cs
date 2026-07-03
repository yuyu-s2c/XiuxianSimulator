using System;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class RealmConditionEvaluator : IConditionEvaluator
    {
        public string ConditionType => "realm";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            if (!condition.Parameters.TryGetValue("operator", out var operatorValue) ||
                !condition.Parameters.TryGetValue("value", out var valueValue))
            {
                return false;
            }

            var op = operatorValue.ToString()!;
            if (!Enum.TryParse<RealmType>(valueValue.ToString(), ignoreCase: true, out var value))
                return false;

            return ComparisonHelper.Compare((int)state.CurrentRealm, op, (int)value);
        }
    }
}
