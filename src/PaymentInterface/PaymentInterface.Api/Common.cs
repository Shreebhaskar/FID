using Grpc.Core;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Reflection;

namespace PaymentInterface.Api
{
    
    public static class Common
    {
        public static bool HasProperty(dynamic obj)
        {
            Type objType = obj.GetType();
            PropertyInfo lpropetyinfo = objType.GetProperty("Msg");
            if (lpropetyinfo != null)
            {
                return true;
            }
            return false;
        }

        public static T GetErrorMessage<T>(this Exception e, T obj)
        {
            dynamic obje = obj;
            if (e is RpcException)
            {
                RpcException ex = e as RpcException;
                if (ex.StatusCode == Grpc.Core.StatusCode.Unauthenticated)
                {
                    throw new UnauthorizedAccessException() as Exception;
                }
                else
                {
                    if ((HasProperty(obj)))
                    {
                        obje.Msg = new entIEMessage();
                        obje.Msg.ErrorMessage.Add("Unable to connect to service. Please try later.");
                    }

                }
            }
            else if (HasProperty(obj))
            {
                obje.Msg = new entIEMessage();
                obje.Msg.ErrorMessage.Add("Unable to connect to service. Please try later.");
            }

            return obj;
        }


        public static IActionResult GetResponse<T>(this ControllerBase ControllerBase, T obj)
        {
            if (HasProperty(obj) && obj.GetType().GetProperty("Msg").GetValue(obj) != null)
            {
                entIEMessage msgObj = obj.GetType().GetProperty("Msg").GetValue(obj) as entIEMessage;
                if (msgObj.HasError)
                {
                    return ControllerBase.BadRequest(msgObj);
                }
            }
            return ControllerBase.Ok(obj);
        }

        public static IActionResult GetErrorMessage(this ControllerBase ControllerBase, Exception e)
        {
            string errorMessage = "Bula, We are currently facing some technical issues with the Portal right now.Please try again after some time.";
            HttpStatusCode stCode = HttpStatusCode.InternalServerError;
            if (e is RpcException)
            {
                RpcException ex = e as RpcException;
                if (ex.StatusCode == Grpc.Core.StatusCode.Unauthenticated)
                {
                    stCode = HttpStatusCode.Unauthorized;
                    return ControllerBase.Unauthorized("User not authorised or token expired. Please login again.");

                }
                else if (ex.StatusCode == Grpc.Core.StatusCode.Unavailable)
                {
                    stCode = HttpStatusCode.ServiceUnavailable;
                    return ControllerBase.StatusCode((int)stCode, errorMessage);
                }
                else if (ex.StatusCode == Grpc.Core.StatusCode.Internal && ex.Status.Detail == "Error starting gRPC call. HttpRequestException: No connection could be made because the target machine actively refused it. SocketException: No connection could be made because the target machine actively refused it.")
                {
                    stCode = HttpStatusCode.ServiceUnavailable;
                    return ControllerBase.StatusCode((int)stCode, errorMessage);
                }
                else
                {
                    RpcException exc = e as RpcException;
                    stCode = HttpStatusCode.InternalServerError;
                    errorMessage = exc.Status.Detail;
                    return ControllerBase.StatusCode((int)stCode, errorMessage);
                }
            }
            entIEMessage Msg = new entIEMessage();
            Msg.ErrorMessage.Add(new entMsgDetail() { MsgDescription = errorMessage });
            return ControllerBase.StatusCode((int)stCode, Msg);
        }
    }

    public class ErrorLog
    {
        static ReaderWriterLock locker = new ReaderWriterLock();
        private static ErrorLog errLog = new ErrorLog();

        public static ErrorLog Instance
        {
            get
            {
                return ErrorLog.errLog;
            }
        }
        public bool Write(object ex)
        {
            if (!GetErrorLogFlag())
                return false;

            string errMessage = ex.ToString();
            bool flag = false;

            if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "Files")))
            {
                Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "Files"));
            }

            if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "Files", "ErrorLog")))
            {
                Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "Files", "ErrorLog"));
            }

            string file = Path.Combine(Directory.GetCurrentDirectory(), "Files", "ErrorLog", "ErrorLog_" + DateTime.Today.ToString("dd_MM_yyyy") + ".txt");
            try
            {
                locker.AcquireWriterLock(int.MaxValue);
                using (StreamWriter SW = File.AppendText(file))
                {
                    SW.WriteLine("===========================================================");
                    SW.WriteLine("Datetime Stamp : " + DateTime.Now.ToLocalTime());
                    SW.WriteLine(errMessage);
                    flag = true;
                }

            }
            catch (Exception e)
            {
                flag = false;
            }
            finally
            {
                locker.ReleaseLock();
            }
            return flag;
        }

        public bool WriteJson(object aJson)
        {

            string strJson = aJson.ToString();
            bool flag = false;


            if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "Files")))
            {
                Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "Files"));
            }


            if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "Files", "JSON")))
            {
                Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "Files", "JSON"));
            }

            string file = Path.Combine(Directory.GetCurrentDirectory(), "Files", "JSON", "JSON_" + DateTime.Today.ToString("dd_MM_yyyy") + ".txt");

            try
            {
                locker.AcquireWriterLock(int.MaxValue);
                using (StreamWriter SW = File.AppendText(file))
                {
                    SW.WriteLine("===========================================================");
                    SW.WriteLine("Datetime Stamp : " + DateTime.Now.ToLocalTime());
                    SW.WriteLine(strJson);
                    flag = true;
                }
            }
            catch (Exception e)
            {
                flag = false;
            }
            finally
            {
                locker.ReleaseLock();

            }
            return flag;
        }

        private bool GetErrorLogFlag()
        {
            try
            {
                return Convert.ToBoolean(Galaxy.APIUtility.ConfigurationManager.AppSettings["LogErrorFlag"]);
            }
            catch (Exception ex)
            { }

            return false;
        }

    }
}
