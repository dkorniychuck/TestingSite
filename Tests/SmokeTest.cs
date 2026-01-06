using PageObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests
{
    public class SmokeTest : BaseTest
    {
        [Test]
        public void verifyHeaders()
        {
            InitPage initPage = new InitPage(driver);
            var contPage = initPage.header.ClickContacts();
            Assert.That("Контакти", Is.EqualTo(contPage.GetHeaderText()), "Header of Contacts page is wrong");
        }
    }
}
