using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ExemptionBatchService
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

            ConfigureResidentPermitBatchService();
        }

        private static int timeout = Convert.ToInt32(Galaxy.APIUtility.ConfigurationManager.AppSettings["BatchRunTime"]);
        public static string Process_Name,
                  ProcessDetailConst,
                  ProcessDetail,
                  ProcessSummaryConst,
                  ProcessSummary;

        private static string minutes = string.Empty;
        private static bool dowork;

        internal void ConfigureResidentPermitBatchService()
        {
            Thread exceutionThread = null;
            try
            {
                InitializeData();

                exceutionThread = new Thread(new ThreadStart(() => ExecuteExemptionAppicationBatchProcess()));
                exceutionThread.Start();
                exceutionThread.IsBackground = true;
            }
            catch (Exception ex)
            {
                exceutionThread = null;
                if (exceutionThread == null)
                    ConfigureResidentPermitBatchService();
            }
        }
        private void ExecuteExemptionAppicationBatchProcess()
        {
        Label:
            try
            {
                dowork = true;
                InitializeData();
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                if (timeout > 0)
                {
                    Process_Name = "Resident Permit Batch Process";
                    ApplicationWrapper.InsertProcessLog(Process_Name, "IBMS Batch Started At " + DateTime.Now, "DETIL");

                    while (dowork)
                    {
                        try
                        {
                            Console.WriteLine($"Batch started : " + DateTime.Now);
                            ApplicationWrapper.InsertProcessLog(Process_Name, "IBMS Permit execution started at " + DateTime.Now, "DETIL");

                            new ExemptionBatchService().ExecuteExemptionAppicationBatchProcess();

                            ApplicationWrapper.InsertProcessLog(Process_Name, "IBMS Permit execution ended at " + DateTime.Now, "DETIL");


                            int milliseconds = Convert.ToInt32(Galaxy.APIUtility.ConfigurationManager.AppSettings["BatchRunTime"]);
                            double minutes = (double)milliseconds / 60000;
                            Console.WriteLine("Thread will restart after " + minutes + " Minute..  Time : " + DateTime.Today);
                            Thread.Sleep(timeout);
                        }
                        catch (Exception ex)
                        {
                            ErrorLog.Instance.WriteErrorLog(ex);
                            string LogMessage = ex.Message;
                            cdoProcessLog lcdoProcessLog = new cdoProcessLog();
                            ApplicationWrapper.InsertProcessLog(Process_Name, "Error at while : " + LogMessage, "DETIL");
                            InitializeData();
                        }
                    }

                    ApplicationWrapper.InsertProcessLog(Process_Name, "IBMS Batch Ended At " + DateTime.Now, "DETIL");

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
                ApplicationWrapper.InsertProcessLog(Process_Name,"Error at ExecuteResidentPermitBatchProcess() : " + ex, "DETIL");
                goto Label;
            }
        }

        private void InitializeData()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
    }
}
