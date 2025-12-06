using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class StatusCodesTests : BaseTest
    {
        private const string PAGE_URL = "/status_codes";
        private By statusCodeLinksLocator = By.CssSelector("a[href*='/status_codes']");
        private By pageHeaderLocator = By.TagName("h1");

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
        public void Test_NavigateToStatusCodePages()
        {
            var link200 = Driver.FindElement(By.XPath("//a[text()='200']"));
            link200.Click();
            WaitForElement(By.TagName("body"), 5);
            System.Threading.Thread.Sleep(1000);
            
            var pageContent = Driver.FindElement(By.TagName("body")).Text;
            Assert.That(pageContent, Does.Contain("200"), "Page should display 200 status");
            
            Driver.Navigate().Back();
            System.Threading.Thread.Sleep(1000);
            
            var link404 = Driver.FindElement(By.XPath("//a[text()='404']"));
            link404.Click();
            WaitForElement(By.TagName("body"), 5);
            System.Threading.Thread.Sleep(1000);
            
            pageContent = Driver.FindElement(By.TagName("body")).Text;
            Assert.That(pageContent, Does.Contain("404"), "Page should display 404 status");
            
            Driver.Navigate().Back();
            System.Threading.Thread.Sleep(1000);
        }
    }
}
