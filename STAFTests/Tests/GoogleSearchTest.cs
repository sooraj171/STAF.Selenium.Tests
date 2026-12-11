using Microsoft.VisualStudio.TestTools.UnitTesting;
using STAF.CF;

namespace STAFTests
{
    [TestClass]
    public class GoogleSearchTest : TestBaseClass
    {
        /// <summary>
        /// One Google UI flow: home, search, first result, LinkedIn.
        /// Failure is expected when Google shows consent, CAPTCHA, or a changed results layout.
        /// </summary>
        [TestMethod]
        public void VerifyGoogleSearch()
        {
            driver.Navigate().GoToUrl(TestContext.Properties["url"].ToString());

            new GoogleHome(driver, TestContext)
                .verifyGoogleHomePageIsDispalyed()
                .enterSearchTerm(TestContext.Properties["searchText"].ToString())
                .selectFirstItemFromResult()
                .verifyLinkedInHomePageIsDispalyed();
        }
    }
}
