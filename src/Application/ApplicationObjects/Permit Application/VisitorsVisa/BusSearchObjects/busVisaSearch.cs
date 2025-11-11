using ApplicationConstants;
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
    [ITGSearchBase(AliasName = "AP")]
    public partial class busVisaSearch : busBaseSearch
    {
        private string _permit_no;
        private string _permit_ref_no;
        private string _application_no;
        private string _first_name;
        private string _passport_no;

        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.IBMS_PERMIT_REF_NO", Operator = "LIKE")]
        public string permit_no
        {
            get { return _permit_no; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._permit_no = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.PERMIT_NUMBER", Operator = "LIKE")]
        public string permit_ref_no
        {
            get { return _permit_ref_no; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._permit_ref_no = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "APA.PERMIT_APPLICATION_NO", Operator = "LIKE")]
        public string permit_application_no
        {
            get { return _application_no; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._application_no = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "CONCAT(AP.FIRST_NAME, ' ', AP.LAST_NAME)", Operator = "LIKE")]
        public string first_name { get; set; }
        
        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.PASSPORT_NO", Operator = "LIKE")]
        public string passport_no
        {
            get { return _passport_no; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._passport_no = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.PERMIT_TYPE_VALUE", Operator = "=")]
        public string permit_type_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.APPLICANT_TYPE_VALUE", Operator = "=")]
        public string applicant_type_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "REC.RECEIPT_DATE", Operator = ">=")]
        public string payment_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "REC.RECEIPT_DATE", Operator = "<=")]
        public string payment_date_to { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.VALID_FROM_DATE", Operator = ">=")]
        public string valid_from_date { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.VALID_TO_DATE", Operator = "<=")]
        public string valid_to_date { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.PERMIT_STATUS_VALUE", Operator = "=")]
        public string permit_status_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "APA.STATUS_VALUE", Operator = "=")]
        public string app_status_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.PERMIT_CATEGORY_VALUE", Operator = "=")]
        public string permit_category_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AP.APPLICATION_TYPE_VALUE", Operator = "=")]
        public string application_type_value { get; set; }


        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }
        public override string SearchQueryBase()
        {
            string permitAppStatus = $"'{PermitApplicationConstants.PermitApplication.approved_status_value}','{PermitApplicationConstants.PermitApplication.rejected_status_value}'";

            string search_qry = @"SELECT AP.VISA_ID,AP.PERMIT_NUMBER as PERMIT_NO, AP.PERMIT_NUMBER as PERMIT_REF_NO,APA.PERMIT_APPLICATION_NO,
            CONCAT( AP.FIRST_NAME,' ',AP.LAST_NAME) APPLICANT_NAME,PASSPORT_NO ,
            DBO.GETCONFIGDESCRIPTIONVALUES(AP.PERMIT_TYPE_ID,AP.PERMIT_TYPE_VALUE)PERMIT_TYPE ,
            DBO.GETCONFIGDESCRIPTIONVALUES(AP.APPLICANT_TYPE_ID,AP.APPLICANT_TYPE_VALUE) APPLICANT_TYPE,
            AP.VALID_FROM_DATE START_DATE, AP.VALID_TO_DATE END_DATE,REC.RECEIPT_DATE PAYMENT_DATE,REC.RECEIPT_NO,
            DBO.GETCONFIGDESCRIPTIONVALUES(AP.PERMIT_STATUS_ID,AP.PERMIT_STATUS_VALUE) PERMIT_STATUS,AP.PERMIT_STATUS_VALUE,
            DBO.GETCONFIGDESCRIPTIONVALUES(APA.STATUS_ID,APA.STATUS_VALUE) PERMIT_APPLICATION_STATUS,APA.STATUS_VALUE,
            DBO.GETCONFIGDESCRIPTIONVALUES(AP.APPLICATION_TYPE_ID,AP.APPLICATION_TYPE_VALUE) APPLICATION_TYPE,APA.PERMIT_APPLICATION_ID
            FROM APP_VISA AP WITH(NOLOCK)
JOIN APP_PERMIT_APPLICATION APA WITH(NOLOCK) ON APA.PERMIT_APPLICATION_ID = AP.PERMIT_APPLICATION_ID AND APA.STATUS_VALUE IN (" + permitAppStatus + @")
OUTER APPLY 
(
   	SELECT AR.RECEIPT_NO,AR.RECEIPT_DATE FROM APP_RECEIPT AR WITH(NOLOCK) WHERE AR.PERMIT_APPLICATION_ID = AP.PERMIT_APPLICATION_ID
) REC";

            return search_qry;
        }
    }
    public partial class busVisaSearchResultSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "VISA_ID")]
        public long visa_id { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_NO")]
        public string permit_no { get; set; }


        [ITGResultSetColumn(ColumnName = "PERMIT_REF_NO")]
        public string permit_ref_no { get; set; }


        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no { get; set; }


        [ITGResultSetColumn(ColumnName = "APPLICANT_NAME")]
        public string applicant_name { get; set; }


        [ITGResultSetColumn(ColumnName = "PASSPORT_NO")]
        public string passport_no { get; set; }


        [ITGResultSetColumn(ColumnName = "PERMIT_TYPE")]
        public string permit_type { get; set; }


        [ITGResultSetColumn(ColumnName = "APPLICATION_TYPE")]
        public string application_type { get; set; }


        [ITGResultSetColumn(ColumnName = "START_DATE")]
        public DateTime? start_date { get; set; }


        [ITGResultSetColumn(ColumnName = "END_DATE")]
        public DateTime? end_date { get; set; }


        [ITGResultSetColumn(ColumnName = "PAYMENT_DATE")]
        public DateTime? payment_date { get; set; }


        [ITGResultSetColumn(ColumnName = "RECEIPT_NO")]
        public string receipt_no { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_STATUS")]
        public string permit_status { get; set; }


        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_STATUS")]
        public string permit_application_status { get; set; }


        [ITGResultSetColumn(ColumnName = "APPLICANT_TYPE")]
        public string applicant_type { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_STATUS_VALUE")]
        public string permit_status_value { get; set; }

        [ITGResultSetColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

    }
}

