using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class AddRemoveTests : BaseTest
    {
        private const string PAGE_URL = "/add_remove_elements/";
        private By addButtonLocator = By.XPath("//button[text()='Add Element']");
        private By deleteButtonsLocator = By.CssSelector("button.added-manually");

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
        public void Test_AddAndDeleteMultipleElements()
        {
            var addButton = Driver.FindElement(addButtonLocator);
            
            for (int i = 0; i < 5; i++)
            {
                addButton.Click();
            }
            
            var deleteButtons = Driver.FindElements(deleteButtonsLocator);
            Assert.AreEqual(5, deleteButtons.Count, "Should have 5 delete buttons after adding 5 elements");
            

            for (int i = 0; i < 3; i++)
            {
                deleteButtons = Driver.FindElements(deleteButtonsLocator);
                deleteButtons[0].Click();
            }
            
            deleteButtons = Driver.FindElements(deleteButtonsLocator);
            Assert.AreEqual(2, deleteButtons.Count, "Should have 2 delete buttons remaining after deleting 3");
            
            deleteButtons = Driver.FindElements(deleteButtonsLocator);
            while (deleteButtons.Count > 0)
            {
                deleteButtons[0].Click();
                deleteButtons = Driver.FindElements(deleteButtonsLocator);
            }
            
            Assert.AreEqual(0, Driver.FindElements(deleteButtonsLocator).Count, "All elements should be deleted");
        }
    }
}
