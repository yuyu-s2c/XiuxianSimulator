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
        public double CultivationMultiplier { get; set; } = 1.0;

        public bool IsMax => Type == RealmType.Ascension;
    }
}
