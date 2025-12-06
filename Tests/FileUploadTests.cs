using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Utilities;
using System.IO;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class FileUploadTests : BaseTest
    {
        private const string PAGE_URL = "/upload";
        private By fileInputLocator = By.Id("file-upload");
        private By uploadButtonLocator = By.Id("file-submit");
        private By uploadedFileLocator = By.Id("uploaded-files");
        private const string TEST_FILE_NAME = "test_file.txt";
        private string testFilePath;

        [SetUp]
        public void Setup()
        {
            InitializeDriver();
            
            testFilePath = Path.Combine(Path.GetDirectoryName(typeof(FileUploadTests).Assembly.Location), TEST_FILE_NAME);
            if (!File.Exists(testFilePath))
            {
                File.WriteAllText(testFilePath, "This is a test file for upload testing.");
            }
            
            NavigateTo(PAGE_URL);
        }

        [TearDown]
        public void Teardown()
        {
            if (File.Exists(testFilePath))
            {
                File.Delete(testFilePath);
            }
            
            Dispose();
        }

        [Test]
        public void Test_UploadFileAndVerifySuccess()
        {
            
            var fileInput = Driver.FindElement(fileInputLocator);
            Assert.IsNotNull(fileInput, "File input element should exist");
            
            fileInput.SendKeys(testFilePath);
            
            var uploadButton = Driver.FindElement(uploadButtonLocator);
            uploadButton.Click();
            
            WaitForElement(uploadedFileLocator, 5);
            
            var uploadedFilesSection = Driver.FindElement(uploadedFileLocator);
            Assert.That(uploadedFilesSection.Text, Does.Contain(TEST_FILE_NAME), 
                $"Uploaded file name '{TEST_FILE_NAME}' should appear in results");
        }
    }
}
