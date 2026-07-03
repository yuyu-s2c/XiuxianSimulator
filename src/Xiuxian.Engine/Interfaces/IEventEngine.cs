using System.Collections.Generic;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IEventEngine
    {
        GameEvent? SelectEvent(PlayerState state, IReadOnlyList<GameEvent> events);
        MonthlyResult ApplyOption(PlayerState state, GameEvent gameEvent, EventOption option);
        IReadOnlyList<EventOption> GetAvailableOptions(PlayerState state, GameEvent gameEvent);
    }
}
