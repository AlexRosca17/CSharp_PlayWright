using Microsoft.Playwright;
using PlaywrightFramework.elementsPage;
using PlaywrightFramework.loggerUtility;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlaywrightFramework.pages
{
    public class CommonPage : BasePage
    {
        public CommonPage(IPage page) : base(page)
        {
        }

        public async Task EnterSpecificMenu(string menuName)
        {
            await EnterSpecificMenuSubMenu(HomePageElements.MENU_OPTIONS_LIST, menuName);
        }

        public async Task EnterSpecificSubMenu(string subMenuName)
        {
            await EnterSpecificMenuSubMenu(CommonPageElements.SUBMENU_OPTIONS_LIST, subMenuName);
        }

        private async Task EnterSpecificMenuSubMenu(string locator, string text)
        {
            List<ILocator> MenuOptionsList = await ElementMethods.GetListOfElements(locator);

            foreach (var menuOption in MenuOptionsList)
            {
                if (await menuOption.TextContentAsync() == (text))
                {
                    await ElementMethods.ClickElement(menuOption);
                    await LoggerUtility.Info($"The user clicks on {text} element");
                    break;
                }
            }
        }
    }
}
