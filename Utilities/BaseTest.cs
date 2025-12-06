using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Collections.Generic;

namespace SeleniumAutomation.Utilities
{
    public class BaseTest : IDisposable
    {
        protected IWebDriver Driver { get; set; }
        protected WebDriverWait Wait { get; set; }
        protected string BaseUrl = "https://the-internet.herokuapp.com";
        protected string ScreenshotDir = "Screenshots";

        public BaseTest()
        {
            CreateScreenshotDirectory();
        }

        protected void InitializeDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            
            try
            {
                Driver = new ChromeDriver(options);
            }
            catch (WebDriverException ex) when (ex.Message.Contains("session not created"))
            {
                var service = ChromeDriverService.CreateDefaultService();
                Driver = new ChromeDriver(service, options, TimeSpan.FromMinutes(5));
            }
            
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        protected void NavigateTo(string path)
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}{path}");
            Wait.Until(driver => driver.FindElement(By.TagName("body")));
        }

        protected IWebElement WaitForElement(By locator, int timeoutSeconds = 10)
        {
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(driver =>
            {
                var element = driver.FindElements(locator);
                return element.Count > 0 && element[0].Displayed ? element[0] : null;
            });
        }

        protected IWebElement WaitForClickable(By locator, int timeoutSeconds = 10)
        {
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(driver =>
            {
                try
                {
                    var element = driver.FindElement(locator);
                    if (element.Displayed && element.Enabled)
                        return element;
                }
                catch { }
                return null;
            });
        }

        protected string GetAlertText()
        {
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            IAlert alert = wait.Until(driver =>
            {
                try
                {
                    return driver.SwitchTo().Alert();
                }
                catch { }
                return null;
            });
            return alert?.Text;
        }

        protected void AcceptAlert()
        {
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            IAlert alert = wait.Until(driver =>
            {
                try
                {
                    return driver.SwitchTo().Alert();
                }
                catch { }
                return null;
            });
            alert?.Accept();
        }

        protected void SwitchToFrame(int frameIndex)
        {
            Driver.SwitchTo().Frame(frameIndex);
        }

        protected void SwitchToDefaultContent()
        {
            Driver.SwitchTo().DefaultContent();
        }

        protected void SwitchToNewWindow()
        {
            var handles = new List<string>(Driver.WindowHandles);
            Driver.SwitchTo().Window(handles[handles.Count - 1]);
        }

        protected void SwitchToWindowByIndex(int index)
        {
            var handles = new List<string>(Driver.WindowHandles);
            if (index < handles.Count)
            {
                Driver.SwitchTo().Window(handles[index]);
            }
        }

        protected object ExecuteScript(string script, params object[] args)
        {
            var jsExecutor = (IJavaScriptExecutor)Driver;
            return jsExecutor.ExecuteScript(script, args);
        }

        private void CreateScreenshotDirectory()
        {
            if (!Directory.Exists(ScreenshotDir))
            {
                Directory.CreateDirectory(ScreenshotDir);
            }
        }

        public void Dispose()
        {
            try
            {
                Driver?.Quit();
            }
            catch { }
        }
    }
}
