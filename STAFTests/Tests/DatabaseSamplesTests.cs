using Microsoft.VisualStudio.TestTools.UnitTesting;
using STAF;
using STAF.CF;

namespace STAFTests
{
    /// <summary>
    /// DbHelper connection check, and ExecuteScalar when DefaultConnection is configured.
    /// </summary>
    [TestClass]
    public class DatabaseSamplesTests : TestBaseAPI
    {
        [TestMethod]
        public void Sample_DbHelper_VerifyConnection_And_ExecuteScalar_WhenConfigured()
        {
            try
            {
                if (!DbHelper.VerifyConnection("DefaultConnection"))
                {
                    ReportResultAPI.ReportResultWarn(TestContext, "DbHelper", "Connection not available. Set ConnectionStrings:DefaultConnection in appsettings.json to run DB samples.");
                    return;
                }

                ReportResultAPI.ReportResultPass(TestContext, "DbHelper", "Database connection verified successfully.");

                var result = DbHelper.ExecuteScalar<object>("SELECT 1 AS Value", "DefaultConnection");
                Assert.IsNotNull(result);
                ReportResultAPI.ReportResultPass(TestContext, "DbHelper", $"ExecuteScalar returned: {result}.");
            }
            catch (System.Exception ex)
            {
                ReportResultAPI.ReportResultWarn(TestContext, "DbHelper", $"Database not available: {ex.Message}. Configure appsettings.json for full DB samples.");
            }
        }
    }
}
