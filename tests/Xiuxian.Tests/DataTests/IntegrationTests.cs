using System.IO;
using System.Linq;
using Xiuxian.Data.Repositories;
using Xunit;

namespace Xiuxian.Tests.DataTests
{
    public class IntegrationTests
    {
        [Fact]
        public void LoadAllJsonData_ShouldSucceed()
        {
            var baseDir = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", "..", "..", "src", "Xiuxian.WPF", "Data"));
            var realms = new RealmRepository(Path.Combine(baseDir, "realms.json")).GetAll();
            var fates = new FateRepository(Path.Combine(baseDir, "fates.json")).GetAll();
            var events = new GameEventRepository(Path.Combine(baseDir, "events.json")).GetAll();
            var outcomes = new OutcomeRepository(Path.Combine(baseDir, "outcomes.json")).GetAll();

            Assert.Equal(7, realms.Count);
            Assert.True(fates.Count >= 3);
            Assert.True(events.Count >= 3);
            Assert.True(outcomes.Count >= 1);
        }
    }
}
