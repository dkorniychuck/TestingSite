using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace PageObjects
{
    public class HeaderSection : BasePage
    {
        public HeaderSection(IWebDriver driver) : base(driver) {}
        private IWebElement btnLogin => driver.FindElement(By.XPath("//a[@href=\"/login/\"]"));
        private IWebElement btnContacts => driver.FindElement(By.XPath("//ul[contains(@class, 'site')]//li//a[@href='/contacts/']"));
        private IWebElement btnDelivery => driver.FindElement(By.XPath("//ul[contains(@class, 'site')]//li//a[@href='/payment-and-delivery/']"));
        private IWebElement btnWarranty => driver.FindElement(By.XPath("//ul[contains(@class, 'site')]//li//a[@href='/warranty-and-service/']"));
        private IWebElement btnCertificates => driver.FindElement(By.XPath("//ul[contains(@class, 'site')]//li//a[@href='/certificates/']"));
        private IWebElement btnPcBuilding => driver.FindElement(By.XPath("//ul[contains(@class, 'site')]//li//a[@href='/pc-building/']"));
        private IWebElement btnPromotion => driver.FindElement(By.XPath("//ul[contains(@class, 'site')]//li//a[@href='/category/c96871/']"));
        
        public LogInPage ClickLogIn() 
        {
            btnLogin.Click();
            return new LogInPage(driver);
        }

        public ContactsPage ClickContacts()
        {
            btnContacts.Click();
            return new ContactsPage(driver);
        }
    }
}
