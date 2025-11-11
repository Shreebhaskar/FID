using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_INDIVIDUAL_REGISTRATION")]
    public class doIndividualRegistration : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INDIVIDUAL_REGISTRATION_ID", IsPrimary = true, IsIdentity = true)]
        public long individual_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INDIVIDUAL_USER_REF_NO")]
        public string individual_user_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FIRST_NAME")]
        public string first_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MIDDLE_NAME")]
        public string middle_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LAST_NAME")]
        public string last_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIONALITY_ID")]
        public int nationality_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MOBILE_NO")]
        public int mobile_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GENDER_ID")]
        public int gender_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GENDER_VALUE")]
        public string gender_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_SUBMITTED")]
        public string is_submitted { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
