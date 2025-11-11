using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationConstants
{
    public static class AppealApplicationConstants
    {
        public static class AppealApplication
        {
            public const int applied_by_id = 4501;
            public const int application_status_id = 4502;
            
        }
        public static class AppealApplicationStatus
        {
            public const string Pending_Verification = "PEVER";
            public const string Pending_Approval = "PEAPP";
            public const string Approved = "APPRV";
            public const string Rejected = "REJEC";
        }
    }
}
