using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_EXEMPTION_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON")]
   public class doExemptionApplicationDocumentDetailRejectionReason : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_DOCUMENT_DETAIl_REJECTION_REASON_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_application_document_detail_rejection_reason_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_DOCUMENT_DETAIL_ID")]
        public long exemption_application_document_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REASON_ID")]
        public int reason_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REASON_VALUE")]
        public string reason_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked  {get;set;} 
 
    } 
} 
