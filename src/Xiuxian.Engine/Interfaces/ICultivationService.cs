using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface ICultivationService
    {
        void ApplyMonthlyCultivation(PlayerState state);
        int CalculateCultivationGain(PlayerState state);
    }
}
