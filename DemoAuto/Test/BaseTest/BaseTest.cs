using DemoAuto.Genericos.DriverConfig;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace DemoAuto.Test.BaseTest
{
    public abstract class BaseTest
    {

        protected IWebDriver Driver;
        public BaseTest() { }

        [SetUp]
        public void SetUp()
        {

            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            Driver = ChromeFactory.CreateDriver(options);

        }

        [TearDown]
        public void TearDownTest()
        {
            try
            {
                Driver.Dispose();

            }
            catch (Exception ex)
            {

            }

        }
    }
}
