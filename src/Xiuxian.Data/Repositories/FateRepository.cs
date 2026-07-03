using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Xiuxian.Core.Models;
using Xiuxian.Data.Configuration;

namespace Xiuxian.Data.Repositories
{
    public interface IFateRepository
    {
        IReadOnlyList<Fate> GetAll();
    }

    public sealed class FateRepository : IFateRepository
    {
        private readonly IReadOnlyList<Fate> _fates;

        public FateRepository(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var config = JsonConvert.DeserializeObject<FateConfiguration>(json)
                ?? new FateConfiguration();
            _fates = config.Fates.AsReadOnly();
        }

        public IReadOnlyList<Fate> GetAll() => _fates;
    }
}
