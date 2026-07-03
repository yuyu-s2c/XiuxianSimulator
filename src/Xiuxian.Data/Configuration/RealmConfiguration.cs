using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Data.Configuration
{
    public sealed class RealmConfiguration
    {
        public List<Realm> Realms { get; set; } = new List<Realm>();
    }
}
