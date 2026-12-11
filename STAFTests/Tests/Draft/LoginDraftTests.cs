using Microsoft.VisualStudio.TestTools.UnitTesting;
using STAF.CF;

namespace STAFTests
{
    /// <summary>
    /// Azure DevOps test case 31: log in to ParaBank and confirm Accounts Overview.
    /// Stays in Tests/Draft until you move it to Tests.
    /// </summary>
    [TestClass]
    public class LoginDraftTests : TestBaseClass
    {
        [TestMethod]
        public void Login_ValidCredentials_ShowsAccountsOverview()
        {
            driver.Navigate().GoToUrl(TestContext.Properties["purl"].ToString());

            new Login(driver, TestContext)
                .LoginToApplication(
                    TestContext.Properties["userName"].ToString(),
                    TestContext.Properties["password"].ToString())
                .VerifyAccountsOverviewPageisLoaded();
        }
    }
}
