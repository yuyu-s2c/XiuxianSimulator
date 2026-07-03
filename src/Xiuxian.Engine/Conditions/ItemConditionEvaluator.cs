using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class ItemConditionEvaluator : IConditionEvaluator
    {
        public string ConditionType => "item";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            var itemId = condition.Parameters["itemId"].ToString()!;
            return state.Inventory.Contains(itemId);
        }
    }
}
