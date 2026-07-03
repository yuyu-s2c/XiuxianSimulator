using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IEffectHandler
    {
        string EffectType { get; }
        void Apply(PlayerState state, EffectDefinition effect);
    }
}
