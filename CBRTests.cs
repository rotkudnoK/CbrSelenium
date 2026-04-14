using CBRSelenium.PageObjects;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CBRSelenium
{
    public class CBRTests : IDisposable
    {
        readonly IWebDriver driver = new ChromeDriver();

        [Fact]
        public void CurrencyRatesPageTest()
        {
            ExecuteTest("CurrencyRatesPageTest", () =>
            {
                CurrencyRatesPage currencyRatesPage = new(driver);
            
                driver.Navigate().GoToUrl("https://www.cbr.ru/currency_base/daily/");

                Assert.True(currencyRatesPage.RatesTableDisplayed);
                Assert.False(currencyRatesPage.RatesTableEmpty);

                var usdRate = currencyRatesPage.GetCurrencyRate("USD");
                var eurRate = currencyRatesPage.GetCurrencyRate("EUR");
                var ratesDate = currencyRatesPage.GetRatesDate();

                Assert.True(usdRate > 0);
                Assert.True(eurRate > 0);
                Assert.NotEmpty(ratesDate);
            });
        }

        [Fact]
        public void CBRNavigationTest()
        {
            ExecuteTest("CBRNavigationTest", () =>
            {
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(1);
                KeyIndicatorsPage keyIndicatorsPage = new(driver);

                driver.Navigate().GoToUrl("https://www.cbr.ru");
                keyIndicatorsPage.NavigateToKeyIndicatorsPage();

                Assert.True(keyIndicatorsPage.KeyRateBlockDisplayed);
                Assert.True(keyIndicatorsPage.InflationBlockDisplayed);

                keyIndicatorsPage.GoToMainPage();
            });
        }

        [Fact]
        public void FinorgSearchTest()
        {
            ExecuteTest("FinorgSearchTest", () =>
            {
                FinorgPage finorgPage = new(driver);

                driver.Navigate().GoToUrl("https://www.cbr.ru/finorg/");
                finorgPage.InputSearchText("Сбербанк");
                finorgPage.PressSearchButton();

                Assert.True(finorgPage.ResultsCount > 0);

                var firstResultText = finorgPage.GetFirstResultText();
                Assert.NotEmpty(firstResultText);
            });
        }

        [Fact]
        public void ChangeCurrencyRatesDateTest()
        {
            ExecuteTest("ChangeCurrencyRatesDateTest", () =>
            {
                CurrencyRatesPage currencyRatesPage = new(driver);

                driver.Navigate().GoToUrl("https://www.cbr.ru/currency_base/daily/");
            
                var ratesDate = currencyRatesPage.GetRatesDate();
                var usdRate = currencyRatesPage.GetCurrencyRate("USD");
            
                currencyRatesPage.SetRatesDateToYesterday();

                var ydRatesDate = currencyRatesPage.GetRatesDate();
                var ydUsdRate = currencyRatesPage.GetCurrencyRate("USD");

                Assert.NotEqual(ratesDate, ydRatesDate);
            });
        }

        void TakeScreenshot(IWebDriver driver, string testName)
        {
            var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            string folderPath = "./Screenshots";

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            screenshot.SaveAsFile(Path.Combine(folderPath, $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png"));
        }

        void ExecuteTest(string name, Action testLogic)
        {
            try
            {
                testLogic();
            }
            catch (Exception)
            {
                TakeScreenshot(driver, name);
                throw;
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}