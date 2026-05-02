using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightFramework.pages
{
    public class HomePage : CommonPage
    {
        public HomePage(IPage page) : base(page)
        {
        }

        public override async Task IsLoadedAsync()
        {
            await PageMethods.WaitForUrlContainsAsync("demoqa.com");
        }
    }
}
