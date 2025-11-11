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
public class cdoInvestorPermitApplicationDocuments : doInvestorPermitApplicationDocuments 
   {
        public cdoInvestorPermitApplicationDocuments()
        {
            document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
            document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_for_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_type_description { get; set; }

        //[DataMember]
        //[ITGConfigValueDescription]
        //public string document_status_description { get; set; }
    }
}
