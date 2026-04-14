using OpenQA.Selenium;

namespace CBRSelenium.PageObjects
{
    public class CBRBasePage
    {
        protected readonly IWebDriver driver;
        public CBRBasePage(IWebDriver driver) => this.driver = driver;

        IWebElement HeaderInner => driver.FindElement(By.XPath("//div[@class='header_inner']"));
        IWebElement HeaderLogo => HeaderInner.FindElement(By.XPath(".//a[@class='header_logo']"));
        IWebElement HeaderSideMenuOpenButton => HeaderInner.FindElement(By.XPath(".//div[contains(@class,'header_menu')]"));
        IWebElement HeaderSideMenuWrap => driver.FindElement(By.XPath("//div[contains(@class,'menu_wrap') and contains(@class,'show')]"));
        IWebElement HeaderSideMenuCloseButton => HeaderSideMenuWrap.FindElement(By.XPath(".//div[contains(@class,'menu_close')]"));
        IWebElement HeaderSideMenu => HeaderSideMenuWrap.FindElement(By.XPath(".//div[@data-tabs]"));
        IWebElement HeaderSideMenuQuickTabs => HeaderSideMenu.FindElement(By.XPath(".//div[@class='menu_quick_tabs']"));
        IWebElement DocumentsTab => HeaderSideMenuQuickTabs.FindElement(By.XPath("./a[@id='menu_tab_Documents']"));
        IWebElement DocumentsTabContent => HeaderSideMenu.FindElement(By.XPath(".//div[@id='menu_content_Documents']"));
        IWebElement KeyIndicatorsTabItem => DocumentsTabContent.FindElement(By.XPath(".//a[text()='Ключевые показатели']"));

        public void NavigateToKeyIndicatorsPage()
        {
            HeaderSideMenuOpenButton.Click();
            DocumentsTab.Click();
            KeyIndicatorsTabItem.Click();
        }

        public void GoToMainPage() => HeaderLogo.Click();
    }
}
