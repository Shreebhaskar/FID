using Galaxy.BaseModules;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace IBMS_BatchService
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

            ConfigureIBMSBatchService();
            ConfigureIBMSBatchServiceForExemption();
        }

        private static int timeout = 5000;

        private static string minutes = string.Empty;
        private static bool dowork;

        internal void ConfigureIBMSBatchService()
        {
            Thread exceutionThread = null;
            try
            {
                InitializeData();

                exceutionThread = new Thread(new ThreadStart(() => ExecuteIBMSBatchProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.BATCH_PROCESS_NAME,
                    IBMSBatchConstants.LogType.SUMMARY_TYPE_CONST, "Error Message : " + ex.Message);
                if (exceutionThread == null)
                    ConfigureIBMSBatchService();
            }
        }

        internal void ConfigureIBMSBatchServiceForExemption()
        {
            Thread exceutionThread = null;
            try
            {
                InitializeData();
                exceutionThread = new Thread(new ThreadStart(() => ExecuteIBMSBatchProcessExemptionAppication()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.BATCH_PROCESS_NAME,
                    IBMSBatchConstants.LogType.SUMMARY_TYPE_CONST, "Error Message : " + ex.Message);
                if (exceutionThread == null)
                    ConfigureIBMSBatchServiceForExemption();
            }
        }

        private void ExecuteIBMSBatchProcess()
        {
        Label:
            try
            {
                dowork = true;
                InitializeData();
                IBMSBatchUtility.SetStaticUserInfo();
                if (IBMSBatchConstants.Configuration.TimeOut.threadSleepTime > 0)
                {
                    IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.DETAIL_TYPE_CONST, "IBMS Batch Started At " + DateTime.Now);

                    while (dowork)
                    {
                        try
                        {
                            Console.WriteLine($"Batch started : " + DateTime.Now);

                            IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.DETAIL_TYPE_CONST, "IBMS Permit execution started at " + DateTime.Now);

                            new IBMSPermitBatch().ExecuteIBMSPermitBatch();

                            new IBMSPermitBatch().ExecuteIBMSPermitBatchForExemption();

                            IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.DETAIL_TYPE_CONST, "IBMS Permit execution ended at " + DateTime.Now);

                            Console.WriteLine($"Batch is going to sleep for {IBMSBatchConstants.Configuration.TimeOut.threadSleepTimeInMin} min. Current Time : " + DateTime.Now);
                            Thread.Sleep(IBMSBatchConstants.Configuration.TimeOut.threadSleepTime);
                        }
                        catch (Exception e)
                        {
                            IBMSBatchUtility.LogException("Error at while : " + e);
                            InitializeData();
                        }
                    }

                    IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.DETAIL_TYPE_CONST, "IBMS Batch Ended At " + DateTime.Now);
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
                IBMSBatchUtility.LogException("Error at ExecuteIBMSBatchProcess() : " + ex);
                goto Label;
            }
        }


        private void InitializeData()
        {
            try
            {
                List<cdoConfigValue> lstcdoConfigValue = IBMSBatchUtility.GetConfigValuesById<cdoConfigValue>(IBMSBatchConstants.LogType.LOG_TYPE_ID);
                if (lstcdoConfigValue != null && lstcdoConfigValue.Count > 0)
                {
                    IBMSBatchConstants.LogType.DETAIL_LOG_MESSAGE = lstcdoConfigValue.Where(c => c.config_constant == IBMSBatchConstants.LogType.DETAIL_TYPE_CONST).FirstOrDefault().config_const_description;
                    IBMSBatchConstants.LogType.SUMMARY_LOG_MESSAGE = lstcdoConfigValue.Where(c => c.config_constant == IBMSBatchConstants.LogType.SUMMARY_TYPE_CONST).FirstOrDefault().config_const_description;
                }

                string _startimeout = IBMSBatchUtility.GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(IBMSBatchConstants.IBMSBatchConfig.IBMS_BATCH_CONFIG_ID,
                    IBMSBatchConstants.IBMSBatchConfig.IBMS_BATCH_CONST, IBMSBatchConstants.IBMSBatchConfig.IBMS_BATCH_TIMEOUT_META);
                // Thread sleep time out
                int.TryParse(_startimeout, out int threadSleepTime);
                if (threadSleepTime <= 0)
                    threadSleepTime = IBMSBatchConstants.Configuration.Default.Default_Timeout;

                IBMSBatchConstants.Configuration.TimeOut.threadSleepTimeInMin = threadSleepTime;
                IBMSBatchConstants.Configuration.TimeOut.threadSleepTime = threadSleepTime * 60 * 1000;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void ExecuteIBMSBatchProcessExemptionAppication()
        {
        Label:
            try
            {
                dowork = true;
                InitializeData();
                IBMSBatchUtility.SetStaticUserInfo();
                if (IBMSBatchConstants.Configuration.TimeOut.threadSleepTime > 0)
                {
                    IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.DETAIL_TYPE_CONST, "IBMS Batch Started At " + DateTime.Now);

                    while (dowork)
                    {
                        try
                        {
                            Console.WriteLine($"Batch started : " + DateTime.Now);

                            IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.DETAIL_TYPE_CONST, "IBMS Permit execution started at " + DateTime.Now);

                            new IBMSPermitBatch().ExecuteIBMSBatchProcessExemptionAppication();

                            IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.DETAIL_TYPE_CONST, "IBMS Permit execution ended at " + DateTime.Now);

                            Console.WriteLine($"Batch is going to sleep for {IBMSBatchConstants.Configuration.TimeOut.threadSleepTimeInMin} min. Current Time : " + DateTime.Now);
                            Thread.Sleep(IBMSBatchConstants.Configuration.TimeOut.threadSleepTime);
                        }
                        catch (Exception e)
                        {
                            IBMSBatchUtility.LogException("Error at while : " + e);
                            InitializeData();
                        }
                    }

                    IBMSBatchUtility.InsertProcessLog(IBMSBatchConstants.LogType.DETAIL_TYPE_CONST, "IBMS Batch Ended At " + DateTime.Now);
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
                IBMSBatchUtility.LogException("Error at ExecuteIBMSBatchProcess() : " + ex);
                goto Label;
            }
        }
    }
}
