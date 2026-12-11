using Microsoft.VisualStudio.TestTools.UnitTesting;
using STAF.CF;

namespace STAFTests
{
    /// <summary>
    /// One sample for driver helpers. Browser option overrides are commented on ParaTests.
    /// </summary>
    [TestClass]
    public class WebDriverExtensionsSamplesTests : TestBaseClass
    {
        [TestMethod]
        public void Sample_WaitForDocumentReady_And_TabCount()
        {
            driver.Navigate().GoToUrl(TestContext.Properties["url"].ToString());
            driver.WaitForDocumentReady();

            int tabs = WebDriverExtensions.getTotalTabsCount(driver);
            Assert.IsTrue(tabs >= 1, "Browser should have the current tab open.");

            ReportResult.ReportResultPass(driver, TestContext, "WebDriverExtensions", $"Document ready. Open tabs: {tabs}.");
        }
    }
}
