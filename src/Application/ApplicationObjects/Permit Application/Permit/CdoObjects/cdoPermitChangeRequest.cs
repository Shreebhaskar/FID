using ApplicationConstants;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoPermitChangeRequest : doPermitChangeRequest
    {
        public cdoPermitChangeRequest() 
        {
            natioanlity_id = MasterConstants.nationality_id;
            permit_type_id = PermitApplicationConstants.PermitApplication.permit_type_id;
            permit_category_id = PermitApplicationConstants.PermitApplication.permit_category_id;
            permit_status_id = PermitApplicationConstants.PermitApplication.permit_status_id;
            gender_id = MasterConstants.gender_id;
            application_type_id = PermitApplicationConstants.PermitApplication.application_type_id;
            applicant_type_id = PermitApplicationConstants.PermitApplication.document_for_id;
            is_status_updated = MasterConstants.NoConst;
            request_status_id = PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_ID;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string natioanlity_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_category_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_type_description { get; set; }
        [DataMember]
        public string request_by_full_name { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string application_type_description { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string applicant_type_description { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string request_status_description { get; set; }

        [DataMember]
        public string permit_application_no { get; set; }
        [DataMember]
        public string permit_application_status { get; set; }

        [DataMember]
        public string permit_application_status_value { get; set; }
    }
}
