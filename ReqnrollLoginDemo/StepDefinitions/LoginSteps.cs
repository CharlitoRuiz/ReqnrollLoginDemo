using NUnit.Framework;
using ReqnrollLoginDemo.Drivers;
using ReqnrollLoginDemo.Pages;

namespace ReqnrollLoginDemo.StepDefinitions
{
    [Binding]
    public class LoginSteps
    {
        private readonly PlaywrightDriver _driver;
        private LoginPage _loginPage;
        private string _message;

        public LoginSteps(PlaywrightDriver driver)
        {
            _driver = driver;
        }

        [Given(@"I am on the login page")]
        public async Task GivenIAmOnTheLoginPage()
        {
            _loginPage = new LoginPage(_driver.Page);
            await _loginPage.NavigateToAsync();
        }

        [When(@"I login with username ""(.*)"" and password ""(.*)""")]
        public async Task WhenILoginWithUsernameAndPassword(string username, string password)
        {
            await _loginPage.LoginAsync(username, password);
            _message = await _loginPage.GetMessageAsync();
        }

        [Then(@"I should see ""(.*)""")]
        public void ThenIShouldSee(string expectedMessage)
        {
            Assert.That(_message, Does.Contain(expectedMessage));
        }
    }
}
