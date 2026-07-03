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
            var op = condition.Parameters["operator"].ToString()!;
            var value = Convert.ToInt32(condition.Parameters["value"]);

            return op switch
            {
                ">=" => state.CurrentLifespan >= value,
                ">" => state.CurrentLifespan > value,
                "<=" => state.CurrentLifespan <= value,
                "<" => state.CurrentLifespan < value,
                "==" => state.CurrentLifespan == value,
                "!=" => state.CurrentLifespan != value,
                _ => false
            };
        }
    }
}
