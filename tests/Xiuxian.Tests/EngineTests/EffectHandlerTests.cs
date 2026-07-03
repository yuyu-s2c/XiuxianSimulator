using Microsoft.Extensions.Logging.Abstractions;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Effects;
using Xiuxian.Engine.Interfaces;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class EffectHandlerTests
    {
        [Fact]
        public void ChangeAttribute_ShouldIncreaseAttribute()
        {
            var state = new PlayerState { Attributes = new Attributes { Comprehension = 5 } };
            var handler = new ChangeAttributeEffectHandler(NullLogger<ChangeAttributeEffectHandler>.Instance);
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

        [Fact]
        public void ChangeLifespan_ShouldIncreaseBothLifespans()
        {
            var state = new PlayerState { MaxLifespan = 80, CurrentLifespan = 80 };
            var handler = new ChangeLifespanEffectHandler();
            var effect = new EffectDefinition
            {
                Type = "changeLifespan",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["value"] = 10
                }
            };

            handler.Apply(state, effect);
            Assert.Equal(90, state.MaxLifespan);
            Assert.Equal(90, state.CurrentLifespan);
        }

        [Fact]
        public void AddItem_ShouldAddItemToInventory()
        {
            var state = new PlayerState();
            var handler = new AddItemEffectHandler();
            var effect = new EffectDefinition
            {
                Type = "addItem",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["itemId"] = "spirit_stone"
                }
            };

            handler.Apply(state, effect);
            Assert.Contains("spirit_stone", state.Inventory);
        }

        [Fact]
        public void AddItem_ShouldNotDuplicateExistingItem()
        {
            var state = new PlayerState();
            state.Inventory.Add("spirit_stone");
            var handler = new AddItemEffectHandler();
            var effect = new EffectDefinition
            {
                Type = "addItem",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["itemId"] = "spirit_stone"
                }
            };

            handler.Apply(state, effect);
            Assert.Single(state.Inventory, item => item == "spirit_stone");
        }

        [Fact]
        public void GainTechnique_ShouldAddTechnique()
        {
            var state = new PlayerState();
            var handler = new GainTechniqueEffectHandler();
            var effect = new EffectDefinition
            {
                Type = "gainTechnique",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["techniqueId"] = "fireball"
                }
            };

            handler.Apply(state, effect);
            Assert.Contains("fireball", state.Techniques);
        }

        [Fact]
        public void GainTechnique_ShouldNotDuplicateExistingTechnique()
        {
            var state = new PlayerState();
            state.Techniques.Add("fireball");
            var handler = new GainTechniqueEffectHandler();
            var effect = new EffectDefinition
            {
                Type = "gainTechnique",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["techniqueId"] = "fireball"
                }
            };

            handler.Apply(state, effect);
            Assert.Single(state.Techniques, technique => technique == "fireball");
        }

        [Fact]
        public void TryBreakthrough_ShouldDelegateToBreakthroughService()
        {
            var state = new PlayerState();
            var fakeService = new FakeBreakthroughService();
            var handler = new TryBreakthroughEffectHandler(fakeService);
            var effect = new EffectDefinition { Type = "tryBreakthrough" };

            handler.Apply(state, effect);

            Assert.True(fakeService.WasCalled);
            Assert.Same(state, fakeService.CalledWithState);
        }

        private sealed class FakeBreakthroughService : IBreakthroughService
        {
            public bool WasCalled { get; private set; }
            public PlayerState? CalledWithState { get; private set; }

            public bool TryBreakthrough(PlayerState state)
            {
                WasCalled = true;
                CalledWithState = state;
                return true;
            }

            public int CalculateBreakthroughChance(PlayerState state) => 0;
        }
    }
}
