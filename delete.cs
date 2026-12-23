using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace PlaywrightMaju
{
    public class delete
    {
        [Test]
        public async Task APITest_DeleteUser()
        {
            using var playwright = await Playwright.CreateAsync();
            var request = await playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = "http://127.0.0.1:3000"
            });

            // Remove user 2
            var res = await request.DeleteAsync("/users/2");

            Assert.That(res.Status, Is.EqualTo(200).Or.EqualTo(204));
            await request.DisposeAsync();
        }
    }
}