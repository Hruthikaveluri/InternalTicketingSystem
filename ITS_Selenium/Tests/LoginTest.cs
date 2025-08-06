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
        //[TestMethod]
        //public void ValidLoginTest()
        //{
        //    driver.Navigate().GoToUrl("http://localhost:5175/");

        //    var loginPage = new LoginPage(driver);
        //    loginPage.Login("hruthika@gmail.com", "Hruthika@22");

        //    var dashboardPage = new DashboardPage(driver);
        //    dashboardPage.GoToCreateTicket();

        //    var createTicketPage = new CreateTicketPage(driver);
        //    createTicketPage.CreateTicket(
        //        "UI Bug1",
        //        "Dropdown not working",
        //        "Open",
        //        "Critical",
        //        "Feature",
        //        "Development",
        //        "Anitha"
        //    );

        //    Thread.Sleep(2000);
        //    driver.Navigate().GoToUrl("http://localhost:5175/dashboard");
        //    Thread.Sleep(2000);

        //    dashboardPage = new DashboardPage(driver);
        //    dashboardPage.ViewAllTickets();

        //    Assert.IsTrue(driver.Url.Contains("dashboard"));
        //}

        [TestMethod]
        public void ValidLoginTest()
        {
            driver.Navigate().GoToUrl("http://localhost:5175/");

            var loginPage = new LoginPage(driver);
            loginPage.Login("hruthika@gmail.com", "Hruthika@22");

            Assert.IsTrue(driver.Url.Contains("dashboard"), "Login failed or did not redirect to dashboard.");
        }

        [TestMethod]
        public void CreateTicket_Success_Test()
        {
            driver.Navigate().GoToUrl("http://localhost:5175/");

            var loginPage = new LoginPage(driver);
            loginPage.Login("hruthika@gmail.com", "Hruthika@22");

            var dashboardPage = new DashboardPage(driver);
            dashboardPage.GoToCreateTicket();

            var createTicketPage = new CreateTicketPage(driver);
            createTicketPage.CreateTicket(
                "Critical UI Bug",
                "Navbar not responsive",
                "Closed",
                "High",
                "Bug",
                "Devops",
                "Charan"
            );

            Thread.Sleep(1000);

            Assert.IsTrue(driver.PageSource.Contains("Ticket created successfully") || driver.Url.Contains("dashboard"));
        }

        [TestMethod]
        public void ViewTicketDetailsTest()
        {
            driver.Navigate().GoToUrl("http://localhost:5175/");

            var loginPage = new LoginPage(driver);
            loginPage.Login("hruthika@gmail.com", "Hruthika@22");

            Thread.Sleep(1000);

            var ticketCards = driver.FindElements(By.Id("ticket-card"));
            Assert.IsTrue(ticketCards.Count > 0, "No tickets found.");

            ticketCards[0].Click();
            Thread.Sleep(1000);

            Assert.IsTrue(driver.Url.Contains("ticket") || driver.PageSource.Contains("Ticket Details"));
        }


        [TestMethod]
        public void SearchTicketById_Exists_Test()
        {
            driver.Navigate().GoToUrl("http://localhost:5175/");

            var loginPage = new LoginPage(driver);
            loginPage.Login("hruthika@gmail.com", "Hruthika@22");

            Thread.Sleep(1000);

            var searchInput = driver.FindElement(By.Id("search-input")); // update ID if needed
            var searchButton = driver.FindElement(By.Id("search-button")); // update ID if needed

            searchInput.SendKeys("63"); // use an existing ticket ID
            searchButton.Click();

            Thread.Sleep(1500);

            Assert.IsTrue(driver.PageSource.Contains("Ticket Details") || driver.Url.Contains("ticket"));
        }


        //[TestMethod]
        //public void AddTicketTest()
        //{
        //    driver.Navigate().GoToUrl("http://localhost:5175/");

        //    var loginPage = new LoginPage(driver);
        //    loginPage.Login("hruthika@gmail.com", "Hruthika@22");

        //    var dashboardPage = new DashboardPage(driver);
        //    dashboardPage.GoToCreateTicket();

        //    var createTicketPage = new CreateTicketPage(driver);
        //    createTicketPage.CreateTicket(
        //        "UI Bug",
        //        "Dropdown not working on mobile.",
        //        "Open",
        //        "High",
        //        "Feature",
        //        "Development",
        //        "Anitha"
        //    );

        //    Assert.IsTrue(driver.PageSource.Contains("Ticket created successfully") || driver.Url.Contains("dashboard"));
        //}

        //[TestMethod]
        //public void ViewTicketDetailsTest()
        //{
        //    driver.Navigate().GoToUrl("http://localhost:5175/");

        //    var loginPage = new LoginPage(driver);
        //    loginPage.Login("hruthika@gmail.com", "Hruthika@22");

        //    var dashboardPage = new DashboardPage(driver);

        //    Thread.Sleep(3000); // Allow ticket cards to load

        //    var ticketCards = driver.FindElements(By.Id("ticket-card"));
        //    Assert.IsTrue(ticketCards.Count > 0, "No tickets found on the dashboard.");

        //    ticketCards[0].Click();
        //    Thread.Sleep(2000);

        //    Assert.IsTrue(driver.PageSource.Contains("Ticket Details") || driver.Url.Contains("ticket"));
        //}


        //[TestMethod]
        //public void DisplayUserTicketListTest()
        //{
        //    driver.Navigate().GoToUrl("http://localhost:5175/");

        //    var loginPage = new LoginPage(driver);
        //    loginPage.Login("hruthika@gmail.com", "Hruthika@22");

        //    var dashboardPage = new DashboardPage(driver);
        //    Thread.Sleep(2000);

        //    int ticketCount = driver.FindElements(By.Id("ticket-card")).Count;

        //    Assert.IsTrue(ticketCount > 0, "No tickets found for the logged-in user.");
        //}



    }
}
