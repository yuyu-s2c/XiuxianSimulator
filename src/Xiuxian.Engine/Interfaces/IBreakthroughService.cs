using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IBreakthroughService
    {
        bool TryBreakthrough(PlayerState state);
        int CalculateBreakthroughChance(PlayerState state);
    }
}
