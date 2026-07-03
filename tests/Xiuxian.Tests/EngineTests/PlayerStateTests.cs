using Xiuxian.Core.Models;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class PlayerStateTests
    {
        [Fact]
        public void Attributes_Clamp_ShouldClampNegativeToZero()
        {
            var attrs = new Attributes { Comprehension = -10, RootBone = 5 };
            attrs.Clamp();
            Assert.Equal(0, attrs.Comprehension);
            Assert.Equal(5, attrs.RootBone);
        }

        [Fact]
        public void PlayerState_Clone_ShouldCreateIndependentCopy()
        {
            var state = new PlayerState { Age = 20, Attributes = new Attributes { Comprehension = 10 } };
            var clone = state.Clone();
            clone.Age = 30;
            clone.Attributes.Comprehension = 99;

            Assert.Equal(20, state.Age);
            Assert.Equal(10, state.Attributes.Comprehension);
        }
    }
}
