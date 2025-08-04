using ITS_Selenium.Pages;
using ITS_Selenium.Utilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System.Threading;

namespace ITS_Selenium.Tests
{
    [TestClass]
    public class LoginTest : TestBase
    {
        [TestMethod]
        public void ValidLoginTest()
        {
            driver.Navigate().GoToUrl("http://localhost:5175/");

            var loginPage = new LoginPage(driver);
            loginPage.Login("hruthika@gmail.com", "Hruthika@22");

            var dashboardPage = new DashboardPage(driver);
            dashboardPage.GoToCreateTicket();

            var createTicketPage = new CreateTicketPage(driver);
            createTicketPage.CreateTicket(
                "UI Bug",
                "Dropdown not working on mobile.",
                "Open",
                "High",
                "Feature",
                "Development",
                "Anitha"
            );

            Thread.Sleep(2000);
            driver.Navigate().GoToUrl("http://localhost:5175/dashboard");
            Thread.Sleep(2000);

            dashboardPage = new DashboardPage(driver);
            dashboardPage.ViewAllTickets();

            Assert.IsTrue(driver.Url.Contains("dashboard"));
        }
    }
}
