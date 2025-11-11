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
    [ITGTable(TableName = "APP_PERMIT_MASTER_DOCUMENT")]
   public class doPermitMasterDocument : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_DOCUMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_master_document_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_ID")]
        public long permit_master_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_ID")]
        public int document_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_VALUE")]
        public string document_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICATION_TYPE_ID")]
        public int application_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICATION_TYPE_VALUE")]
        public string application_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXPEMPTED_FOR_QUALIFIED_EMPLOYER")]
        public string expempted_for_qualified_employer  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_MANDATORY")]
        public string is_mandatory  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_FOR_ID")]
        public int document_for_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_FOR_VALUE")]
        public string document_for_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_DEFAULT")]
        public string is_default  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "START_DATE")]
        public DateTime? start_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "END_DATE")]
        public DateTime? end_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
