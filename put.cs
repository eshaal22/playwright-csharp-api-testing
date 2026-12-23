using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightMaju
{
    public class put
    {
        [Test]
        public async Task APITest_PutUser()
        {
            using var playwright = await Playwright.CreateAsync();
            var request = await playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = "http://127.0.0.1:3000"
            });

            // Replace ALL fields of user 1
            var res = await request.PutAsync("/users/1", new()
            {
                DataObject = new { id = "1", name = "Ali Updated", role = "Senior Tester" }
            });

            Assert.That(res.Status, Is.EqualTo(200));
            await request.DisposeAsync();
        }
    }
}