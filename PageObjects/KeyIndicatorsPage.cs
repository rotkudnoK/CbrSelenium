using OpenQA.Selenium;

namespace CBRSelenium.PageObjects
{
    public class KeyIndicatorsPage : CBRBasePage
    {
        public KeyIndicatorsPage(IWebDriver driver) : base(driver) { }

        IWebElement KeyIndicators => driver.FindElement(By.XPath("//div[contains(@class,'key-indicators_intro')]"));
        IWebElement KeyRateBlock => KeyIndicators.FindElement(By.XPath("./div[descendant::*[text()='Ключевая ставка']]"));
        IWebElement InflationBlock => KeyIndicators.FindElement(By.XPath("./div[descendant::*[text()='Инфляция']]"));

        public bool KeyRateBlockDisplayed => KeyRateBlock.Displayed;
        public bool InflationBlockDisplayed => InflationBlock.Displayed;
    }
}
