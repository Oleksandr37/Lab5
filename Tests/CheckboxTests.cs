using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class CheckboxTests : BaseTest
    {
        private const string PAGE_URL = "/checkboxes";
        private By checkboxesLocator = By.CssSelector("input[type='checkbox']");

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
        public void Test_ToggleCheckboxesToCheckBoth()
        {
            var checkboxes = Driver.FindElements(checkboxesLocator);
            var checkbox1 = checkboxes[0];
            var checkbox2 = checkboxes[1];
            
            Assert.IsFalse(checkbox1.Selected, "Checkbox 1 should be initially unchecked");
            Assert.IsTrue(checkbox2.Selected, "Checkbox 2 should be initially checked");
            
            checkbox1.Click();
            Assert.IsTrue(checkbox1.Selected, "Checkbox 1 should be checked after clicking");
            
            checkboxes = Driver.FindElements(checkboxesLocator);
            checkbox1 = checkboxes[0];
            checkbox2 = checkboxes[1];
            
            Assert.IsTrue(checkbox1.Selected, "Checkbox 1 should remain checked");
            Assert.IsTrue(checkbox2.Selected, "Checkbox 2 should remain checked");
            
            checkbox2.Click();
            Assert.IsFalse(checkbox2.Selected, "Checkbox 2 should be unchecked after clicking");
            
            checkboxes = Driver.FindElements(checkboxesLocator);
            checkbox1 = checkboxes[0];
            checkbox2 = checkboxes[1];
            
            Assert.IsTrue(checkbox1.Selected, "Checkbox 1 should still be checked");
            Assert.IsFalse(checkbox2.Selected, "Checkbox 2 should be unchecked");
        }
    }
}
