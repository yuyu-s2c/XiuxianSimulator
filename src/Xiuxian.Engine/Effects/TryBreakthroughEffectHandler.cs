using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class TryBreakthroughEffectHandler : IEffectHandler
    {
        private readonly IBreakthroughService _breakthroughService;

        public string EffectType => "tryBreakthrough";

        public TryBreakthroughEffectHandler(IBreakthroughService breakthroughService)
        {
            _breakthroughService = breakthroughService;
        }

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            _breakthroughService.TryBreakthrough(state);
        }
    }
}
