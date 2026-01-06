using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace PageObjects
{
    public class LogInPage : BasePage
    {
        public LogInPage(IWebDriver driver) : base(driver){ }
        IWebElement txtEmail => driver.FindElement(By.XPath("//input[@name='login']"));
        IWebElement txtPassword => driver.FindElement(By.XPath("//input[@name='password']"));
        IWebElement btnLogIn => driver.FindElement(By.XPath("//input[contains(@class, 'btn')]"));
        IWebElement errorMessage => driver.FindElement(By.XPath("//em[@class= 'wa-error-msg']"));

        public void SetEmail(string email) => txtEmail.SendKeys(email);
        public void SetPassword(string password) => txtPassword.SendKeys(password);
        public void ClickLogIn() => btnLogIn.Click(); 
        public string GetErrorMessage() => errorMessage.Text;

    }
}
