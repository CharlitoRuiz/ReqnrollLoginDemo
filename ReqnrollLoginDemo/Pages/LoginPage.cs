using Microsoft.Playwright;
using System.Threading.Tasks;

namespace ReqnrollLoginDemo.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        public async Task NavigateToAsync()
        {
            await _page.GotoAsync("https://the-internet.herokuapp.com/login");
        }

        public async Task LoginAsync(string username, string password)
        {
            await _page.FillAsync("#username", username);
            await _page.FillAsync("#password", password);
            await _page.ClickAsync("#login button");
        }

        public async Task<string> GetMessageAsync()
        {
            var text = await _page.InnerTextAsync("#flash");
            return text;
        }
    }
}
