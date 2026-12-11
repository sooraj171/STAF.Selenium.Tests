using Microsoft.VisualStudio.TestTools.UnitTesting;
using SATF.Accessibility;
using STAF.CF;

namespace STAFTests
{
    [TestClass]
    public class ParaTests : TestBaseClass
    {
        // Browser overrides live on the base class. Uncomment to customize Chrome:
        // protected override ChromeOptions SetChromeOptions()
        // {
        //     ChromeOptions options = new ChromeOptions();
        //     options.AddArguments("start-maximized");
        //     options.AddArguments("--incognito");
        //     return options;
        // }

        /// <summary>
        /// Valid login, accessibility scan, and accounts overview.
        /// Failure on Accounts Overview is expected: the ParaBank demo often does not land on that page.
        /// </summary>
        [TestMethod]
        public void LoginToApp()
        {
            driver.Navigate().GoToUrl(TestContext.Properties["purl"].ToString());

            var axeAccessibility = new AxeAccessibility(driver);
            axeAccessibility.AnalyzePageAndSaveHtml(DirectoryUtils.BaseDirectory + "\\test2.html");

            new Login(driver, TestContext)
                .LoginToApplication(TestContext.Properties["userName"].ToString(), TestContext.Properties["password"].ToString())
                .VerifyAccountsOverviewPageisLoaded();
        }

        /// <summary>
        /// Invalid password should show the login error. Failure is expected when the demo app accepts the login.
        /// </summary>
        [TestMethod]
        public void LoginToAppWithInvalidId()
        {
            driver.Navigate().GoToUrl(TestContext.Properties["purl"].ToString());

            new Login(driver, TestContext)
                .LoginToApplicationInvalid(TestContext.Properties["userName"].ToString(), "erridval")
                .VerifyInvalidUserMessageIsDisplayed();
        }

        [TestMethod]
        public void NavigateToAboutUs()
        {
            driver.Navigate().GoToUrl(TestContext.Properties["purl"].ToString());

            new Login(driver, TestContext)
                .ClickAboutUs()
                .VerifyAboutUsPageisLoaded();
        }
    }
}
