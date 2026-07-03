using Xiuxian.Core.Models;
using Xiuxian.Engine.Effects;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class EffectHandlerTests
    {
        [Fact]
        public void ChangeAttribute_ShouldIncreaseAttribute()
        {
            var state = new PlayerState { Attributes = new Attributes { Comprehension = 5 } };
            var handler = new ChangeAttributeEffectHandler();
            var effect = new EffectDefinition
            {
                Type = "changeAttribute",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["attribute"] = "comprehension",
                    ["value"] = 10
                }
            };

            handler.Apply(state, effect);
            Assert.Equal(15, state.Attributes.Comprehension);
        }

        [Fact]
        public void TriggerEnding_ShouldSetOutcomeId()
        {
            var state = new PlayerState();
            var handler = new TriggerEndingEffectHandler();
            var effect = new EffectDefinition
            {
                Type = "triggerEnding",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["outcomeId"] = "ascension"
                }
            };

            handler.Apply(state, effect);
            Assert.Equal("ascension", state.ActiveOutcomeId);
        }
    }
}
