using System.IO;
using System.Text;
using Xiuxian.Data.Repositories;
using Xunit;

namespace Xiuxian.Tests.DataTests
{
    public class ConfigurationTests
    {
        [Fact]
        public void GameEventRepository_ShouldLoadEventsFromJson()
        {
            var path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, @"{
                ""events"": [
                    {
                        ""id"": ""test_event"",
                        ""title"": ""测试事件"",
                        ""description"": ""这是一个测试事件。"",
                        ""weight"": 5,
                        ""options"": [
                            {
                                ""text"": ""选项A"",
                                ""effects"": []
                            }
                        ]
                    }
                ]
            }", Encoding.UTF8);

                var repo = new GameEventRepository(path);
                Assert.Single(repo.GetAll());
                Assert.Equal("test_event", repo.GetAll()[0].Id);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
