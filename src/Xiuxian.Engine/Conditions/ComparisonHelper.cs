using System;

namespace Xiuxian.Engine.Conditions
{
    internal static class ComparisonHelper
    {
        public static bool Compare<T>(T current, string op, T value) where T : IComparable<T>
        {
            return op switch
            {
                ">=" => current.CompareTo(value) >= 0,
                ">" => current.CompareTo(value) > 0,
                "<=" => current.CompareTo(value) <= 0,
                "<" => current.CompareTo(value) < 0,
                "==" => current.CompareTo(value) == 0,
                "!=" => current.CompareTo(value) != 0,
                _ => false
            };
        }
    }
}
