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
    [ITGTable(TableName = "APP_INSTITUTION_REGISTRATION_DOCUMENT_REJECTION_REASON")]
    public class doInstitutionRegistrationDocumentRejectionReason : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_DOCUMENT_REJECTION_REASON_ID", IsPrimary = true, IsIdentity = true)]
        public long institution_registration_document_rejection_reason_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_DOCUMENT_ID")]
        public long institution_registration_document_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_ID")]
        public int reason_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_VALUE")]
        public string reason_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_REASON")]
        public string other_reason { get; set; }

    }
}
