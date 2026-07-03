using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class ChangeAttributeEffectHandler : IEffectHandler
    {
        public string EffectType => "changeAttribute";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            var attrName = effect.Parameters["attribute"].ToString()!;
            var value = Convert.ToInt32(effect.Parameters["value"]);

            switch (attrName.ToLowerInvariant())
            {
                case "comprehension": state.Attributes.Comprehension += value; break;
                case "rootbone": state.Attributes.RootBone += value; break;
                case "luck": state.Attributes.Luck += value; break;
                case "chance": state.Attributes.Chance += value; break;
                case "merit": state.Attributes.Merit += value; break;
                case "demon": state.Attributes.Demon += value; break;
                case "health": state.Attributes.Health += value; break;
            }

            state.Attributes.Clamp();
        }
    }
}
