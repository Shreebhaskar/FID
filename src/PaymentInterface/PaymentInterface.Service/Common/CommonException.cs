using Galaxy.Common;
using Galaxy.DBUtility;
using Grpc.Core;

namespace PaymentInterface.Service
{
    public static class CommonException
    {
        public static System.Exception ReThrowException(this System.Exception ex)
        {
            ErrorLog.Instance.WriteErrorLog(ex);
            DBInfo.iDBInfo.RollbackTransaction();
            if (ex is RpcException)
            {
                var e = ex as RpcException;
                if (!(e.StatusCode == StatusCode.Unauthenticated))
                {
                    throw new RpcException(new Status(StatusCode.Internal, "Error has been occured. Please try after some time."));
                }
                else
                {
                    throw ex;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(ex.Message))
                {
                    var e = ex as RpcException;
                    if (ex.Message.Contains("User"))
                    {
                        throw new RpcException(new Status(StatusCode.Internal, ex.Message));
                    }
                    else if (ex.Message.Contains("The given client code"))
                    {
                        var errormessage = ex.Message.Split('.')[0];
                        throw new RpcException(new Status(StatusCode.Internal, errormessage + "."));
                    }
                    else if (ex.Message.Contains("Update Failed"))
                    {
                        throw new RpcException(new Status(StatusCode.Internal, ex.Message));
                    }
                    else
                    {
                        throw new RpcException(new Status(StatusCode.Internal, "Technical Issue.. Please try after some time."));
                    }
                }
                else
                {
                    throw new RpcException(new Status(StatusCode.Internal, "Technical Issue.. Please try after some time."));
                }
            }
        }
    }
}
