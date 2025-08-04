using OpenQA.Selenium;
using System.Threading;

namespace ITS_Selenium.Pages
{
    public class DashboardPage
    {
        private readonly IWebDriver driver;

        public DashboardPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement CreateTicketButton => driver.FindElement(By.Id("createTicketBtn"));

        public void GoToCreateTicket()
        {
            Thread.Sleep(2000);
            CreateTicketButton.Click();
            Thread.Sleep(2000);
        }

        public void ViewAllTickets()
        {
            Thread.Sleep(2000);

            int ticketCount = driver.FindElements(By.Id("ticket-card")).Count;

            for (int i = 0; i < ticketCount; i++)
            {
                // Re-fetch the ticket cards every time (after navigation)
                var ticketCards = driver.FindElements(By.Id("ticket-card"));

                if (ticketCards.Count == 0)
                    throw new NoSuchElementException("No ticket cards found on the dashboard.");

                ticketCards[i].Click();
                Thread.Sleep(2000);

                // Optional: Validate that ticket details are shown
                if (!driver.PageSource.Contains("Ticket Details") && !driver.Url.Contains("ticket"))
                {
                    throw new NoSuchElementException("Ticket details not displayed.");
                }

                driver.Navigate().Back();
                Thread.Sleep(2000);
            }
        }

    }
}
