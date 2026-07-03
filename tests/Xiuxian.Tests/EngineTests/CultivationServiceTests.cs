using System.Collections.Generic;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class CultivationServiceTests
    {
        private static IReadOnlyList<Realm> GetRealms() => new List<Realm>
        {
            new Realm { Type = RealmType.QiRefining, RequiredCultivation = 100, LifespanBonus = 0 },
            new Realm { Type = RealmType.Foundation, RequiredCultivation = 300, LifespanBonus = 50 }
        };

        [Fact]
        public void ApplyMonthlyCultivation_ShouldIncreaseCultivation()
        {
            var service = new CultivationService(GetRealms());
            var state = new PlayerState { Attributes = new Attributes { RootBone = 10, Comprehension = 10 } };

            service.ApplyMonthlyCultivation(state);

            Assert.True(state.Cultivation > 0);
        }

        [Fact]
        public void ApplyMonthlyCultivation_ShouldCapAtRequired()
        {
            var service = new CultivationService(GetRealms());
            var state = new PlayerState
            {
                Cultivation = 99,
                Attributes = new Attributes { RootBone = 100, Comprehension = 100 }
            };

            service.ApplyMonthlyCultivation(state);

            Assert.Equal(100, state.Cultivation);
        }
    }
}
