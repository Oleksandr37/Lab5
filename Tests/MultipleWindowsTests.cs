using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;
using System.Collections.Generic;
using System.Linq;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class MultipleWindowsTests : BaseTest
    {
    private const string PAGE_URL = "/windows";
    private By clickHereButtonLocator = By.LinkText("Click Here");
    private By headingLocator = By.TagName("h3");        [SetUp]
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
        public void Test_OpenAndSwitchBetweenWindows()
        {
            var mainWindowHandle = Driver.CurrentWindowHandle;
            
            var headings = Driver.FindElements(headingLocator);
            Assert.That(headings.Count, Is.GreaterThan(0), "Should have a heading element");
            var heading = headings[0];
            Assert.That(heading.Text, Does.Contain("Opening a new window"), 
                "Main window should contain expected heading");
            
            var clickHereButton = Driver.FindElement(clickHereButtonLocator);
            clickHereButton.Click();
            
            System.Threading.Thread.Sleep(2000);
            
            var windowHandles = Driver.WindowHandles.ToList();
            Assert.That(windowHandles.Count, Is.GreaterThan(1), "Should have more than one window open");
            
            var newWindowHandle = windowHandles.Last();
            Driver.SwitchTo().Window(newWindowHandle);
            
            System.Threading.Thread.Sleep(1000);
            
            headings = Driver.FindElements(headingLocator);
            Assert.That(headings.Count, Is.GreaterThan(0), "Should have a heading element in new window");
            heading = headings[0];
            Assert.That(heading.Text, Does.Contain("New Window"), 
                "New window should have different content");
            
            Driver.SwitchTo().Window(mainWindowHandle);
            System.Threading.Thread.Sleep(1000);
            
            headings = Driver.FindElements(headingLocator);
            Assert.That(headings.Count, Is.GreaterThan(0), "Should have a heading element");
            heading = headings[0];
            Assert.That(heading.Text, Does.Contain("Opening a new window"), 
                "Should be back on main window with original content");
        }
    }
}
