using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Xiuxian.Core.Models;
using Xiuxian.Data.Configuration;

namespace Xiuxian.Data.Repositories
{
    public interface IRealmRepository
    {
        IReadOnlyList<Realm> GetAll();
    }

    public sealed class RealmRepository : IRealmRepository
    {
        private readonly IReadOnlyList<Realm> _realms;

        public RealmRepository(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var config = JsonConvert.DeserializeObject<RealmConfiguration>(json)
                ?? new RealmConfiguration();
            _realms = config.Realms.AsReadOnly();
        }

        public IReadOnlyList<Realm> GetAll() => _realms;
    }
}
