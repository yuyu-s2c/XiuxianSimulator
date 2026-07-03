using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class Outcome
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; } = 0;
        public IReadOnlyList<ConditionDefinition> Conditions { get; set; } = new List<ConditionDefinition>();
    }
}
