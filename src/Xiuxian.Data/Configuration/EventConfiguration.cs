using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Data.Configuration
{
    public sealed class EventConfiguration
    {
        public List<GameEvent> Events { get; set; } = new List<GameEvent>();
    }
}
