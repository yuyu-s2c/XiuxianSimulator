using System.Collections.Generic;
using Microsoft.Extensions.Logging.Abstractions;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Conditions;
using Xiuxian.Engine.Effects;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class GameSessionTests
    {
        private static GameSession CreateSession(
            IReadOnlyList<GameEvent>? events = null,
            IReadOnlyList<Fate>? fates = null,
            IReadOnlyList<Outcome>? outcomes = null,
            int? seed = 42)
        {
            var realms = new List<Realm>
            {
                new Realm { Type = RealmType.QiRefining, RequiredCultivation = 100, LifespanBonus = 0, BreakthroughBaseChance = 50 },
                new Realm { Type = RealmType.Foundation, RequiredCultivation = 300, LifespanBonus = 50, BreakthroughBaseChance = 50 }
            };

            var random = new RandomService(seed ?? 42);
            var evaluators = new List<IConditionEvaluator> { new AttributeConditionEvaluator(NullLogger<AttributeConditionEvaluator>.Instance), new RealmConditionEvaluator(), new LifespanConditionEvaluator() };
            var effectHandlers = new List<IEffectHandler>
            {
                new ChangeAttributeEffectHandler(NullLogger<ChangeAttributeEffectHandler>.Instance),
                new ChangeLifespanEffectHandler(),
                new AddItemEffectHandler(),
                new GainTechniqueEffectHandler(),
                new TriggerEndingEffectHandler()
            };

            var eventEngine = new EventEngine(random, NullLogger<EventEngine>.Instance, evaluators, effectHandlers);
            var cultivation = new CultivationService(realms);
            var breakthrough = new BreakthroughService(realms, random);
            var outcomeChecker = new OutcomeChecker(outcomes ?? new List<Outcome>(), NullLogger<OutcomeChecker>.Instance, evaluators);

            return new GameSession(
                events ?? new List<GameEvent>
                {
                    new GameEvent
                    {
                        Id = "test-event",
                        Title = "测试事件",
                        Weight = 1,
                        Options = new List<EventOption>
                        {
                            new EventOption
                            {
                                Text = "测试选项",
                                Effects = new List<EffectDefinition>
                                {
                                    new EffectDefinition
                                    {
                                        Type = "changeAttribute",
                                        Parameters = new Dictionary<string, object>
                                        {
                                            ["attribute"] = "comprehension",
                                            ["value"] = 1
                                        }
                                    }
                                }
                            }
                        }
                    }
                },
                fates ?? new List<Fate>(),
                eventEngine,
                cultivation,
                breakthrough,
                outcomeChecker,
                random);
        }

        [Fact]
        public void StartGame_ShouldApplyFateModifiers()
        {
            var session = CreateSession();
            var fate = new Fate
            {
                AttributeModifiers = new Attributes { RootBone = 10 }
            };

            session.StartGame(fate);

            Assert.Equal(10, session.State.Player.Attributes.RootBone);
        }

        [Fact]
        public void PrepareEvent_ShouldAdvanceTurnAndReduceLifespan()
        {
            var session = CreateSession();
            session.StartGame(new Fate());

            session.PrepareEvent();

            Assert.Equal(2, session.State.Turn);
            Assert.Equal(79, session.State.Player.CurrentLifespan);
        }

        [Fact]
        public void ResolveOption_ShouldApplyEffectsAndCheckOutcome()
        {
            var session = CreateSession();
            session.StartGame(new Fate());
            var evt = session.PrepareEvent();
            Assert.NotNull(evt);

            var option = evt!.Options[0];
            session.ResolveOption(option);

            Assert.NotNull(session.State.LastMonthlyResult);
        }
    }
}
