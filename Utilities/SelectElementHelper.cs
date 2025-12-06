using OpenQA.Selenium;
using System.Collections.ObjectModel;

namespace SeleniumAutomation.Utilities
{
    public class SelectElementHelper
    {
        private IWebElement SelectElement { get; set; }

        public SelectElementHelper(IWebElement element)
        {
            SelectElement = element;
        }

        public void SelectByValue(string value)
        {
            var options = SelectElement.FindElements(By.TagName("option"));
            foreach (var option in options)
            {
                if (option.GetAttribute("value") == value)
                {
                    option.Click();
                    return;
                }
            }
        }

        public void SelectByText(string text)
        {
            var options = SelectElement.FindElements(By.TagName("option"));
            foreach (var option in options)
            {
                if (option.Text == text)
                {
                    option.Click();
                    return;
                }
            }
        }

        public IWebElement GetSelectedOption()
        {
            var options = SelectElement.FindElements(By.TagName("option"));
            foreach (var option in options)
            {
                if (option.Selected)
                    return option;
            }
            return null;
        }

        public ReadOnlyCollection<IWebElement> GetAllOptions()
        {
            return SelectElement.FindElements(By.TagName("option"));
        }

        public IWebElement SelectedOption => GetSelectedOption();

        public ReadOnlyCollection<IWebElement> Options => GetAllOptions();
    }
}
