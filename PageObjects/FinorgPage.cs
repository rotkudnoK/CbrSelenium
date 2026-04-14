using OpenQA.Selenium;

namespace CBRSelenium.PageObjects
{
    public class FinorgPage : CBRBasePage
    {
        public FinorgPage(IWebDriver driver) : base(driver) { }

        IWebElement SearchInput => driver.FindElement(By.XPath("//input[@id='SearchPrase']"));
        IWebElement SearchButton => driver.FindElement(By.XPath("//button[@id='searchBtn']"));
        IWebElement ResultsTable => driver.FindElement(By.XPath("//table[@id='resultTable']"));

        public int ResultsCount => ResultsTable.FindElements(By.XPath("./tbody/tr")).Count;
        
        public void InputSearchText(string input) => SearchInput.SendKeys(input);
        public void PressSearchButton() => SearchButton.Click();
        public string GetFirstResultText() => ResultsTable.FindElement(By.XPath("./tbody/tr[1]")).Text;
    }
}
