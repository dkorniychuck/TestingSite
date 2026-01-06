using PageObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests
{
    public class LogInTest : BaseTest
    {
        [Test]
        public void LoginWithwrongEmailAndPassword()
        {
            InitPage initPage = new InitPage(driver);
            LogInPage logInPage = initPage.header.ClickLogIn();

            logInPage.SetEmail("rwrgrr");
            logInPage.SetPassword("password");
            Thread.Sleep(2000);
            logInPage.ClickLogIn();

            Thread.Sleep(5000);
            var actualErrorMessage = logInPage.GetErrorMessage();

            string expectedErrorMessage = "Неправильне імʼя користувача або пароль.";


            Assert.That(actualErrorMessage, Is.EqualTo(expectedErrorMessage));

        }
    }
}
