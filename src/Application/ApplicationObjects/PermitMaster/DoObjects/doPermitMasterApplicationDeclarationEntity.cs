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
    [ITGTable(TableName = "APP_PERMIT_MASTER_APPLICATION_DECLARATION_ENTITY")]
   public class doPermitMasterApplicationDeclarationEntity : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_APPLICATION_DECLARATION_ENTITY_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_master_application_declaration_entity_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_APPLICATION_DECLARATION_ID")]
        public long permit_master_application_declaration_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ENTITY_TYPE_ID")]
        public int entity_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ENTITY_TYPE_VALUE")]
        public string entity_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ADDD")]
        public string addd  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REMOVE")]
        public string remove  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
