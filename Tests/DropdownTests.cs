using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class DropdownTests : BaseTest
    {
        private const string PAGE_URL = "/dropdown";
        private By dropdownLocator = By.Id("dropdown");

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
        public void Test_SelectDropdownOptionsByValueAndText()
        {
            var dropdown = Driver.FindElement(dropdownLocator);
            var helper = new SelectElementHelper(dropdown);
            
            var selectedOption = helper.GetSelectedOption();
            Assert.That(selectedOption.Text, Does.Contain("Please select"), "Initial option should be placeholder");
            
            var options = helper.GetAllOptions();
            Assert.GreaterOrEqual(options.Count, 3, "Should have at least 3 options (placeholder + 2)");
            
            helper.SelectByValue("1");
            selectedOption = helper.GetSelectedOption();
            Assert.That(selectedOption.Text, Does.Contain("Option 1"), "Option 1 should be selected by value");
            
            helper.SelectByText("Option 2");
            selectedOption = helper.GetSelectedOption();
            Assert.That(selectedOption.Text, Does.Contain("Option 2"), "Option 2 should be selected by text");
            
            helper.SelectByValue("1");
            selectedOption = helper.GetSelectedOption();
            Assert.That(selectedOption.Text, Does.Contain("Option 1"), "Option 1 should be selected again");
        }
    }
}
