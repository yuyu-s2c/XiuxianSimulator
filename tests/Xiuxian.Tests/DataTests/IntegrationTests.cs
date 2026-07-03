using System.IO;
using Xiuxian.Data.Repositories;
using Xunit;

namespace Xiuxian.Tests.DataTests
{
    public class IntegrationTests
    {
        [Fact]
        public void LoadAllJsonData_ShouldSucceed()
        {
            var baseDir = FindDataDirectory();
            var realms = new RealmRepository(Path.Combine(baseDir, "realms.json")).GetAll();
            var fates = new FateRepository(Path.Combine(baseDir, "fates.json")).GetAll();
            var events = new GameEventRepository(Path.Combine(baseDir, "events.json")).GetAll();
            var outcomes = new OutcomeRepository(Path.Combine(baseDir, "outcomes.json")).GetAll();

            Assert.Equal(7, realms.Count);
            Assert.True(fates.Count >= 3);
            Assert.True(events.Count >= 3);
            Assert.True(outcomes.Count >= 1);
        }

        private static string FindDataDirectory()
        {
            var current = Directory.GetCurrentDirectory();
            while (!string.IsNullOrEmpty(current))
            {
                var candidate = Path.Combine(current, "src", "Xiuxian.WPF", "Data");
                if (Directory.Exists(candidate))
                    return candidate;

                var parent = Directory.GetParent(current);
                if (parent == null)
                    break;
                current = parent.FullName;
            }
            throw new DirectoryNotFoundException("Could not locate Xiuxian.WPF data directory.");
        }
    }
}
