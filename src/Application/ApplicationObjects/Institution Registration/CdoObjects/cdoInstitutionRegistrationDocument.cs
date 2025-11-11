using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoInstitutionRegistrationDocument : doInstitutionRegistrationDocument
    {
        public cdoInstitutionRegistrationDocument()
        {
            document_type_id = EmployerRegistrationConstants.EmployerRegistration.document_type_id;
            document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
            isforForigner = false;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_status_description { get; set; }

        [DataMember]
        public string verified_by_full_name { get; set; }

        [DataMember]
        public bool isforForigner { get; set; }

        [DataMember]
        public long DMSFolderID { get; set; }

        [DataMember]
        public string str_expiry_comment { get; set; }
    }
}
