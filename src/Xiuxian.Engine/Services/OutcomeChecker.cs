using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Services
{
    public sealed class OutcomeChecker : IOutcomeChecker
    {
        private readonly IReadOnlyList<Outcome> _outcomes;
        private readonly IReadOnlyDictionary<string, IConditionEvaluator> _conditionEvaluators;

        public OutcomeChecker(
            IReadOnlyList<Outcome> outcomes,
            IEnumerable<IConditionEvaluator> conditionEvaluators)
        {
            _outcomes = outcomes;
            _conditionEvaluators = conditionEvaluators.ToDictionary(c => c.ConditionType);
        }

        public Outcome? CheckOutcome(PlayerState state)
        {
            if (!string.IsNullOrEmpty(state.ActiveOutcomeId))
            {
                var forced = _outcomes.FirstOrDefault(o => o.Id == state.ActiveOutcomeId);
                if (forced != null) return forced;
            }

            return _outcomes
                .Where(o => MatchesConditions(state, o.Conditions))
                .OrderByDescending(o => o.Priority)
                .FirstOrDefault();
        }

        private bool MatchesConditions(PlayerState state, IReadOnlyList<ConditionDefinition> conditions)
        {
            foreach (var condition in conditions)
            {
                if (!_conditionEvaluators.TryGetValue(condition.Type, out var evaluator))
                    return false;
                if (!evaluator.Evaluate(state, condition))
                    return false;
            }
            return true;
        }
    }
}
