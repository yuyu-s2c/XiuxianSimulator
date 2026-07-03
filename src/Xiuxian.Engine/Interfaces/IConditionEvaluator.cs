using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IConditionEvaluator
    {
        string ConditionType { get; }
        bool Evaluate(PlayerState state, ConditionDefinition condition);
    }
}
