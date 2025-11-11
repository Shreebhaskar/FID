using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoInvestorPermitApplicationDocumentsDetail : doInvestorPermitApplicationDocumentsDetail
    {
        public cdoInvestorPermitApplicationDocumentsDetail()
        {
            document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_status_description { get; set; }

        [DataMember]
        public string changed_by_full_name { get; set; }

        [DataMember]
        public string str_expiry_comment { get; set; }
    }
}
