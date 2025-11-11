using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace PolicePortal.BusinessObject
{
    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "PPUD")]
    public partial class busPolicePortalSearch : busBaseSearch
    {       
        [DataMember]
        [ITGSearchColumn(ColumnName = "PPUD.APPLICANT_NAME", Operator = "LIKE")]
        public string applicant_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PPUD.APPLICANT_PASSPORT_NO", Operator = "=")]
        public string applicant_passport_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PPUD.APPLICANT_DATE_OF_BIRTH", Operator = "=")]
        public string applicant_date_of_birth_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "PPUD.applicant_date_of_birth", Operator = "<=")]
        public string applicant_date_of_birth_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PPUD.NATIONALITY_VALUE", Operator = "=")]
        public string nationality_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PPUD.UPLOADED_DOCUMENT_STATUS_VALUE", Operator = "=")]
        public string uploaded_document_status_value { get; set; }


        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"SELECT 
PPUD.POLICE_PORTAL_UPLOAD_DOCUMENT_ID,
PPUD.APPLICANT_NAME,
PPUD.APPLICANT_PASSPORT_NO,
PPUD.APPLICANT_DATE_OF_BIRTH,
PPUD.UPLOADED_DATE,
dbo.GetConfigDescriptionValues(PPUD.NATIONALITY_ID,PPUD.NATIONALITY_VALUE)NATIONALITY_DESCRIPTION,
dbo.GetConfigDescriptionValues(PPUD.UPLOADED_DOCUMENT_STATUS_ID,PPUD.UPLOADED_DOCUMENT_STATUS_VALUE)DOCUMENT_STATUS_DESCRIPTION,
dbo.GetUserFullNameByUserLoginId(PPUD.UPLOADED_BY) AS UPLOADE_BY_FULL_NAME
from APP_POLICE_PORTAL_UPLOAD_DOCUMENT PPUD WITH(NOLOCK)";

        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busPolicePortalSearchSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "POLICE_PORTAL_UPLOAD_DOCUMENT_ID")]
        public long police_portal_upload_document_id { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICANT_NAME")]
        public string applicant_name { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICANT_PASSPORT_NO")]
        public string applicant_passport_no { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICANT_DATE_OF_BIRTH")]
        public DateTime? applicant_date_of_birth { get; set; }

        [ITGResultSetColumn(ColumnName = "UPLOADED_DATE")]
        public DateTime? uploaded_date { get; set; }

        [ITGResultSetColumn(ColumnName = "NATIONALITY_DESCRIPTION")]
        public string nationality_description { get; set; }

        [ITGResultSetColumn(ColumnName = "DOCUMENT_STATUS_DESCRIPTION")]
        public string document_status_description { get; set; }

        [ITGResultSetColumn(ColumnName = "UPLOADE_BY_FULL_NAME")]
        public string uploade_by_full_name { get; set; }
    }
}
