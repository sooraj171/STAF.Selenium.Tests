using Microsoft.VisualStudio.TestTools.UnitTesting;
using STAF.CF;

namespace STAFTests
{
    /// <summary>
    /// One Parabank pass for ReportResult steps and ReportElement checks.
    /// </summary>
    [TestClass]
    public class ReportingSamplesTests : TestBaseClass
    {
        [TestMethod]
        public void Sample_ReportResult_And_ReportElement_OnLoginPage()
        {
            driver.Navigate().GoToUrl(TestContext.Properties["purl"].ToString());

            ReportResult.ReportResultPass(driver, TestContext, "Reporting", "Step 1: Login page loaded.");
            ReportResult.ReportResultInfo(driver, TestContext, "Reporting", "Step 2: Info message for logging.");
            ReportResult.ReportResultWarn(driver, TestContext, "Reporting", "Step 3: Optional warning (e.g. non-critical).");

            var userNameField = new LoginPage(driver, TestContext).tbUserName;
            userNameField.ReportElementExists(driver, TestContext, "ReportElement", "Username field exists.", ProdceedFlag: true);
            userNameField.ReportElementIsDisplayed(driver, TestContext, "ReportElement", "Username field is displayed.", ProdceedFlag: true);
            userNameField.ReportElementIsEnabled(driver, TestContext, "ReportElement", "Username field is enabled.", ProdceedFlag: true);
        }
    }
}
