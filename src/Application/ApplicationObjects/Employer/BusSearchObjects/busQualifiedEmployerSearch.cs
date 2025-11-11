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
    [ITGSearchBase(AliasName = "QE")]
    public partial class busQualifiedEmployerSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "QE.QUALIFIED_EMPLOYER_ID", Operator = "=")]
        public long qualified_employer_id { get; set; }
        [ITGSearchColumn(ColumnName = "QE.EMPLOYER_NAME", Operator = "LIKE")]
        public string employer_name { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "QE.REFERENCE_ID", Operator = "=")]
        public long reference_id { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "QE.BRN_NUMBER", Operator = "LIKE")]
        public string brn_number { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "QE.FROM_DATE", Operator = "=")]
        public DateTime? from_date { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "QE.TO_DATE", Operator = "=")]
        public DateTime? to_date { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "QE.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [DataMember]
        public bool istrSortOrder { get; set; }

        [DataMember]
        public string istrSortColumn { get; set; }

        public override string SearchQueryBase()
        {
            return @"select QE.QUALIFIED_EMPLOYER_ID,QE.EMPLOYER_NAME,QE.BRN_NUMBER,QE.REFERENCE_ID,QE.FROM_DATE,QE.TO_DATE,
[dbo].[GetConfigDescriptionValues](QE.status_id,QE.status_value)as STATUS_DESCRIPTION from APP_QUALIFIED_EMPLOYER QE with(nolock)";

        }
    }
    public partial class busQualifiedEmployerSearchResultSet : busResultSet
    {

        [DataMember]
        [ITGResultSetColumn(ColumnName = "QUALIFIED_EMPLOYER_ID")]
        public long qualified_employer_id { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMPLOYER_NAME")]
        public string employer_name { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "STATUS_DESCRIPTION")]
        public string status_description { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "BRN_NUMBER")]
        public string brn_number { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "FROM_DATE")]
        public DateTime from_date { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "TO_DATE")]
        public DateTime to_date { get; set; }

    }
}
