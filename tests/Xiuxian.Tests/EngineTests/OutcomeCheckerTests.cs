using System.Collections.Generic;
using Microsoft.Extensions.Logging.Abstractions;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Conditions;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class OutcomeCheckerTests
    {
        private static OutcomeChecker CreateChecker(IReadOnlyList<Outcome> outcomes) =>
            new OutcomeChecker(outcomes, NullLogger<OutcomeChecker>.Instance, new List<IConditionEvaluator>
            {
                new AttributeConditionEvaluator(NullLogger<AttributeConditionEvaluator>.Instance),
                new RealmConditionEvaluator(),
                new LifespanConditionEvaluator()
            });

        [Fact]
        public void CheckOutcome_WhenHealthDepleted_ShouldReturnDeathOutcome()
        {
            var outcomes = new List<Outcome>
            {
                new Outcome
                {
                    Id = "death",
                    Title = "寿终正寝",
                    Priority = 1,
                    Conditions = new List<ConditionDefinition>
                    {
                        new ConditionDefinition
                        {
                            Type = "attribute",
                            Parameters = new Dictionary<string, object>
                            {
                                ["attribute"] = "health",
                                ["operator"] = "<=",
                                ["value"] = 0
                            }
                        }
                    }
                }
            };

            var state = new PlayerState { Attributes = new Attributes { Health = 0 } };
            var checker = CreateChecker(outcomes);

            var result = checker.CheckOutcome(state);
            Assert.NotNull(result);
            Assert.Equal("death", result!.Id);
        }

        [Fact]
        public void CheckOutcome_WhenAscended_ShouldReturnAscensionOutcome()
        {
            var outcomes = new List<Outcome>
            {
                new Outcome
                {
                    Id = "ascension",
                    Title = "飞升成仙",
                    Priority = 100,
                    Conditions = new List<ConditionDefinition>
                    {
                        new ConditionDefinition
                        {
                            Type = "realm",
                            Parameters = new Dictionary<string, object>
                            {
                                ["operator"] = "==",
                                ["value"] = "Ascension"
                            }
                        }
                    }
                }
            };

            var state = new PlayerState { CurrentRealm = RealmType.Ascension };
            var checker = CreateChecker(outcomes);

            var result = checker.CheckOutcome(state);
            Assert.NotNull(result);
            Assert.Equal("ascension", result!.Id);
        }

        [Fact]
        public void CheckOutcome_ForcedOutcome_ShouldTakePrecedence()
        {
            var outcomes = new List<Outcome>
            {
                new Outcome { Id = "forced", Title = "强制结局", Priority = 1 },
                new Outcome { Id = "other", Title = "其他结局", Priority = 100 }
            };

            var state = new PlayerState { ActiveOutcomeId = "forced" };
            var checker = CreateChecker(outcomes);

            var result = checker.CheckOutcome(state);
            Assert.Equal("forced", result!.Id);
        }
    }
}
