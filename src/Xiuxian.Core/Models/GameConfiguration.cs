using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class GameConfiguration
    {
        public IReadOnlyList<Realm> Realms { get; set; } = new List<Realm>();
        public IReadOnlyList<Fate> Fates { get; set; } = new List<Fate>();
    }
}
