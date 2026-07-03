using System;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Services
{
    public sealed class RandomService : IRandomService
    {
        private readonly Random _random;

        public RandomService(int? seed = null)
        {
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public int Next(int minValue, int maxValue) => _random.Next(minValue, maxValue);

        public int Next(int maxValue) => _random.Next(maxValue);

        public double NextDouble() => _random.NextDouble();
    }
}
