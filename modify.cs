using Microsoft.Playwright;
using NUnit.Framework;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace PlaywrightMaju
{
    public class modify
    {
        [Test]
        public async Task APITest_ModifyName()
        {
            using var playwright = await Playwright.CreateAsync();
            var request = await playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = "http://127.0.0.1:3000"
            });

            var res = await request.GetAsync("/users");
            using var doc = JsonDocument.Parse(await res.TextAsync());
            var users = doc.RootElement.EnumerateArray().ToList();

            var hiraId = users.First(u => u.GetProperty("name").GetString() == "Hira")
                              .GetProperty("id").GetString();

            var patchRes = await request.PatchAsync($"/users/{hiraId}", new()
            {
                DataObject = new { name = "Hira Khan" }
            });
            Assert.That(patchRes.Status, Is.EqualTo(200));

            await request.DisposeAsync();
        }
    }
}