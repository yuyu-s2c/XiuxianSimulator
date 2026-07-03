using Microsoft.Extensions.Logging.Abstractions;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Conditions;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class ConditionEvaluatorTests
    {
        [Fact]
        public void AttributeCondition_GreaterOrEqual_ShouldMatch()
        {
            var state = new PlayerState { Attributes = new Attributes { Comprehension = 10 } };
            var eval = new AttributeConditionEvaluator(NullLogger<AttributeConditionEvaluator>.Instance);
            var condition = new ConditionDefinition
            {
                Type = "attribute",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["attribute"] = "comprehension",
                    ["operator"] = ">=",
                    ["value"] = 10
                }
            };

            Assert.True(eval.Evaluate(state, condition));
        }

        [Fact]
        public void RealmCondition_ShouldMatchCurrentRealm()
        {
            var state = new PlayerState { CurrentRealm = RealmType.Foundation };
            var eval = new RealmConditionEvaluator();
            var condition = new ConditionDefinition
            {
                Type = "realm",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["operator"] = ">=",
                    ["value"] = "QiRefining"
                }
            };

            Assert.True(eval.Evaluate(state, condition));
        }

        [Fact]
        public void LifespanCondition_ShouldMatchCurrentLifespan()
        {
            var state = new PlayerState { CurrentLifespan = 0 };
            var eval = new LifespanConditionEvaluator();
            var condition = new ConditionDefinition
            {
                Type = "lifespan",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["operator"] = "<=",
                    ["value"] = 0
                }
            };

            Assert.True(eval.Evaluate(state, condition));
        }

        [Fact]
        public void ItemCondition_WhenItemPresent_ShouldReturnTrue()
        {
            var state = new PlayerState();
            state.Inventory.Add("spirit_stone");
            var eval = new ItemConditionEvaluator();
            var condition = new ConditionDefinition
            {
                Type = "item",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["itemId"] = "spirit_stone"
                }
            };

            Assert.True(eval.Evaluate(state, condition));
        }

        [Fact]
        public void ItemCondition_WhenItemMissing_ShouldReturnFalse()
        {
            var state = new PlayerState();
            var eval = new ItemConditionEvaluator();
            var condition = new ConditionDefinition
            {
                Type = "item",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["itemId"] = "spirit_stone"
                }
            };

            Assert.False(eval.Evaluate(state, condition));
        }

        [Fact]
        public void ActiveOutcomeCondition_WhenOutcomeIdMatches_ShouldReturnTrue()
        {
            var state = new PlayerState { ActiveOutcomeId = "forced_ending" };
            var eval = new ActiveOutcomeConditionEvaluator();
            var condition = new ConditionDefinition
            {
                Type = "activeOutcome",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["outcomeId"] = "forced_ending"
                }
            };

            Assert.True(eval.Evaluate(state, condition));
        }

        [Fact]
        public void ActiveOutcomeCondition_WhenOutcomeIdMismatch_ShouldReturnFalse()
        {
            var state = new PlayerState { ActiveOutcomeId = "other_ending" };
            var eval = new ActiveOutcomeConditionEvaluator();
            var condition = new ConditionDefinition
            {
                Type = "activeOutcome",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["outcomeId"] = "forced_ending"
                }
            };

            Assert.False(eval.Evaluate(state, condition));
        }
    }
}
