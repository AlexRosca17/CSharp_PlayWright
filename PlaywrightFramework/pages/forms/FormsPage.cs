using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightFramework.pages.forms
{
    public class FormsPage : CommonPage
    {
        public FormsPage(IPage page) : base(page)
        {
        }

        public override async Task IsLoadedAsync()
        {
            await PageMethods.WaitForUrlContainsAsync("/forms");
        }
    }
}
