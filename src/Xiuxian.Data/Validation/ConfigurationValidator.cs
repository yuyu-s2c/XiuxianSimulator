using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Data.Validation
{
    public static class ConfigurationValidator
    {
        public static List<string> Validate(IReadOnlyList<GameEvent> events)
        {
            var errors = new List<string>();
            var ids = new HashSet<string>();
            foreach (var e in events)
            {
                if (string.IsNullOrWhiteSpace(e.Id))
                    errors.Add("Event has empty Id.");
                else if (!ids.Add(e.Id))
                    errors.Add($"Duplicate event Id: {e.Id}");

                if (string.IsNullOrWhiteSpace(e.Title))
                    errors.Add($"Event {e.Id} has empty Title.");

                if (e.Options == null || e.Options.Count == 0)
                    errors.Add($"Event {e.Id} has no options.");
            }
            return errors;
        }
    }
}
