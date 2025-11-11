using Galaxy.BaseObjects;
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
    [ITGTable(TableName = "APP_VISITORS_PERMIT_ENTENSION_MEDICAL_DETAIL")]
    public class doVisitorsPermitEntensionMedicalDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "VISITORS_PERMIT_ENTENSION_FINANCIAL_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_permit_entension_application_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long visitors_visa_application_primary_applicant_detail_id { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "HOSPITAL_ADDRESS_ID")]
        public long hospital_address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "HOSPITAL_NAME")]
        public string hospital_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NAME_OF_PRACTITIONER")]
        public string name_of_practitioner { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MEDICAL_CONDITION_OF_APPLICANT")]
        public string medical_condition_of_applicant { get; set; }
    }
}
