using Microsoft.Playwright;
using NUnit.Framework;
using System.Text.Json;
using System.Threading.Tasks;

namespace PlaywrightMaju
{
    public class GetAPI
    {
        [Test]
        public async Task APITest_GetResponse()
        {
            using var playwright = await Playwright.CreateAsync();
            var request = await playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = "http://127.0.0.1:3000"
            });

            var response = await request.GetAsync("/users/1");
            Assert.That(response.Status, Is.EqualTo(200));

            using var json = JsonDocument.Parse(await response.TextAsync());
            Assert.That(json.RootElement.GetProperty("name").GetString(), Is.EqualTo("Ali"));

            await request.DisposeAsync();
        }
    }
}