using Galaxy.BaseModules;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.SecurityServices;
using ITGAdminServiceContract;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PaymentInterface.Batch;
using System;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.CompilerServices;
using System.Threading;

namespace PaymentInterface.Batch
{
    public class Startup
    {
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAuthorizationPolicy();
            services.AddJwtAuthentication();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRouting();
            StartBatchServices();
        }

        private static int timeout = 5000;

        private static string minutes = string.Empty;
        private static bool dowork;

        internal void StartBatchServices()
        {
            Thread exceutionThread = null;
            try
            {
                InitializeData();

                exceutionThread = new Thread(new ThreadStart(() => ExecuteBatchProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                ErrorLog.Instance.WriteErrorLog(ex);
                PayBatchUtility.InsertProcessLog(PayBatchConstants.LogType.BATCH_PROCESS_NAME,
                    PayBatchConstants.LogType.SUMMARY_TYPE_CONST, "Error Message : " + ex.Message);
                if (exceutionThread == null)
                    StartBatchServices();
            }
        }

        private void InitializeData()
        {
            try
            {
                entconfigValueList lentconfigValueList = PayApiEndPoint.GetConfigValuesByConfigId(PayBatchConstants.LogType.LOG_TYPE_ID);
                if (lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    PayBatchConstants.LogType.DETAIL_LOG_MESSAGE = lentconfigValueList.IlistConfigValue.Where(c => c.ConfigConstant == PayBatchConstants.LogType.DETAIL_TYPE_CONST).FirstOrDefault().ConfigConstDescription;
                    PayBatchConstants.LogType.SUMMARY_LOG_MESSAGE = lentconfigValueList.IlistConfigValue.Where(c => c.ConfigConstant == PayBatchConstants.LogType.SUMMARY_TYPE_CONST).FirstOrDefault().ConfigConstDescription;
                }

                entConfigMetaDataList lentConfigMetaDataList = PayApiEndPoint.GetListOfConfigMetaDataByConfigIdAndConstant(
                    PayBatchConstants.PaymentTransactionBatch.PAYMENT_BATCH_CONFIG_ID, PayBatchConstants.PaymentTransactionBatch.PAYMENT_BATCH_CONST);

                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    string _strtimeout = lentConfigMetaDataList.IlistentConfigMetaData.
                        Where(c => c.MetaDataName  == PayBatchConstants.PaymentTransactionBatch.PAYMENT_BATCH_TIMEOUT_META).FirstOrDefault().MetaDataValue;

                    timeout = Convert.ToInt32(TimeSpan.FromSeconds(Convert.ToInt32(_strtimeout)).TotalMilliseconds);

                    // Thread sleep time out
                    int.TryParse(_strtimeout, out int threadSleepTime);
                    if (threadSleepTime <= 0)
                        threadSleepTime = PayBatchConstants.Configuration.Default.Default_Timeout;

                    PayBatchConstants.Configuration.TimeOut.threadSleepTimeInMin = threadSleepTime;
                    PayBatchConstants.Configuration.TimeOut.threadSleepTime = threadSleepTime * 60 * 1000;
                }
                else
                {
                    PayBatchConstants.Configuration.TimeOut.threadSleepTimeInMin = PayBatchConstants.Configuration.Default.Default_Timeout;
                    PayBatchConstants.Configuration.TimeOut.threadSleepTime = PayBatchConstants.Configuration.Default.Default_Timeout * 60 * 1000;
                }
            }
            catch (Exception ex)
            {
                PayBatchUtility.LogException("Error At InitializeData() ==> " + ex.Message);
            }
        }

        private void ExecuteBatchProcess()
        {
        Label:
            try
            {
                dowork = true;
                InitializeData();
                while (dowork)
                {
                    try
                    {
                        new PaymentTransactionBatch().ExecutePaymentPostingBatch();

                        Console.WriteLine("Thread will restart after " + PayBatchConstants.Configuration.TimeOut.threadSleepTimeInMin + " minutes.. Current Time : " + DateTime.Now + "Current Time : " + DateTime.Now.AddMinutes(PayBatchConstants.Configuration.TimeOut.threadSleepTimeInMin));
                        Thread.Sleep(PayBatchConstants.Configuration.TimeOut.threadSleepTime);
                    }
                    catch (Exception ex) 
                    {
                        PayBatchUtility.LogException(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                PayBatchUtility.LogException("Error At ExecuteBatchProcess() ==> " + ex.Message);
                goto Label;
            }
        }
    }
}
