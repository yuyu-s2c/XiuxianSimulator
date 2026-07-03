using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class GameEvent
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Weight { get; set; } = 1;
        public IReadOnlyList<ConditionDefinition> Conditions { get; set; } = new List<ConditionDefinition>();
        public IReadOnlyList<EventOption> Options { get; set; } = new List<EventOption>();
    }
}
