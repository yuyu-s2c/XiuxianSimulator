using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class EffectDefinition
    {
        public string Type { get; set; } = string.Empty;
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
    }
}
