using System.Drawing;
using ApplicationConstants;
using DocumentFormat.OpenXml.Spreadsheet;
using Galaxy.BaseModules;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;

namespace InternalApplicationBatch
{

    public class Startup
    {
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

           ConfigureInternalAppBatchService();
            ConfigureOnHoldApplicationBatch();
            ConfigureInvestorBalanceRemainderMailBatch();


           ConfigureAppealApplicationRemainderBatch();
            //ConfigurePaymentRemainderBatch(); already commented

            ConfigurePermitApplicationRemainderMailBatch();

            ConfigurePIUpliftRejectionRemainderForComplianceOfficerMailBatch();
        }


        private void ConfigurePIUpliftRejectionRemainderForComplianceOfficerMailBatch()
        {
            Thread exceutionThread = null;
            try
            {
                exceutionThread = new Thread(new ThreadStart(() => ConfigurePIUpliftRejectionRemainderForComplianceOfficer()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName,
                    InterAppBatchConstants.LogType.SUMMARY_TYPE_CONST, "Error Message : " + ex.Message);
                if (exceutionThread == null)
                    ConfigurePIUpliftRejectionRemainderForComplianceOfficerMailBatch();
            }
        }

        private void ConfigurePIUpliftRejectionRemainderForComplianceOfficer()
        {
        Label:
            try
            {
                dowork = true;

                while (dowork)
                {
                    try
                    {
                        InterAppBatchUtility.SetStaticUserInfo();
                        BatchConstants.LogType.BATCH_PROCESS_NAME = "PIUpliftRejection Remainder For Compliance Officer";
                        new InvestorBalanceRemainderMailBatch().ConfigurePIUpliftRejectionRemainderForComplianceOfficer();
                    }
                    catch (Exception e)
                    {
                        BatchUtility.LogException("Error at while : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
                    }
                }

                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Onhold Application Batch Ended At " + DateTime.Now);
            }
            catch (Exception ex)
            {
                BatchUtility.LogException("Error at PIUpliftRejectionRemainderForComplianceOfficer() : " + ex, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
                goto Label;
            }
        }

        private void ConfigureInvestorBalanceRemainderMailBatch()
        {
            Thread exceutionThread = null;
            try
            {
                exceutionThread = new Thread(new ThreadStart(() => ExecuteInvestorBalanceRemainderMailBatchProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName,
                    InterAppBatchConstants.LogType.SUMMARY_TYPE_CONST, "Error Message : " + ex.Message);
                if (exceutionThread == null)
                    ConfigureInvestorBalanceRemainderMailBatch();
            }
        }

        private void ExecuteInvestorBalanceRemainderMailBatchProcess()
        {
        Label:
            try
            {
                dowork = true;

                while (dowork)
                {
                    try
                    {
                        InterAppBatchUtility.SetStaticUserInfo();
                        BatchConstants.LogType.BATCH_PROCESS_NAME = "Investor Balance Remainder Mail Batch";
                        new InvestorBalanceRemainderMailBatch().ExecuteInvestorBalanceRemainderMailBatch();
                    }
                    catch (Exception e)
                    {
                        BatchUtility.LogException("Error at while : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
                    }
                }

                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Onhold Application Batch Ended At " + DateTime.Now);
            }
            catch (Exception ex)
            {
                BatchUtility.LogException("Error at ExecuteOnholdApplicationBatchProcess() : " + ex, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
                goto Label;
            }
        }

        private void ConfigureOnHoldApplicationBatch()
        {
            Thread exceutionThread = null;
            try
            {

                exceutionThread = new Thread(new ThreadStart(() => ExecuteOnholdApplicationBatchProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.OnHoldBatchName,
                    InterAppBatchConstants.LogType.SUMMARY_TYPE_CONST, "Error Message : " + ex.Message);
                if (exceutionThread == null)
                    ConfigureOnHoldApplicationBatch();
            }
        }

        private void ExecuteOnholdApplicationBatchProcess()
        {
        Label:
            try
            {
                dowork = true;

                while (dowork)
                {
                    try
                    {
                        InterAppBatchUtility.SetStaticUserInfo();
                        BatchConstants.LogType.BATCH_PROCESS_NAME = "Onhold Application Batch";
                        new OnHoldApplicationBatch().ExecuteOnHoldApplicationBatch();
                        //new OnHoldApplicationBatch().ExecuteApprovedOnConditionApplicationBatch();
                    }
                    catch (Exception e)
                    {
                        BatchUtility.LogException("Error at while : " + e, InterAppBatchConstants.Common.BatchName.OnHoldBatchName);
                    }
                }

                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.OnHoldBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Onhold Application Batch Ended At " + DateTime.Now);
            }
            catch (Exception ex)
            {
                BatchUtility.LogException("Error at ExecuteOnholdApplicationBatchProcess() : " + ex, InterAppBatchConstants.Common.BatchName.OnHoldBatchName);
                goto Label;
            }
        }



        private static int timeout = 5000;

        private static string minutes = string.Empty;
        private static bool dowork;

        internal void ConfigureInternalAppBatchService()
        {
            Thread exceutionThread = null;
            try
            {
                InitializeData();

                exceutionThread = new Thread(new ThreadStart(() => ExecuteInternalAppBatchProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                if (exceutionThread == null)
                    ConfigureInternalAppBatchService();
            }
        }
        private void ExecuteInternalAppBatchProcess()
        {
        Label:
            try
            {
                dowork = true;
                InitializeData();
                InterAppBatchUtility.SetStaticUserInfo();
                if (InterAppBatchConstants.Configuration.TimeOut.threadSleepTime > 0)
                {
                    InterAppBatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterPermitAppBatchName, InterAppBatchConstants.LogType.DETAIL_TYPE_CONST, "Internal Application  Batch Started At " + DateTime.Now);

                    while (dowork)
                    {
                        try
                        {
                            Console.WriteLine($"Batch started : " + DateTime.Now);

                            InterAppBatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterPermitAppBatchName, InterAppBatchConstants.LogType.DETAIL_TYPE_CONST, "Officer Task Batch execution started at " + DateTime.Now);

                            new InternalApplicationBatch().ExecuteInternalAppBatch();

                            InterAppBatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterPermitAppBatchName, InterAppBatchConstants.LogType.DETAIL_TYPE_CONST, "Officer Task Batch execution ended at " + DateTime.Now);

                            Console.WriteLine($"Batch is going to sleep for {InterAppBatchConstants.Configuration.TimeOut.threadSleepTimeInMin} min. Current Time : " + DateTime.Now);
                            Thread.Sleep(InterAppBatchConstants.Configuration.TimeOut.threadSleepTime);
                        }
                        catch (Exception e)
                        {
                            InterAppBatchUtility.LogException("Error at while : " + e, InterAppBatchConstants.Common.BatchName.InterPermitAppBatchName);
                            InitializeData();
                        }
                    }

                    InterAppBatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterPermitAppBatchName, InterAppBatchConstants.LogType.DETAIL_TYPE_CONST, "IBMS Batch Ended At " + DateTime.Now);
                }
                else
                {
                    Console.Beep();
                    Console.Beep();
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please configure valid Interval Time to run the batch process");
                    Console.ResetColor();
                    Console.ReadLine();
                }
            }
            catch (Exception ex)
            {
                InterAppBatchUtility.LogException("Error at ExecuteIBMSBatchProcess() : " + ex, InterAppBatchConstants.Common.BatchName.InterPermitAppBatchName);
                goto Label;
            }
        }

        private void InitializeData()
        {
            try
            {
                List<cdoConfigValue> lstcdoConfigValue = InterAppBatchUtility.GetConfigValuesById<cdoConfigValue>(InterAppBatchConstants.LogType.LOG_TYPE_ID);
                if (lstcdoConfigValue != null && lstcdoConfigValue.Count > 0)
                {
                    InterAppBatchConstants.LogType.DETAIL_LOG_MESSAGE = lstcdoConfigValue.Where(c => c.config_constant == InterAppBatchConstants.LogType.DETAIL_TYPE_CONST).FirstOrDefault().config_const_description;
                    InterAppBatchConstants.LogType.SUMMARY_LOG_MESSAGE = lstcdoConfigValue.Where(c => c.config_constant == InterAppBatchConstants.LogType.SUMMARY_TYPE_CONST).FirstOrDefault().config_const_description;
                }

                string _startimeout = InterAppBatchUtility.GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(
                    InterAppBatchConstants.InterAppBatchConfig.INTER_APP_BATCH_CONFIG_ID,
                    InterAppBatchConstants.InterAppBatchConfig.INTER_APP_BATCH_CONST, InterAppBatchConstants.InterAppBatchConfig.INTER_APP_BATCH_TIMEOUT_META);
                // Thread sleep time out
                int.TryParse(_startimeout, out int threadSleepTime);
                if (threadSleepTime <= 0)
                    threadSleepTime = InterAppBatchConstants.Configuration.Default.Default_Timeout;

                InterAppBatchConstants.Configuration.TimeOut.threadSleepTimeInMin = threadSleepTime;
                InterAppBatchConstants.Configuration.TimeOut.threadSleepTime = threadSleepTime * 60 * 1000;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        #region Appeal Application Remainder Mail

        private void ConfigureAppealApplicationRemainderBatch()
        {
            Thread exceutionThread = null;
            try
            {

                exceutionThread = new Thread(new ThreadStart(() => ExecuteAppealApplicationRemainderBatchProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail,
                    InterAppBatchConstants.LogType.SUMMARY_TYPE_CONST, "Error Message : " + ex.Message);
                if (exceutionThread == null)
                    ConfigureAppealApplicationRemainderBatch();
            }
        }

        private void ExecuteAppealApplicationRemainderBatchProcess()
        {
        Label:
            try
            {
                dowork = true;

                while (dowork)
                {
                    try
                    {
                        InterAppBatchUtility.SetStaticUserInfo();
                        BatchConstants.LogType.BATCH_PROCESS_NAME = "Appeal Application Remainder Batch";
                        new AppealApplicationRemainderMailBatch().ExecuteAppealApplicationRemainderMailBatch();
                    }
                    catch (Exception e)
                    {
                        BatchUtility.LogException("Error at while : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
                    }
                }

                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail, BatchConstants.LogType.DETAIL_TYPE_CONST, "Appeal Application Remainder Batch Ended At " + DateTime.Now);
            }
            catch (Exception ex)
            {
                BatchUtility.LogException("Error at ExecuteAppealApplicationRemainderBatchProcess() : " + ex, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
                goto Label;
            }
        }

        #endregion

        #region Payment Remainder Mail

        private void ConfigurePaymentRemainderBatch()
        {
            Thread exceutionThread = null;
            try
            {

                exceutionThread = new Thread(new ThreadStart(() => ExecutePaymentRemainderBatchProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail,
                    InterAppBatchConstants.LogType.SUMMARY_TYPE_CONST, "Error Message : " + ex.Message);
                if (exceutionThread == null)
                    ConfigurePaymentRemainderBatch();
            }
        }

        private void ExecutePaymentRemainderBatchProcess()
        {
        Label:
            try
            {
                dowork = true;

                while (dowork)
                {
                    try
                    {
                        InterAppBatchUtility.SetStaticUserInfo();
                        BatchConstants.LogType.BATCH_PROCESS_NAME = "Payment Remainder Batch";
                        new PaymentRemainderMailBatch().ExecutePaymentRemainderMailBatch();
                    }
                    catch (Exception e)
                    {
                        BatchUtility.LogException("Error at while : " + e, InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail);
                    }
                }

                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail, BatchConstants.LogType.DETAIL_TYPE_CONST, "Payment Remainder Batch Ended At " + DateTime.Now);
            }
            catch (Exception ex)
            {
                BatchUtility.LogException("Error at ExecutePaymentRemainderBatchProcess() : " + ex, InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail);
                goto Label;
            }
        }

        #endregion


        #region PermitApplicationRemainderMail
        private void ConfigurePermitApplicationRemainderMailBatch()
        {
            Thread exceutionThread = null;
            try
            {
                exceutionThread = new Thread(new ThreadStart(() => ExecutePermitApplicationRemainderMailProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName,
                    InterAppBatchConstants.LogType.SUMMARY_TYPE_CONST, "Error Message : " + ex.Message);
                if (exceutionThread == null)
                    ConfigurePermitApplicationRemainderMailBatch();
            }
        }

        private void ExecutePermitApplicationRemainderMailProcess()
        {
        Label:
            try
            {
                dowork = true;

                while (dowork)
                {
                    try
                    {
                        InterAppBatchUtility.SetStaticUserInfo();
                        BatchConstants.LogType.BATCH_PROCESS_NAME = "Permit Application Remainder Mail Batch";
                        new PermitApplicationRemainderMailBatch().ExecutePermitApplicationRemainderMailBatch();

                    }
                    catch (Exception e)
                    {
                        BatchUtility.LogException("Error at while : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
                    }
                }

                BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Onhold Application Batch Ended At " + DateTime.Now);
            }
            catch (Exception ex)
            {
                BatchUtility.LogException("Error at ExecuteOnholdApplicationBatchProcess() : " + ex, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
                goto Label;
            }
        }
        #endregion
    }
}
