using System;
using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Models;

namespace Xiuxian.Engine.Services
{
    public sealed class GameSession : IGameSession
    {
        private readonly IReadOnlyList<GameEvent> _events;
        private readonly IReadOnlyList<Fate> _fates;
        private readonly IEventEngine _eventEngine;
        private readonly ICultivationService _cultivationService;
        private readonly IBreakthroughService _breakthroughService;
        private readonly IOutcomeChecker _outcomeChecker;
        private readonly IRandomService _random;

        public GameSession(
            IReadOnlyList<GameEvent> events,
            IReadOnlyList<Fate> fates,
            IEventEngine eventEngine,
            ICultivationService cultivationService,
            IBreakthroughService breakthroughService,
            IOutcomeChecker outcomeChecker,
            IRandomService random)
        {
            _events = events;
            _fates = fates;
            _eventEngine = eventEngine;
            _cultivationService = cultivationService;
            _breakthroughService = breakthroughService;
            _outcomeChecker = outcomeChecker;
            _random = random;
            State = new GameState();
        }

        public GameState State { get; }

        public void StartGame(Fate selectedFate)
        {
            State.Player = new PlayerState();
            ApplyFateModifiers(selectedFate);
            State.IsGameOver = false;
            State.CurrentOutcome = null;
            State.LastMonthlyResult = null;
        }

        public IReadOnlyList<Fate> RollStartingFates(int count)
        {
            var available = _fates.Where(f => !f.IsHidden).ToList();
            if (available.Count <= count) return available;

            var result = new List<Fate>();
            var indices = Enumerable.Range(0, available.Count).ToList();
            while (result.Count < count && indices.Count > 0)
            {
                var idx = _random.Next(indices.Count);
                result.Add(available[indices[idx]]);
                indices.RemoveAt(idx);
            }
            return result;
        }

        public GameEvent? PrepareEvent()
        {
            if (State.IsGameOver)
                throw new InvalidOperationException("Game is already over.");

            // 1. 年龄与寿元
            State.Player.Age += 1;
            State.Player.CurrentLifespan -= 1;

            // 2. 自动修炼
            _cultivationService.ApplyMonthlyCultivation(State.Player);

            // 3. 尝试突破（修为已满时）
            _breakthroughService.TryBreakthrough(State.Player);

            // 4. 选择事件
            var evt = _eventEngine.SelectEvent(State.Player, _events);
            State.LastMonthlyResult = new MonthlyResult { Year = State.Player.Age, Event = evt };

            // 5. 结局检查（ PrepareEvent 阶段也可能因寿元耗尽等触发结局）
            var outcome = _outcomeChecker.CheckOutcome(State.Player);
            if (outcome != null)
            {
                State.CurrentOutcome = outcome;
                State.IsGameOver = true;
            }

            return evt;
        }

        public MonthlyResult ResolveOption(EventOption option)
        {
            if (State.IsGameOver)
                throw new InvalidOperationException("Game is already over.");

            var evt = State.LastMonthlyResult?.Event;
            if (evt == null)
                throw new InvalidOperationException("No pending event to resolve.");

            var result = _eventEngine.ApplyOption(State.Player, evt, option);
            State.LastMonthlyResult = result;

            // 5. 结局检查
            var outcome = _outcomeChecker.CheckOutcome(State.Player);
            if (outcome != null)
            {
                State.CurrentOutcome = outcome;
                State.IsGameOver = true;
            }

            return result;
        }

        public MonthlyResult AdvanceMonthForAi()
        {
            var evt = PrepareEvent();
            if (evt == null) return State.LastMonthlyResult!;

            var options = _eventEngine.GetAvailableOptions(State.Player, evt);
            if (options.Count == 0) return State.LastMonthlyResult!;

            var option = options[_random.Next(options.Count)];
            return ResolveOption(option);
        }

        private void ApplyFateModifiers(Fate fate)
        {
            State.Player.Attributes.Comprehension += fate.AttributeModifiers.Comprehension;
            State.Player.Attributes.RootBone += fate.AttributeModifiers.RootBone;
            State.Player.Attributes.Luck += fate.AttributeModifiers.Luck;
            State.Player.Attributes.Chance += fate.AttributeModifiers.Chance;
            State.Player.Attributes.Merit += fate.AttributeModifiers.Merit;
            State.Player.Attributes.Demon += fate.AttributeModifiers.Demon;
            State.Player.Attributes.Health += fate.AttributeModifiers.Health;
            State.Player.Attributes.Clamp();

            State.Player.MaxLifespan += fate.AttributeModifiers.Health / 2;
            if (State.Player.MaxLifespan < 1) State.Player.MaxLifespan = 1;
            State.Player.CurrentLifespan = State.Player.MaxLifespan;
        }
    }
}
