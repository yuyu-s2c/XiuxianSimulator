namespace Xiuxian.Core.Models
{
    public sealed class Fate
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Attributes AttributeModifiers { get; set; } = new Attributes();
        public double CultivationSpeedModifier { get; set; } = 1.0;
        public int LifespanModifier { get; set; } = 0;
        public bool IsHidden { get; set; }
    }
}
