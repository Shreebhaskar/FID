using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICATION_ASSISTING_PERSON_DETAIL")]
    public class doImmigrationSearchApplicationAssistingPersonDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_ASSISTING_PERSON_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_application_assisting_person_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long immigration_search_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TYPE_OF_ASSISTING_ID")]
        public int type_of_assisting_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TYPE_OF_ASSISTING_VALUE")]
        public string type_of_assisting_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REGISTERED_BUSSINESS_NAME")]
        public string registered_bussiness_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FULL_NAME")]
        public string full_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_NUMBER")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BUSSINESS_ADDRESS_ID")]
        public long bussiness_address_id { get; set; }

    }
}
