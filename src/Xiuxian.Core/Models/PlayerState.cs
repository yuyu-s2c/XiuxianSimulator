using System.Collections.Generic;
using Xiuxian.Core.Enums;

namespace Xiuxian.Core.Models
{
    public sealed class PlayerState
    {
        public string Name { get; set; } = "无名修士";
        public int Age { get; set; } = 16;
        public RealmType CurrentRealm { get; set; } = RealmType.QiRefining;
        public int Cultivation { get; set; } = 0;
        public int MaxLifespan { get; set; } = 80;
        public int CurrentLifespan { get; set; } = 80;
        public Attributes Attributes { get; set; } = new Attributes();
        public List<string> Techniques { get; set; } = new List<string>();
        public List<string> Inventory { get; set; } = new List<string>();
        public string? ActiveOutcomeId { get; set; }
        public Fate? SelectedFate { get; set; }

        public PlayerState Clone()
        {
            return new PlayerState
            {
                Name = Name,
                Age = Age,
                CurrentRealm = CurrentRealm,
                Cultivation = Cultivation,
                MaxLifespan = MaxLifespan,
                CurrentLifespan = CurrentLifespan,
                Attributes = Attributes.Clone(),
                Techniques = new List<string>(Techniques),
                Inventory = new List<string>(Inventory),
                ActiveOutcomeId = ActiveOutcomeId,
                SelectedFate = SelectedFate
            };
        }
    }
}
