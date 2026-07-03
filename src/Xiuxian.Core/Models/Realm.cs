using Xiuxian.Core.Enums;

namespace Xiuxian.Core.Models
{
    public sealed class Realm
    {
        public RealmType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public int RequiredCultivation { get; set; }
        public int LifespanBonus { get; set; }
        public int BreakthroughBaseChance { get; set; }

        public bool IsMax => Type == RealmType.Ascension;
    }
}
