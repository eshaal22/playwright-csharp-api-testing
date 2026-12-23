using Microsoft.Playwright;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace PlaywrightMaju
{
    public record UserItem(string id, string name, string role);

    public class PostAPI
    {
        [Test]
        public async Task APITest_PostResponse()
        {
            using var playwright = await Playwright.CreateAsync();
            var request = await playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = "http://127.0.0.1:3000"
            });

            var existingResponse = await request.GetAsync("/users");
            Assert.That(existingResponse.Status, Is.EqualTo(200));

            using var existingJson = JsonDocument.Parse(await existingResponse.TextAsync());
            var existingNames = new HashSet<string>(
                existingJson.RootElement.EnumerateArray()
                    .Select(u => u.GetProperty("name").GetString() ?? "")
            );

            var usersToAdd = new[]
            {
                new UserItem("3", "Hira", "Analyst"),
                new UserItem("4", "Zain", "QA"),
                new UserItem("5", "Maha", "Developer"),
                new UserItem("6", "Bilal", "Tester"),
                new UserItem("7", "Ayesha", "Analyst"),
                new UserItem("8", "Omar", "QA")
            };

            foreach (var user in usersToAdd)
            {
                if (existingNames.Contains(user.name))
                    continue;

                var postRes = await request.PostAsync("/users", new() { DataObject = user });
                Assert.That(postRes.Status, Is.EqualTo(201).Or.EqualTo(200));
                existingNames.Add(user.name);
            }

            await request.DisposeAsync();
        }
    }
}