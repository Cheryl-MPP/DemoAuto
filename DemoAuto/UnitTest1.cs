using System;
using System.Text;
using NUnit.Framework;                        // Framework de testing NUnit
using OpenQA.Selenium;                       // WebDriver base
using OpenQA.Selenium.Chrome;                // Driver específico para el navegador Chrome


namespace DemoAuto
{

    [TestFixture]
    public class PruebaLogin
    {

        private IWebDriver driver; //WebDriver para controlar el navegador
        private string baseUrl; //= "https://practicetestautomation.com"; // URL base del sitio login

        private By tbxUsername = By.Id("username"); // Localizador del campo de usuario
        private By tbxPassword = By.XPath("//input[@id='password']"); // Localizador del campo de contraseña
        private By btnSubmit = By.CssSelector("#submit"); // Localizador del botón de envío


        [SetUp]
        public void SetupTest()
        {
            driver = new ChromeDriver();
            baseUrl = "https://practicetestautomation.com/practice-test-login/";
        }

        [TearDown]
        public void TearDownTest()
        {
            driver.Quit();
            driver.Dispose();
        }

        [Test]
        public void PruebaLoginTest()

        {
            //1: Navegar a la URL de login
            driver.Navigate().GoToUrl($"{baseUrl}/https://practicetestautomation.com/practice-test-login/");// Navega a la URL de login

            Assert.That(driver.FindElement(tbxUsername).Displayed, "No está");

            //2: Ingresar el nombre de usuario y contraseña
            driver.FindElement(tbxUsername).Click(); // Ingresa el nombre de usuario
            driver.FindElement(tbxUsername).Clear();
            driver.FindElement(tbxUsername).SendKeys("student");


            //3. Ingresar el nombre de usuario y contraseña

            driver.FindElement(tbxPassword).Clear(); // Limpia el campo de contraseña
            driver.FindElement(tbxPassword).SendKeys("Password123");//


            //4. enviar el formulario
            driver.FindElement(btnSubmit).Click();

            Thread.Sleep(5000); // Espera para que la página cargue completamente


            string expectedUrl = $"https://practicetestautomation.com/logged-in-successfully/"; // URL esperada después del login exitoso
            Assert.That(driver.Url.Equals(expectedUrl),"El login no fue exitoso"); 
          
        }


        
    }
}
