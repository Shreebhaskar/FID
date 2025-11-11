using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBMSIntegrationBusinessLogic
{
    public static class Common
    {
        public static class IBMS_EndPoint
        {
            public const string authenticate = "IBMSServiceIntegration/token/authenticate";
            public const string getPermits = "IBMSServiceIntegration/api/getPermits";
            public const string getControversialList = "IBMSServiceIntegration/api/getControversialList";
            public const string checkPersonLeftCountry = "IBMSServiceIntegration/api/checkPersonLeftCountry";
            public const string getPassportList = "IBMSServiceIntegration/api/getPassportList";
            public const string getTravelHistory = "IBMSServiceIntegration/api/getTravelHistory";
            public const string createPermits = "IBMSServiceIntegration/api/createPermitApplication";
            public const string updatePermits = "IBMSServiceIntegration/api/createPermit";
        }


        public static class Constant
        {
            public const string status = "10";
            public const string transactionType = "20";
        }

    }
}
