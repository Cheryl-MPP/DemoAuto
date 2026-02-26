using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace DemoAuto.Genericos.DriverConfig
{
    public class ChromeFactory
    {
        public static IWebDriver CreateDriver(ChromeOptions options)
        {
            return new ChromeDriver(options); // Crea y devuelve una instancia de ChromeDriver con las opciones configuradas
        }
    }
}
