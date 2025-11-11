

using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "AE")]
    public partial class busExemptionSearchInternal : busBaseSearch
    {
        private string _ibms_exemption_ref_no;
        private string _exemption_number;
        private string _application_no;
        private string _first_name;
        private string _passport_no;

        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.IBMS_EXEMPTION_REF_NO", Operator = "LIKE")]
        public string ibms_exemption_ref_no
        {
            get { return _ibms_exemption_ref_no; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._ibms_exemption_ref_no = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.EXEMPTION_NUMBER", Operator = "LIKE")]
        public string exemption_number
        {
            get { return _exemption_number; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._exemption_number = "%" + value + "%";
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
        [ITGSearchColumn(ColumnName = "AE.FIRST_NAME", Operator = "LIKE")]
        public string first_name
        {
            get { return _first_name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._first_name = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.PASSPORT_NO", Operator = "LIKE")]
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
        [ITGSearchColumn(ColumnName = "AE.EXEMPTION_TYPE_VALUE", Operator = "=")]
        public string exemption_type_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.APPLICANT_TYPE_VALUE", Operator = "=")]
        public string applicant_type_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "REC.RECEIPT_DATE", Operator = ">=")]
        public string payment_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "REC.RECEIPT_DATE", Operator = "<=")]
        public string payment_date_to { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.VALID_FROM_DATE", Operator = ">=")]
        public string valid_from_date { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.VALID_TO_DATE", Operator = "<=")]
        public string valid_to_date { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.EXEMPTION_STATUS_VALUE", Operator = "=")]
        public string exemption_status_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "APA.STATUS_VALUE", Operator = "=")]
        public string app_status_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.EXEMPTION_CATEGORY_VALUE", Operator = "=")]
        public string exemption_category_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.APPLICATION_TYPE_VALUE", Operator = "=")]
        public string application_type_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "APA.APPLIED_FOR_EMPLOYER_ID", Operator = "=")]
        public long applied_for_employer_id { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "APA.APPLIED_BY_SOURCE_ID", Operator = "=")]
        public long applied_by_source_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AE.ALREADY_HAVING_PERMIT", Operator = "=")]
        public string already_having_permit { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }
        public override string SearchQueryBase()
        {
            string permitAppStatus =
                $"'"
                +
                $"{PermitApplicationConstants.PermitApplication.approved_status_value}"
                +
                 $"','"
                +
                $"{PermitApplicationConstants.PermitApplication.rejected_status_value}"
                +
                $"','"
                +
                $"{PermitApplicationConstants.PermitApplication.approved_on_condition_status_value}'";

            string search_qry = @"SELECT 
            AE.EXEMPTION_ID,
			AE.EXEMPTION_NUMBER EXEMPTION_NUMBER,
			AE.IBMS_EXEMPTION_REF_NO IBMS_EXEMPTION_REF_NO,
			APA.PERMIT_APPLICATION_NO,
            CONCAT( AE.FIRST_NAME,' ',AE.LAST_NAME) APPLICANT_NAME,
			PASSPORT_NO ,
			DBO.GETCONFIGDESCRIPTIONVALUES(AE.EXEMPTION_TYPE_ID,AE.EXEMPTION_TYPE_VALUE) AS EXEMPTION_TYPE,
			DBO.GETCONFIGDESCRIPTIONVALUES(AE.APPLICATION_TYPE_ID,AE.APPLICATION_TYPE_VALUE) APPLICATION_TYPE,
			AE.VALID_FROM_DATE START_DATE,
			AE.VALID_TO_DATE END_DATE,
			REC.RECEIPT_DATE PAYMENT_DATE,
			REC.RECEIPT_NO,
            DBO.GETCONFIGDESCRIPTIONVALUES(AE.EXEMPTION_STATUS_ID,AE.EXEMPTION_STATUS_VALUE) EXEMPTION_STATUS,
            DBO.GETCONFIGDESCRIPTIONVALUES(APA.STATUS_ID,APA.STATUS_VALUE) PERMIT_APPLICATION_STATUS,
            DBO.GETCONFIGDESCRIPTIONVALUES(AE.APPLICANT_TYPE_ID,AE.APPLICANT_TYPE_VALUE) APPLICANT_TYPE,
			APA.PERMIT_APPLICATION_ID,
	         AE.EXEMPTION_STATUS_VALUE PERMIT_STATUS_VALUE,
			 AE.ALREADY_HAVING_PERMIT
            FROM APP_EXEMPTION AE WITH(NOLOCK)
            JOIN APP_PERMIT_APPLICATION APA WITH(NOLOCK) ON APA.PERMIT_APPLICATION_ID = AE.PERMIT_APPLICATION_ID AND  APA.STATUS_VALUE IN (" + permitAppStatus + @")
            OUTER APPLY 
            (
            	SELECT AR.RECEIPT_NO,AR.RECEIPT_DATE FROM APP_RECEIPT AR WITH(NOLOCK) WHERE AR.PERMIT_APPLICATION_ID = AE.PERMIT_APPLICATION_ID
            ) REC";

            return search_qry;
        }
    }
    public partial class busExemptionSearchInternalResultSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "EXEMPTION_ID")]
        public long exemption_id { get; set; }
        [ITGResultSetColumn(ColumnName = "EXEMPTION_NUMBER")]
        public string exemption_number { get; set; }
        [ITGResultSetColumn(ColumnName = "IBMS_EXEMPTION_REF_NO")]
        public string ibms_exemption_ref_no { get; set; }
        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no { get; set; }
        [ITGResultSetColumn(ColumnName = "APPLICANT_NAME")]
        public string applicant_name { get; set; }
        [ITGResultSetColumn(ColumnName = "PASSPORT_NO")]
        public string passport_no { get; set; }
        [ITGResultSetColumn(ColumnName = "EXEMPTION_TYPE")]
        public string exemption_type { get; set; }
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

        [ITGResultSetColumn(ColumnName = "EXEMPTION_STATUS")]
        public string exemption_status { get; set; }
        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_STATUS")]
        public string permit_application_status { get; set; }
        [ITGResultSetColumn(ColumnName = "APPLICANT_TYPE")]
        public string applicant_type { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }
        [ITGResultSetColumn(ColumnName = "PERMIT_STATUS_VALUE")]
        public string permit_status_value { get; set; }

        [ITGResultSetColumn(ColumnName = "ALREADY_HAVING_PERMIT")]
        public string already_having_permit { get; set; }


    }
}

