using System.Collections.Generic;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class BreakthroughServiceTests
    {
        private static IReadOnlyList<Realm> GetRealms() => new List<Realm>
        {
            new Realm { Type = RealmType.QiRefining, RequiredCultivation = 100, LifespanBonus = 20, BreakthroughBaseChance = 30 },
            new Realm { Type = RealmType.Foundation, RequiredCultivation = 300, LifespanBonus = 50, BreakthroughBaseChance = 25 }
        };

        [Fact]
        public void TryBreakthrough_WhenCultivationNotEnough_ShouldFail()
        {
            var random = new FakeRandomService(0);
            var service = new BreakthroughService(GetRealms(), random);
            var state = new PlayerState { Cultivation = 50 };

            var result = service.TryBreakthrough(state);

            Assert.False(result);
            Assert.Equal(RealmType.QiRefining, state.CurrentRealm);
        }

        [Fact]
        public void TryBreakthrough_WhenRollBelowChance_ShouldAdvanceRealm()
        {
            var random = new FakeRandomService(94);
            var service = new BreakthroughService(GetRealms(), random);
            var state = new PlayerState
            {
                Cultivation = 100,
                Attributes = new Attributes { Comprehension = 100, Luck = 100, Merit = 100 }
            };

            var result = service.TryBreakthrough(state);

            Assert.True(result);
            Assert.Equal(RealmType.Foundation, state.CurrentRealm);
        }

        [Fact]
        public void TryBreakthrough_WhenRollAtOrAboveChance_ShouldFail()
        {
            var random = new FakeRandomService(95);
            var service = new BreakthroughService(GetRealms(), random);
            var state = new PlayerState
            {
                Cultivation = 100,
                Attributes = new Attributes { Comprehension = 100, Luck = 100, Merit = 100 }
            };

            var result = service.TryBreakthrough(state);

            Assert.False(result);
            Assert.Equal(RealmType.QiRefining, state.CurrentRealm);
        }

        private sealed class FakeRandomService : IRandomService
        {
            private readonly int _value;

            public FakeRandomService(int value)
            {
                _value = value;
            }

            public int Next(int minValue, int maxValue) => _value;

            public int Next(int maxValue) => _value;

            public double NextDouble() => _value;
        }
    }
}
