using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Xiuxian.Core.Models;
using Xiuxian.Data.Configuration;

namespace Xiuxian.Data.Repositories
{
    public interface IOutcomeRepository
    {
        IReadOnlyList<Outcome> GetAll();
    }

    public sealed class OutcomeRepository : IOutcomeRepository
    {
        private readonly IReadOnlyList<Outcome> _outcomes;

        public OutcomeRepository(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var config = JsonConvert.DeserializeObject<OutcomeConfiguration>(json)
                ?? new OutcomeConfiguration();
            _outcomes = config.Outcomes.AsReadOnly();
        }

        public IReadOnlyList<Outcome> GetAll() => _outcomes;
    }
}
