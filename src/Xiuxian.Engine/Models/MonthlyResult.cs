using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Models
{
    public sealed class MonthlyResult
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public GameEvent? Event { get; set; }
        public EventOption? SelectedOption { get; set; }
        public List<AppliedEffect> AppliedEffects { get; set; } = new List<AppliedEffect>();
        public List<string> LogEntries { get; set; } = new List<string>();
    }
}
