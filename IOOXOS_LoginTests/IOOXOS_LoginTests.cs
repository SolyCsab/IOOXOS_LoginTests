using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace IOOXOS_LoginTests
{
    [TestClass]
    public class LoginTests
    {
        private IWebDriver driver = null!;
        private WebDriverWait wait = null!;

        // Login adatok
        private string username = "tomsmith";
        private string password = "SuperSecretPassword!";

        [TestInitialize]
        public void Setup()
        {
            driver = new ChromeDriver();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/login");
        }

        [TestCleanup]
        public void Cleanup()
        {
            driver.Quit();
        }

        [TestMethod]
        public void Login_WithValidData_ShouldLoginSuccessfully()
        {
            var usernameInput = driver.FindElement(By.Id("username"));
            usernameInput.SendKeys(username);

 
            var passwordInput = driver.FindElement(By.Name("password"));
            passwordInput.SendKeys(password);

            var loginButton = driver.FindElement(By.XPath("//button[@type='submit']"));
            loginButton.Click();

            var successMessage = wait.Until(driver =>
                driver.FindElement(By.ClassName("flash")));
            Assert.IsTrue(successMessage.Text.Contains("You logged into a secure area!"));
        }

        // Hibás jelszó tesztelése
        [TestMethod]
        public void Login_WithWrongPassword_ShouldShowError()
        {
            driver.FindElement(By.Id("username")).SendKeys(username);
            driver.FindElement(By.Name("password")).SendKeys("Alamafa123");
            driver.FindElement(By.XPath("//button[@type='submit']")).Click();

            var errorMessage = wait.Until(driver =>
                driver.FindElement(By.ClassName("flash")));
            Assert.IsTrue(errorMessage.Text.Contains("Your password is invalid!"));
        }

        // Input mezők ellenőrzése
        [TestMethod]
        public void LoginPage_ShouldContainInputFields()
        {
            var usernameField = driver.FindElement(By.Id("username"));
            var passwordField = driver.FindElement(By.Name("password"));
            Assert.IsTrue(usernameField.Displayed);
            Assert.IsTrue(passwordField.Displayed);
        }

        // Logout teszt
        [TestMethod]
        public void Logout_ShouldReturnToLoginPage()
        {
            driver.FindElement(By.Id("username")).SendKeys(username);
            driver.FindElement(By.Name("password")).SendKeys(password);
            driver.FindElement(By.XPath("//button[@type='submit']")).Click();

            var logoutButton = wait.Until(driver =>
                driver.FindElement(By.ClassName("button")));
            logoutButton.Click();
            Assert.IsTrue(driver.Url.Contains("/login"));
        }
    }
}