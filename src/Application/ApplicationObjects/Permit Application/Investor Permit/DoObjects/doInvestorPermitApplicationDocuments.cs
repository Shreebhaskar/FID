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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_DOCUMENTS")]
   public class doInvestorPermitApplicationDocuments : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_DOCUMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_document_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_application_id")]
        public long investor_permit_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_FOR_ID")]
        public int document_for_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FOR_VALUE")]
        public string document_for_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FOR_SOURCE_ID")]
        public long document_for_source_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_ID")]
        public int document_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_VALUE")]
        public string document_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_MANDATORY")]
        public string is_mandatory { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_MASTER_DOCUMENT_ID")]
        public long permit_master_document_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POLICE_PORTAL_DOCUMENT_ID")]
        public long police_portal_document_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_UPLOADED_FROM_PCC")]
        public string is_uploaded_from_pcc { get; set; }

    }
}
