using System;
using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;

namespace Xiuxian.Data.Validation
{
    public static class ConfigurationValidator
    {
        public static List<string> Validate(IReadOnlyList<GameEvent> events)
        {
            return ValidateEvents(events);
        }

        public static List<string> ValidateAll(
            IReadOnlyList<GameEvent> events,
            IReadOnlyList<Realm> realms,
            IReadOnlyList<Fate> fates,
            IReadOnlyList<Outcome> outcomes)
        {
            var errors = new List<string>();
            errors.AddRange(ValidateEvents(events));
            errors.AddRange(ValidateRealms(realms));
            errors.AddRange(ValidateFates(fates));
            errors.AddRange(ValidateOutcomes(outcomes));
            return errors;
        }

        private static List<string> ValidateEvents(IReadOnlyList<GameEvent> events)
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

        private static List<string> ValidateRealms(IReadOnlyList<Realm> realms)
        {
            var errors = new List<string>();
            var types = new HashSet<RealmType>();
            foreach (var realm in realms)
            {
                if (!types.Add(realm.Type))
                    errors.Add($"Duplicate realm Type: {realm.Type}.");
            }

            var expectedValues = (RealmType[])Enum.GetValues(typeof(RealmType));
            for (int i = 0; i < expectedValues.Length; i++)
            {
                if (!types.Contains(expectedValues[i]))
                    errors.Add($"Missing realm Type: {expectedValues[i]}.");
            }

            return errors;
        }

        private static List<string> ValidateFates(IReadOnlyList<Fate> fates)
        {
            var errors = new List<string>();
            var ids = new HashSet<string>();
            foreach (var fate in fates)
            {
                if (string.IsNullOrWhiteSpace(fate.Id))
                    errors.Add("Fate has empty Id.");
                else if (!ids.Add(fate.Id))
                    errors.Add($"Duplicate fate Id: {fate.Id}");

                if (string.IsNullOrWhiteSpace(fate.Name))
                    errors.Add($"Fate {fate.Id} has empty Name.");
            }
            return errors;
        }

        private static List<string> ValidateOutcomes(IReadOnlyList<Outcome> outcomes)
        {
            var errors = new List<string>();
            var ids = new HashSet<string>();
            foreach (var outcome in outcomes)
            {
                if (string.IsNullOrWhiteSpace(outcome.Id))
                    errors.Add("Outcome has empty Id.");
                else if (!ids.Add(outcome.Id))
                    errors.Add($"Duplicate outcome Id: {outcome.Id}");

                if (string.IsNullOrWhiteSpace(outcome.Title))
                    errors.Add($"Outcome {outcome.Id} has empty Title.");
            }
            return errors;
        }
    }
}
