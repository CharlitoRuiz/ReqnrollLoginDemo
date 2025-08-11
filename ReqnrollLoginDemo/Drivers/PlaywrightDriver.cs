using Microsoft.Playwright;
using System.Threading.Tasks;

namespace ReqnrollLoginDemo.Drivers
{
    public class PlaywrightDriver : IAsyncDisposable
    {
        public IBrowser Browser { get; private set; }
        public IPage Page { get; private set; }

        public async Task InitializeAsync()
        {
            var playwright = await Playwright.CreateAsync();

            Browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });

            var context = await Browser.NewContextAsync();
            Page = await context.NewPageAsync();
        }

        public async ValueTask DisposeAsync()
        {
            if (Browser != null)
                await Browser.CloseAsync();
        }
    }
}