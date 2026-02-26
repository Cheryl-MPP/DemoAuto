using DemoAuto.PageObject.LoginPage;
using OpenQA.Selenium;


namespace DemoAuto.Test.LoginTest
{

    [TestFixture]
    public class LoginTest : BaseTest.BaseTest
    {
        public IWebDriver Driver { get; private set; }

        [Test]
        public void Redirecion()
        {
            var loginPage = new LoginPage(Driver);
            loginPage.GoTo();
        }
    }
}
