using Microsoft.Playwright;
using PlaywrightFramework.helpMethods;
using PlaywrightFramework.loadableComponent;
using System.Threading.Tasks;

namespace PlaywrightFramework.pages
{
    public class BasePage : CustomLoadableComponent
    {
        public IPage Page { get; set; }
        public PageMethods PageMethods { get; private set; }
        public ElementMethods ElementMethods { get; private set; }
        public AlertMethods AlertMethods { get; private set; }
        public FrameMethods FrameMethods { get; private set; }
        public WindowMethods WindowMethods { get; private set; }

        public BasePage(IPage page)
        {
            Page = page;
            PageMethods = new PageMethods(page);
            ElementMethods = new ElementMethods(page);
            AlertMethods = new AlertMethods(page);
            FrameMethods = new FrameMethods(page);
            WindowMethods = new WindowMethods(page);
        }

        public override Task LoadAsync()
        {
            throw new System.NotImplementedException();
        }

        public override Task IsLoadedAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
