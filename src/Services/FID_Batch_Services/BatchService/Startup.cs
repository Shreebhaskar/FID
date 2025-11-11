using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Galaxy.BaseModules;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BatchService;

namespace FID_Batch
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

            ////////////////Batch

            StartFIDBatchServices();

      

        }

        private static int timeout = 5000;

        private static string minutes = string.Empty;
        private static bool dowork;

        internal void StartFIDBatchServices()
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
                    StartFIDBatchServices();

            }

        }
        private void ExecuteAndStartFIDBatchProcess()
        {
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
                        Console.WriteLine("ContentVerse Document Upload Batch Started");
                        ExecuteContentVerseDocumentUploadBatchProcess();
                        Console.WriteLine("ContentVerse Document Upload Batch Completed");

                        Thread.Sleep(timeout);

                    }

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
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void ExecuteContentVerseDocumentUploadBatchProcess()
        {
            try
            {
                busContentVerseDocumentUpload lbusLoanApplicationApprovalBatch = new busContentVerseDocumentUpload();

                lbusLoanApplicationApprovalBatch.ExecuteContentVerseDocumentUploadBatchProcess();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
               
                throw ex;
            }
        }


   

        private void InitializeData()
        {
            try
            {
                string strBatchTimeOut = string.Empty;
               // strBatchTimeOut = CommonUtility.GetMetadataValueBasedonMetadataName(BatchConstant.LMSBatchConfigId, BatchConstant.TimeOutConst, BatchConstant.BatchTimeOutMetaDataName);
                if (!string.IsNullOrEmpty(strBatchTimeOut))
                {
                    timeout = Convert.ToInt32(TimeSpan.FromSeconds(Convert.ToDouble(strBatchTimeOut)).TotalMilliseconds);

                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

    }
}
