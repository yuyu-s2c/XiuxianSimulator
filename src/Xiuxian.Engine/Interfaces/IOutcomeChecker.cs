using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IOutcomeChecker
    {
        Outcome? CheckOutcome(PlayerState state);
    }
}
