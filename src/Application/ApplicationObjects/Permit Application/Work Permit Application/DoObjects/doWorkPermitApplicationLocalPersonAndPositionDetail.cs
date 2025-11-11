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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_LOCAL_PERSON_AND_POSITION_DETAIL")]
    public class doWorkPermitApplicationLocalPersonAndPositionDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_LOCAL_PERSON_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_local_person_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_ID")]
        public long work_permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NAME")]
        public string name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POSITION")]
        public string position { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_NO")]
        public string contact_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROOF_DOCUMENT_ID")]
        public long proof_document_id { get; set; }
    }
}
