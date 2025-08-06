using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace ITS_Selenium.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private WebDriverWait wait;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public IWebElement EmailInput => driver.FindElement(By.Id("email"));
        public IWebElement PasswordInput => driver.FindElement(By.Id("password"));
        public IWebElement LoginButton => driver.FindElement(By.Id("loginButton"));

        public void Login(string email, string password)
        {
            Thread.Sleep(1000); // Wait before interacting
            EmailInput.SendKeys(email);

            Thread.Sleep(1000); // Observe typing
            PasswordInput.SendKeys(password);

            Thread.Sleep(1000); // Observe input completion
            LoginButton.Click();
            IAlert alert = wait.Until(ExpectedConditions.AlertIsPresent());
            alert.Accept();

            Thread.Sleep(2000); // Wait to observe navigation after click
        }
    }
}
