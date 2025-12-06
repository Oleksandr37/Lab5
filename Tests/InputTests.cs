using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class InputTests : BaseTest
    {
        private const string PAGE_URL = "/inputs";
        private By inputLocator = By.CssSelector("input[type='number']");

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
        public void Test_EnterVariousNumbersAndClear()
        {
            var input = Driver.FindElement(inputLocator);
            
            Assert.That(input.GetAttribute("value"), Is.EqualTo(""), "Input should be initially empty");
            
            input.SendKeys("42");
            Assert.That(input.GetAttribute("value"), Is.EqualTo("42"), "Should contain positive number 42");
            
            input.Clear();
            input.SendKeys("-15");
            Assert.That(input.GetAttribute("value"), Is.EqualTo("-15"), "Should contain negative number -15");
            
            input.Clear();
            input.SendKeys("999999");
            Assert.That(input.GetAttribute("value"), Is.EqualTo("999999"), "Should contain large number 999999");
            
            input.Clear();
            Assert.That(input.GetAttribute("value"), Is.EqualTo(""), "Input should be empty after clearing");
            
            input.SendKeys("0");
            Assert.That(input.GetAttribute("value"), Is.EqualTo("0"), "Should contain zero");
        }
    }
}
