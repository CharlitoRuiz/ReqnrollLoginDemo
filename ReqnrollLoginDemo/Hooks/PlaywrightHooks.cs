using ReqnrollLoginDemo.Drivers;

namespace ReqnrollLoginDemo.Hooks
{
    [Binding]
    public class PlaywrightHooks
    {
        private readonly PlaywrightDriver _driver;

        public PlaywrightHooks(PlaywrightDriver driver)
        {
            _driver = driver;
        }

        [BeforeScenario]
        public async Task BeforeScenario()
        {
            await _driver.InitializeAsync();
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            await _driver.DisposeAsync();
        }
    }
}
