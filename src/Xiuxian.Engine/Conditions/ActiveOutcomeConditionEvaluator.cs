using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class ActiveOutcomeConditionEvaluator : IConditionEvaluator
    {
        public string ConditionType => "activeOutcome";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            if (!condition.Parameters.TryGetValue("outcomeId", out var outcomeIdValue))
                return false;

            var outcomeId = outcomeIdValue?.ToString();
            if (outcomeId == null)
                return false;

            return state.ActiveOutcomeId == outcomeId;
        }
    }
}
