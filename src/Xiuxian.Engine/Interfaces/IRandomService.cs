namespace Xiuxian.Engine.Interfaces
{
    public interface IRandomService
    {
        int Next(int minValue, int maxValue);
        int Next(int maxValue);
        double NextDouble();
    }
}
