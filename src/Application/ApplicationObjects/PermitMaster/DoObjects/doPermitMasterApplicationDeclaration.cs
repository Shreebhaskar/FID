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
    [ITGTable(TableName = "APP_PERMIT_MASTER_APPLICATION_DECLARATION")]
   public class doPermitMasterApplicationDeclaration : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_APPLICATION_DECLARATION_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_master_application_declaration_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_ID")]
        public long permit_master_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION")]
        public string declaration  {get;set;} 
 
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
        [ITGColumn(ColumnName = "DECLARATION_BY_ID")]
        public int declaration_by_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION_BY_VALUE")]
        public string declaration_by_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_MANDATORY")]
        public string is_mandatory  {get;set;} 
 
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
