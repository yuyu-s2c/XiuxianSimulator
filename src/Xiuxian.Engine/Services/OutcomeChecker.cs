using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Services
{
    public sealed class OutcomeChecker : IOutcomeChecker
    {
        private readonly IReadOnlyList<Outcome> _outcomes;
        private readonly ILogger<OutcomeChecker> _logger;
        private readonly IReadOnlyDictionary<string, IConditionEvaluator> _conditionEvaluators;

        public OutcomeChecker(
            IReadOnlyList<Outcome> outcomes,
            ILogger<OutcomeChecker> logger,
            IEnumerable<IConditionEvaluator> conditionEvaluators)
        {
            _outcomes = outcomes;
            _logger = logger;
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
                .Where(o => o.Conditions.Count > 0 && MatchesConditions(state, o.Conditions))
                .OrderByDescending(o => o.Priority)
                .FirstOrDefault();
        }

        private bool MatchesConditions(PlayerState state, IReadOnlyList<ConditionDefinition> conditions)
        {
            foreach (var condition in conditions)
            {
                if (!_conditionEvaluators.TryGetValue(condition.Type, out var evaluator))
                {
                    _logger.LogWarning("Unknown condition type '{ConditionType}' encountered in outcome check; treating as not matched.", condition.Type);
                    return false;
                }
                if (!evaluator.Evaluate(state, condition))
                    return false;
            }
            return true;
        }
    }
}
