using OpenQA.Selenium;

namespace DemoAuto.PageObject.LoginPage
{
    public class LoginPage : BasePage.BasePage
    {
        private readonly string loginURL = "https://practicetestautomation.com/practice-test-login/";


        private By tbxUsername = By.Id("username"); // Localizador del campo de usuario
        private By tbxPassword = By.XPath("//input[@id='password']"); // Localizador del campo de contraseña
        private By btnSubmit = By.CssSelector("#submit"); // Localizador del botón de envío
        public LoginPage(IWebDriver driver) : base(driver) { }

        public void GoTo()
        {
            _driver.Navigate().GoToUrl(loginURL); // Navega a la pagina de login

        }

        public void EnterUsername(string username)
        {
            _driver.FindElement(tbxUsername).SendKeys(username);
        }
    }
}
