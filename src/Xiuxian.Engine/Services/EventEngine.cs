using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Models;

namespace Xiuxian.Engine.Services
{
    public sealed class EventEngine : IEventEngine
    {
        private readonly IRandomService _random;
        private readonly ILogger<EventEngine> _logger;
        private readonly IReadOnlyDictionary<string, IConditionEvaluator> _conditionEvaluators;
        private readonly IReadOnlyDictionary<string, IEffectHandler> _effectHandlers;

        public EventEngine(
            IRandomService random,
            ILogger<EventEngine> logger,
            IEnumerable<IConditionEvaluator> conditionEvaluators,
            IEnumerable<IEffectHandler> effectHandlers)
        {
            _random = random;
            _logger = logger;
            _conditionEvaluators = conditionEvaluators.ToDictionary(c => c.ConditionType);
            _effectHandlers = effectHandlers.ToDictionary(e => e.EffectType);
        }

        public GameEvent? SelectEvent(PlayerState state, IReadOnlyList<GameEvent> events)
        {
            var candidates = events.Where(e => MatchesConditions(state, e.Conditions)).ToList();
            if (candidates.Count == 0) return null;

            var totalWeight = candidates.Sum(e => e.Weight);
            if (totalWeight <= 0)
            {
                _logger.LogWarning("All candidate events have zero weight; falling back to the last candidate.");
                return candidates[candidates.Count - 1];
            }

            var roll = _random.Next(totalWeight);
            GameEvent? selected = null;
            foreach (var candidate in candidates)
            {
                roll -= candidate.Weight;
                if (roll < 0)
                {
                    selected = candidate;
                    break;
                }
            }

            return selected ?? candidates[candidates.Count - 1];
        }

        public MonthlyResult ApplyOption(PlayerState state, GameEvent gameEvent, EventOption option)
        {
            var result = new MonthlyResult
            {
                Year = state.Age,
                Event = gameEvent,
                SelectedOption = option
            };

            foreach (var effect in option.Effects)
            {
                ApplyEffect(state, effect, result);
            }

            result.LogEntries.Add($"{gameEvent.Title}：{option.Text}");
            return result;
        }

        public IReadOnlyList<EventOption> GetAvailableOptions(PlayerState state, GameEvent gameEvent)
        {
            return gameEvent.Options.Where(o => MatchesConditions(state, o.Conditions)).ToList();
        }

        private bool MatchesConditions(PlayerState state, IReadOnlyList<ConditionDefinition> conditions)
        {
            foreach (var condition in conditions)
            {
                if (!_conditionEvaluators.TryGetValue(condition.Type, out var evaluator))
                {
                    _logger.LogWarning("Unknown condition type '{ConditionType}' encountered; treating as not matched.", condition.Type);
                    return false;
                }
                if (!evaluator.Evaluate(state, condition))
                    return false;
            }
            return true;
        }

        private void ApplyEffect(PlayerState state, EffectDefinition effect, MonthlyResult result)
        {
            if (!_effectHandlers.TryGetValue(effect.Type, out var handler))
            {
                _logger.LogWarning("Unknown effect type '{EffectType}' encountered; skipping.", effect.Type);
                result.AppliedEffects.Add(new AppliedEffect
                {
                    EffectType = effect.Type,
                    Description = $"未知效果 {effect.Type}，已跳过。"
                });
                return;
            }

            handler.Apply(state, effect);
            result.AppliedEffects.Add(new AppliedEffect
            {
                EffectType = effect.Type,
                Description = $"执行效果 {effect.Type}"
            });
        }
    }
}
