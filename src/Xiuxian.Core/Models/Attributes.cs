using System;
using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class Attributes
    {
        public int Comprehension { get; set; }
        public int RootBone { get; set; }
        public int Luck { get; set; }
        public int Chance { get; set; }
        public int Merit { get; set; }
        public int Demon { get; set; }
        public int Health { get; set; }

        public int GetAttribute(string name)
        {
            return name.ToLowerInvariant() switch
            {
                "comprehension" => Comprehension,
                "rootbone" => RootBone,
                "luck" => Luck,
                "chance" => Chance,
                "merit" => Merit,
                "demon" => Demon,
                "health" => Health,
                _ => 0
            };
        }

        public void ModifyAttribute(string name, int delta)
        {
            switch (name.ToLowerInvariant())
            {
                case "comprehension": Comprehension += delta; break;
                case "rootbone": RootBone += delta; break;
                case "luck": Luck += delta; break;
                case "chance": Chance += delta; break;
                case "merit": Merit += delta; break;
                case "demon": Demon += delta; break;
                case "health": Health += delta; break;
                default: return;
            }
        }

        public bool IsKnownAttribute(string name)
        {
            return name.ToLowerInvariant() switch
            {
                "comprehension" => true,
                "rootbone" => true,
                "luck" => true,
                "chance" => true,
                "merit" => true,
                "demon" => true,
                "health" => true,
                _ => false
            };
        }

        public Attributes Clone()
        {
            return new Attributes
            {
                Comprehension = Comprehension,
                RootBone = RootBone,
                Luck = Luck,
                Chance = Chance,
                Merit = Merit,
                Demon = Demon,
                Health = Health
            };
        }

        public void Clamp(int min = 0, int max = 999)
        {
            Comprehension = ClampValue(Comprehension, min, max);
            RootBone = ClampValue(RootBone, min, max);
            Luck = ClampValue(Luck, min, max);
            Chance = ClampValue(Chance, min, max);
            Merit = ClampValue(Merit, min, max);
            Demon = ClampValue(Demon, min, max);
            Health = ClampValue(Health, min, max);
        }

        private static int ClampValue(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
