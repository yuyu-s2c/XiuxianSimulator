using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class ItemConditionEvaluator : IConditionEvaluator
    {
        public string ConditionType => "item";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            if (!condition.Parameters.TryGetValue("itemId", out var itemIdValue))
                return false;

            var itemId = itemIdValue.ToString()!;
            return state.Inventory.Contains(itemId);
        }
    }
}
