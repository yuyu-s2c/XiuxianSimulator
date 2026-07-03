using System.Collections.Generic;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IGameSession
    {
        GameState State { get; }
        void StartGame(Fate selectedFate);
        GameEvent? PrepareEvent();
        MonthlyResult ResolveOption(EventOption option);
        MonthlyResult AdvanceMonthForAi();
        IReadOnlyList<Fate> RollStartingFates(int count);
    }
}
