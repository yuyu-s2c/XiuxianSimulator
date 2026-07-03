using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class AddItemEffectHandler : IEffectHandler
    {
        public string EffectType => "addItem";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            if (!effect.Parameters.TryGetValue("itemId", out var itemIdValue))
                return;

            var itemId = itemIdValue?.ToString();
            if (itemId == null)
                return;

            if (!state.Inventory.Contains(itemId))
                state.Inventory.Add(itemId);
        }
    }
}
