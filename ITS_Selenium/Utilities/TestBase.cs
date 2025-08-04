using ITS_Selenium.Drivers;
using ITS_Selenium.Drivers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace ITS_Selenium.Utilities
{
    public class TestBase
    {
        protected IWebDriver driver;

        [TestInitialize]
        public void Setup()
        {
            driver = WebDriverFactory.CreateDriver();
        }

        [TestCleanup]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
