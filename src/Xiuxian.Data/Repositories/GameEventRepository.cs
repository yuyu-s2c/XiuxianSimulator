using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Xiuxian.Core.Models;
using Xiuxian.Data.Configuration;

namespace Xiuxian.Data.Repositories
{
    public interface IGameEventRepository
    {
        IReadOnlyList<GameEvent> GetAll();
    }

    public sealed class GameEventRepository : IGameEventRepository
    {
        private readonly IReadOnlyList<GameEvent> _events;

        public GameEventRepository(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var config = JsonConvert.DeserializeObject<EventConfiguration>(json)
                ?? new EventConfiguration();
            _events = config.Events.AsReadOnly();
        }

        public IReadOnlyList<GameEvent> GetAll() => _events;
    }
}
