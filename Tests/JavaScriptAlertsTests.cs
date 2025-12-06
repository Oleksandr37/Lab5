using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class JavaScriptAlertsTests : BaseTest
    {
        private const string PAGE_URL = "/javascript_alerts";
        private By alertButtonLocator = By.XPath("//button[contains(text(), 'Alert')]");
        private By confirmButtonLocator = By.XPath("//button[contains(text(), 'Confirm')]");
        private By promptButtonLocator = By.XPath("//button[contains(text(), 'Prompt')]");
        private By resultsLocator = By.Id("result");

        [SetUp]
        public void Setup()
        {
            InitializeDriver();
            NavigateTo(PAGE_URL);
        }

        [TearDown]
        public void Teardown()
        {
            Dispose();
        }

        [Test]
        public void Test_HandleMultipleJavaScriptDialogs()
        {
            var alertButton = Driver.FindElement(alertButtonLocator);
            alertButton.Click();
            
            System.Threading.Thread.Sleep(500);
            
            try
            {
                var alertText = GetAlertText();
                Assert.That(alertText, Does.Contain("I am a JS Alert"), "Alert should contain expected message");
                
                AcceptAlert();
            }
            catch (UnhandledAlertException)
            {
                Driver.SwitchTo().Alert().Accept();
            }
            
            System.Threading.Thread.Sleep(500);
            var resultText = Driver.FindElement(resultsLocator).Text;
            Assert.That(resultText, Does.Contain("You successfully clicked an alert"), 
                "Result should show alert was accepted");
            
            var confirmButton = Driver.FindElement(confirmButtonLocator);
            confirmButton.Click();
            
            System.Threading.Thread.Sleep(500);
            var confirmText = GetAlertText();
            Assert.That(confirmText, Does.Contain("I am a JS Confirm"), "Confirm dialog should contain expected message");
            
            AcceptAlert();
            
            System.Threading.Thread.Sleep(500);
            resultText = Driver.FindElement(resultsLocator).Text;
            Assert.That(resultText, Does.Contain("You clicked: Ok"), 
                "Result should show confirm was accepted with OK");
            
            var promptButton = Driver.FindElement(promptButtonLocator);
            promptButton.Click();
            
            System.Threading.Thread.Sleep(500);
            var promptText = GetAlertText();
            Assert.That(promptText, Does.Contain("I am a JS prompt"), 
                "Prompt dialog should contain expected message");
            
            Driver.SwitchTo().Alert().SendKeys("Test Input");
            AcceptAlert();
            
            System.Threading.Thread.Sleep(500);
            resultText = Driver.FindElement(resultsLocator).Text;
            Assert.That(resultText, Does.Contain("Test Input"), 
                "Result should show the text entered in prompt");
        }
    }
}
