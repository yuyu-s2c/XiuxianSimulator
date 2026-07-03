using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Models
{
    public sealed class GameState
    {
        public PlayerState Player { get; set; } = new PlayerState();
        public bool IsGameOver { get; set; }
        public Outcome? CurrentOutcome { get; set; }
        public MonthlyResult? LastMonthlyResult { get; set; }
    }
}
