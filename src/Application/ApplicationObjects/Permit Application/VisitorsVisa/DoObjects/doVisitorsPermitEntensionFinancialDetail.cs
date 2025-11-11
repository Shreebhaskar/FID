using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_VISITORS_PERMIT_ENTENSION_FINANCIAL_DETAIL")]
   public class doVisitorsPermitEntensionFinancialDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_PERMIT_ENTENSION_FINANCIAL_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_permit_entension_financial_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long visitors_visa_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FINANCIAL_DATAILS_ID")]
        public int financial_datails_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FINANCIAL_DATAILS_VALUE")]
        public string financial_datails_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_SUPPORT_BY_SOMEONE")]
        public string is_support_by_someone  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_NAME")]
        public string person_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FAMILY_NAME")]
        public string family_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_ID")]
        public int relationship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_VALUE")]
        public string relationship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_FINANCIAL_SUPPORT_ID")]
        public int type_of_financial_support_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_FINANCIAL_SUPPORT_VALUE")]
        public string type_of_financial_support_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_RELATIONSHIP")]
        public string other_relationship { get; set; }



        [DataMember]
        [ITGColumn(ColumnName = "OTHER_FINANCIAL_DATAILS")]
        public string other_financial_datails { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VALID_SPONSER_ID")]
        public string valid_sponser_id { get; set; }

    }
} 
