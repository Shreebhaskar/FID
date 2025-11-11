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
    [ITGTable(TableName = "APP_INSTITUTION_REGISTRATION_SEARCH")]
    public class doInstitutionRegistrationSearch : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_SEARCH_ID", IsPrimary = true, IsIdentity = true)]
        public long institution_registration_search_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_ID")]
        public long institution_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SEARCH_DATETIME")]
        public DateTime? search_datetime { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INTERNAL_REGISTRATION_STATUS_ID")]
        public int internal_registration_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INTERNAL_REGISTRATION_STATUS_VALUE")]
        public string internal_registration_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
