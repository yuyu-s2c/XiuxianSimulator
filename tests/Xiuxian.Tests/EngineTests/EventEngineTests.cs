using System.Collections.Generic;
using Microsoft.Extensions.Logging.Abstractions;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Conditions;
using Xiuxian.Engine.Effects;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class EventEngineTests
    {
        private static EventEngine CreateEngine(IRandomService? random = null)
        {
            return new EventEngine(
                random ?? new RandomService(42),
                NullLogger<EventEngine>.Instance,
                new List<IConditionEvaluator>
                {
                    new AttributeConditionEvaluator(NullLogger<AttributeConditionEvaluator>.Instance),
                    new RealmConditionEvaluator(),
                    new ItemConditionEvaluator(),
                    new LifespanConditionEvaluator()
                },
                new List<IEffectHandler>
                {
                    new ChangeAttributeEffectHandler(NullLogger<ChangeAttributeEffectHandler>.Instance),
                    new ChangeLifespanEffectHandler(),
                    new AddItemEffectHandler(),
                    new GainTechniqueEffectHandler(),
                    new TriggerEndingEffectHandler()
                });
        }

        [Fact]
        public void SelectEvent_ShouldReturnWeightedEvent()
        {
            var engine = CreateEngine(new RandomService(1));
            var state = new PlayerState();
            var events = new List<GameEvent>
            {
                new GameEvent
                {
                    Id = "always",
                    Title = "日常修炼",
                    Weight = 1,
                    Options = new List<EventOption>
                    {
                        new EventOption
                        {
                            Text = "打坐",
                            Effects = new List<EffectDefinition>()
                        }
                    }
                }
            };

            var result = engine.SelectEvent(state, events);
            Assert.NotNull(result);
            Assert.Equal("always", result!.Id);
        }

        [Fact]
        public void ApplyOption_ShouldExecuteEffects()
        {
            var engine = CreateEngine();
            var state = new PlayerState { Attributes = new Attributes { Comprehension = 5 } };
            var evt = new GameEvent
            {
                Title = "测试事件",
                Options = new List<EventOption>
                {
                    new EventOption
                    {
                        Text = "学习",
                        Effects = new List<EffectDefinition>
                        {
                            new EffectDefinition
                            {
                                Type = "changeAttribute",
                                Parameters = new Dictionary<string, object>
                                {
                                    ["attribute"] = "comprehension",
                                    ["value"] = 5
                                }
                            }
                        }
                    }
                }
            };

            var result = engine.ApplyOption(state, evt, evt.Options[0]);
            Assert.Equal(10, state.Attributes.Comprehension);
            Assert.Contains("测试事件", result.LogEntries[0]);
        }

        [Fact]
        public void GetAvailableOptions_ShouldFilterByConditions()
        {
            var engine = CreateEngine();
            var state = new PlayerState { Attributes = new Attributes { Comprehension = 5 } };
            var evt = new GameEvent
            {
                Options = new List<EventOption>
                {
                    new EventOption
                    {
                        Text = "高悟性选项",
                        Conditions = new List<ConditionDefinition>
                        {
                            new ConditionDefinition
                            {
                                Type = "attribute",
                                Parameters = new Dictionary<string, object>
                                {
                                    ["attribute"] = "comprehension",
                                    ["operator"] = ">=",
                                    ["value"] = 10
                                }
                            }
                        }
                    },
                    new EventOption
                    {
                        Text = "普通选项",
                        Effects = new List<EffectDefinition>()
                    }
                }
            };

            var options = engine.GetAvailableOptions(state, evt);
            Assert.Single(options);
            Assert.Equal("普通选项", options[0].Text);
        }
    }
}
