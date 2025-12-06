using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class DynamicControlsTests : BaseTest
    {
    private const string PAGE_URL = "/dynamic_controls";
    private By checkboxLocator = By.Id("checkbox");
    private By inputLocator = By.CssSelector("input[type='text']");
    private By messageLocator = By.Id("message");        [SetUp]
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
        public void Test_ToggleDynamicControls()
        {
            var checkbox = Driver.FindElement(checkboxLocator);
            Assert.IsNotNull(checkbox, "Checkbox should be visible initially");
            
            var buttons = Driver.FindElements(By.TagName("button"));
            var removeCheckboxBtn = buttons[0];
            removeCheckboxBtn.Click();
            
            WaitForElement(messageLocator, 5);
            
            var checkboxElements = Driver.FindElements(checkboxLocator);
            Assert.IsEmpty(checkboxElements, "Checkbox should be removed");
            
            buttons = Driver.FindElements(By.TagName("button"));
            var addCheckboxBtn = buttons[0];
            addCheckboxBtn.Click();
            
            WaitForElement(messageLocator, 5);
            
            checkbox = Driver.FindElement(checkboxLocator);
            Assert.IsNotNull(checkbox, "Checkbox should be visible again");
            
            buttons = Driver.FindElements(By.TagName("button"));
            var enableInputBtn = buttons[1]; 
            
            var input = Driver.FindElement(inputLocator);
            Assert.IsFalse(input.Enabled, "Input field should be disabled initially");
            
            enableInputBtn.Click();
            WaitForElement(messageLocator, 5);
            
            input = Driver.FindElement(inputLocator);
            Assert.IsTrue(input.Enabled, "Input field should be enabled");
            
            input.SendKeys("Test input");
            Assert.That(input.GetAttribute("value"), Is.EqualTo("Test input"), "Input should contain text");
        }
    }
}
