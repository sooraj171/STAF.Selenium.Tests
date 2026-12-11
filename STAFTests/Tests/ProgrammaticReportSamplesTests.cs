using Microsoft.VisualStudio.TestTools.UnitTesting;
using STAF;
using STAF.CF;
using System;
using System.IO;

namespace STAFTests
{
    /// <summary>
    /// Builds one HTML report with TestReportGenerator and TestResultData.
    /// </summary>
    [TestClass]
    public class ProgrammaticReportSamplesTests : TestBaseAPI
    {
        [TestMethod]
        public void Sample_Programmatic_Report_WritesHtml()
        {
            string reportPath = Path.Combine(Path.GetTempPath(), "STAF_Report_" + Guid.NewGuid().ToString("N")[..8] + ".html");
            var data = new TestResultData
            {
                TestName = "Programmatic report sample",
                Result = "Pass",
                TotalTime = "0s",
                Filters = new[] { "sample" },
                Groups = new[]
                {
                    new TestGroup
                    {
                        Name = "Sample",
                        StartTime = "0s",
                        EndTime = "0s",
                        Result = "Pass",
                        Items = new[]
                        {
                            new TestItem
                            {
                                Name = "Generate report",
                                StartTime = "0s",
                                EndTime = "0s",
                                Result = "Pass",
                                Messages = new[] { new TestMessage { Text = "Report file created.", Type = "Pass" } },
                                ScreenShots = Array.Empty<string>()
                            }
                        }
                    }
                }
            };

            try
            {
                TestReportGenerator.GenerateTestReport(reportPath, data);
                Assert.IsTrue(File.Exists(reportPath), "GenerateTestReport should write an HTML file.");
                string html = File.ReadAllText(reportPath);
                Assert.IsTrue(html.Contains("Programmatic report sample"), "Report should include the test name.");
                ReportResultAPI.ReportResultPass(TestContext, "ProgrammaticReport", "TestReportGenerator wrote " + reportPath);
            }
            finally
            {
                try { if (File.Exists(reportPath)) File.Delete(reportPath); } catch { }
            }
        }
    }
}
