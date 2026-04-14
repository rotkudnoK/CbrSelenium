using OpenQA.Selenium;
using System.Globalization;

namespace CBRSelenium.PageObjects
{
    public class CurrencyRatesPage
    {
        readonly IWebDriver driver;
        public CurrencyRatesPage(IWebDriver driver) => this.driver = driver;

        IWebElement RatesTable => driver.FindElement(By.XPath("//table[@class='data']"));
        IWebElement DatepickerButton => driver.FindElement(By.XPath("//button[@class='datepicker-filter_button']"));
        IWebElement Datepicker => driver.FindElement(By.XPath("//div[@class='datepicker-filter_body']"));
        IWebElement DatepickerTableBody => Datepicker.FindElement(By.XPath(".//table/tbody"));
        IWebElement DatepickerPrevMonthButton => Datepicker.FindElement(By.XPath(".//a[@data-handler='prev']"));

        public bool RatesTableDisplayed => RatesTable.Displayed;
        public bool RatesTableEmpty => RatesTable.FindElements(By.XPath(".//tr")).Count <= 1; // Первая строка это заголовок

        public float GetCurrencyRate(string currencyCode)
        {
            var rateText = RatesTable.FindElement(By.XPath($".//tr[descendant::td[text()='{currencyCode}']]/td[5]")).Text;
            return float.Parse(rateText, new CultureInfo("ru-RU"));
        }

        public string GetRatesDate() => DatepickerButton.Text;

        public void SetRatesDateToYesterday()
        {
            DatepickerButton.Click();

            var today = DatepickerTableBody.FindElement(By.XPath(".//td[contains(@class,'ui-datepicker-today')]"));
            var prevDay = today.FindElements(By.XPath("./preceding-sibling::td[1]"));
            if (!prevDay.Any())
            {
                prevDay = today.FindElements(By.XPath("./../preceding-sibling::tr[1]/td[last()]"));
            }
            if (!prevDay.Any())
            {
                DatepickerPrevMonthButton.Click();
                prevDay = DatepickerTableBody.FindElements(By.XPath("./tr[last()]/td[@data-handler][last()]"));
            }
            if (!prevDay.Any())
            {
                throw new Exception("Не удалось найти вчерашний день в элементе выбора даты");
            }
            prevDay.Single().Click();
        }
    }
}
