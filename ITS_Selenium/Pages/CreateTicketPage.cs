using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Threading;

namespace ITS_Selenium.Pages
{
    public class CreateTicketPage
    {
        private readonly IWebDriver driver;

        public CreateTicketPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement TitleInput => driver.FindElement(By.Id("title"));
        public IWebElement DescriptionInput => driver.FindElement(By.Id("description"));

        public IWebElement StatusInput => driver.FindElement(By.Id("status"));

        public IWebElement PriorityInput => driver.FindElement(By.Id("priority"));
        public IWebElement CategoryInput => driver.FindElement(By.Id("category"));

        public IWebElement TeamNameInput => driver.FindElement(By.Id("teamName"));
        public IWebElement AssigneeInput => driver.FindElement(By.Id("assignee"));
        public IWebElement SubmitButton => driver.FindElement(By.Id("submitTicketBtn"));

        public void CreateTicket(string title, string description,string status, string priority, string category, string teamName,  string assignee)
        {
            Thread.Sleep(1000);
            TitleInput.SendKeys(title);
            DescriptionInput.SendKeys(description);

            new SelectElement(StatusInput).SelectByText(status);
            Thread.Sleep(500);
            new SelectElement(PriorityInput).SelectByText(priority);
            Thread.Sleep(500);
            new SelectElement(CategoryInput).SelectByText(category);
            Thread.Sleep(500);
            new SelectElement(TeamNameInput).SelectByText(teamName);
            Thread.Sleep(500);
            
            new SelectElement(AssigneeInput).SelectByText(assignee);
            Thread.Sleep(500);

            SubmitButton.Click();
            Thread.Sleep(3000);
        }
    }
}
