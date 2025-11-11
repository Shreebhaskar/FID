using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Serialization;
using System.Text;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "IU")]
    public partial class busIndividualUserSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "IU.FIRST_NAME", Operator = "LIKE")]
        public string first_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IU.MIDDLE_NAME", Operator = "LIKE")]
        public string middle_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IU.LAST_NAME", Operator = "LIKE")]
        public string last_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IU.NATIONALITY_VALUE", Operator = "=")]
        public string nationality_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IU.GENDER_VALUE", Operator = "=")]
        public string gender_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IU.VERIFIED_EMAIL_ID", Operator = "LIKE")]
        public string email_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IU.NEW_MOBILE_NO", Operator = "LIKE")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IU.DATE_OF_BIRTH", Operator = "LIKE")]
        public DateTime? date_of_birth { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"select 
IU.INDIVIDUAL_USER_ID,
CONCAT(IU.FIRST_NAME,' ',IU.MIDDLE_NAME,' ',IU.LAST_NAME) INDIVIDUAL_USER_NAME,
IU.DATE_OF_BIRTH,
dbo.GetConfigDescriptionValues(IU.NATIONALITY_ID,IU.NATIONALITY_VALUE) NATIONALITY_DESCRIPTION, 
dbo.GetConfigDescriptionValues(IU.GENDER_ID, IU.GENDER_VALUE) GENDER_DESCRIPTION, 
IU.VERIFIED_EMAIL_ID EMAIL_ID,
case when (IU.NEW_MOBILE_NO is null or iu.NEW_MOBILE_NO ='') then iu.VERIFIED_MOBILE_NO else iu.NEW_MOBILE_NO end
CONTACT_NUMBER,
ISNULL(pa.TOTAL_APPLIED,0) as APPLIED_APPLICATION_COUNT
from APP_INDIVIDUAL_USER IU with(nolock)
LEFT OUTER JOIN 
    (SELECT COUNT(*) AS TOTAL_APPLIED,
        SUM(CASE WHEN PA.STATUS_VALUE not in  ('REJEC','APPRV') THEN 1 ELSE 0 END) AS TOTAL_PENDING,
        SUM(CASE WHEN PA.STATUS_VALUE = 'REJEC' THEN 1 ELSE 0 END) AS TOTAL_REJECTED,
        SUM(CASE WHEN PA.STATUS_VALUE = 'APPRV' THEN 1 ELSE 0 END) AS TOTAL_APPROVED,
		APPLIED_BY_SOURCE_ID,APPLIED_BY_VALUE
    FROM  APP_PERMIT_APPLICATION PA  with(nolock)
    GROUP BY APPLIED_BY_SOURCE_ID,APPLIED_BY_VALUE) pa on pa.APPLIED_BY_SOURCE_ID=IU.INDIVIDUAL_USER_ID
	and APPLIED_BY_VALUE='INDIL'";

        }
    }

    [Serializable]
    [DataContract]
    [ITGResultSetBase]
    public partial class busIndividualUserSearchSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "INDIVIDUAL_USER_ID")]
        public long individual_user_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "INDIVIDUAL_USER_NAME")]
        public string individual_user_name { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "NATIONALITY_DESCRIPTION")]
        public string nationality_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "GENDER_DESCRIPTION")]
        public string gender_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "CONTACT_NUMBER")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "APPLIED_APPLICATION_COUNT")]
        public int applied_application_count { get; set; }

    }
}
