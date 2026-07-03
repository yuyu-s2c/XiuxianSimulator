using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class EventOption
    {
        public string Text { get; set; } = string.Empty;
        public IReadOnlyList<ConditionDefinition> Conditions { get; set; } = new List<ConditionDefinition>();
        public IReadOnlyList<EffectDefinition> Effects { get; set; } = new List<EffectDefinition>();
    }
}
