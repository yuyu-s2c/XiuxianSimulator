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

            var current = GetAttributeValue(state, attrName);
            return op switch
            {
                ">=" => current >= value,
                ">" => current > value,
                "<=" => current <= value,
                "<" => current < value,
                "==" => current == value,
                "!=" => current != value,
                _ => false
            };
        }

        private static int GetAttributeValue(PlayerState state, string name)
        {
            return name.ToLowerInvariant() switch
            {
                "comprehension" => state.Attributes.Comprehension,
                "rootbone" => state.Attributes.RootBone,
                "luck" => state.Attributes.Luck,
                "chance" => state.Attributes.Chance,
                "merit" => state.Attributes.Merit,
                "demon" => state.Attributes.Demon,
                "health" => state.Attributes.Health,
                _ => 0
            };
        }
    }
}
