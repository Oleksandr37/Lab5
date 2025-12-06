using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class NotificationMessagesTests : BaseTest
    {
        private const string PAGE_URL = "/notification_message_rendered";
        private By notificationLocator = By.Id("flash");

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
        public void Test_NotificationMessagesAppearAndDisappear()
        {
            var clickButtons = Driver.FindElements(By.LinkText("Click here"));
            if (clickButtons.Count == 0)
            {
                clickButtons = Driver.FindElements(By.TagName("a"));
            }
            
            Assert.That(clickButtons.Count, Is.GreaterThan(0), "Should find click button");
            var clickButton = clickButtons[0];
            clickButton.Click();
            
            WaitForElement(notificationLocator, 5);
            
            var notification = Driver.FindElement(notificationLocator);
            Assert.IsNotNull(notification, "Notification should be visible");
            var notificationText = notification.Text;
            Assert.That(notificationText.Length, Is.GreaterThan(0), "Notification should contain text");
            
            var closeButton = Driver.FindElement(By.CssSelector("#flash .close"));
            closeButton.Click();
            
            System.Threading.Thread.Sleep(1000);
            var notificationElements = Driver.FindElements(notificationLocator);
            bool isNotificationGone = notificationElements.Count == 0 || !notificationElements[0].Displayed;
            Assert.IsTrue(isNotificationGone, "Notification should disappear after closing");
        }
    }
}
