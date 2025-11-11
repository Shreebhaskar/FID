using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PolicaPortalUploadDocumentBatch;


namespace BatchService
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
            StartPolicePortalBatchService();


        }

       
       

        private static int timeout = 50000;

        private static string minutes = string.Empty;
        private static bool dowork;

        internal void StartPolicePortalBatchService()
        {

            Thread exceutionThread = null;
            try
            {
                exceutionThread = new Thread(
                    new ThreadStart(() => ExecuteAndStartFIDBatchProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                if (exceutionThread == null)
                    StartPolicePortalBatchService();

            }

        }
        private void ExecuteAndStartFIDBatchProcess()
        {
        Label:
            try
            {
                dowork = true;
                InitializeData();
                if (timeout > 0)
                {
                    cdoProcessLog lcdoProcessLog = new cdoProcessLog();
                    string LogMessage = string.Empty;
                    while (dowork)
                    {
                        try
                        {
                            Console.WriteLine("Police Portal Batch Started " + DateTime.Now);
                            new PCCuploadBatch().ExecutePCCBatchProcess();
                        }
                        catch (Exception e)
                        {
                            ErrorLog.Instance.WriteErrorLog("Error at while : " + e);
                            InitializeData();
                        }       
                        Thread.Sleep(timeout);

                    }
                    Console.WriteLine("Police Portal Batch Completed" + DateTime.Now);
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
                ErrorLog.Instance.WriteErrorLog("Error at ExecuteIBMSBatchProcess() : " + ex);
                goto Label;
            }
        }

        private void InitializeData()
        {
            try
            {

                List<cdoConfigValue> lstcdoConfigValue = PolicePortalUploadDocConstants.GetConfigValuesById<cdoConfigValue>(PolicePortalUploadDocConstants.LogType.LOG_TYPE_ID);
                if (lstcdoConfigValue != null && lstcdoConfigValue.Count > 0)
                {
                    PolicePortalUploadDocConstants.LogType.DETAIL_LOG_MESSAGE = lstcdoConfigValue.Where(c => c.config_constant == PolicePortalUploadDocConstants.LogType.DETAIL_TYPE_CONST).FirstOrDefault().config_const_description;
                    PolicePortalUploadDocConstants.LogType.SUMMARY_LOG_MESSAGE = lstcdoConfigValue.Where(c => c.config_constant == PolicePortalUploadDocConstants.LogType.SUMMARY_TYPE_CONST).FirstOrDefault().config_const_description;
                }

                string _startimeout = PolicePortalUploadDocConstants.GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(PolicePortalUploadDocConstants.PCCBatchConfig.PCC_BATCH_CONFIG_ID,
                    PolicePortalUploadDocConstants.PCCBatchConfig.PCC_BATCH_CONST, PolicePortalUploadDocConstants.PCCBatchConfig.PCC_BATCH_TIMEOUT_META);
                // Thread sleep time out
                int.TryParse(_startimeout, out int threadSleepTime);
                if (threadSleepTime <= 0)
                    threadSleepTime = PolicePortalUploadDocConstants.Configuration.Default.Default_Timeout;

                PolicePortalUploadDocConstants.Configuration.TimeOut.threadSleepTimeInMin = threadSleepTime;
                PolicePortalUploadDocConstants.Configuration.TimeOut.threadSleepTime = threadSleepTime * 60 * 1000;


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

    }
}
