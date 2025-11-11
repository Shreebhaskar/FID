using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_VISITORS_VISA_APPLICATION_CHARACTOR_DECLARATION")]
    public class doVisitorsVisaApplicationCharactorDeclaration : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_CHARACTOR_DECLARATION_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_visa_application_charactor_declaration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long visitors_visa_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_MASTER_CHARACTER_DECLARATION_ID")]
        public long permit_master_character_declaration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DECLARATION")]
        public string declaration { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_MANDATORY")]
        public string is_mandatory { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DECLARATION_FOR_ID")]
        public int declaration_for_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DECLARATION_FOR_VALUE")]
        public string declaration_for_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
