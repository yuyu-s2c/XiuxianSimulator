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
            var op = condition.Parameters["operator"].ToString()!;
            var value = (RealmType)Enum.Parse(typeof(RealmType), condition.Parameters["value"].ToString()!, ignoreCase: true);

            return op switch
            {
                ">=" => state.CurrentRealm >= value,
                ">" => state.CurrentRealm > value,
                "<=" => state.CurrentRealm <= value,
                "<" => state.CurrentRealm < value,
                "==" => state.CurrentRealm == value,
                "!=" => state.CurrentRealm != value,
                _ => false
            };
        }
    }
}
