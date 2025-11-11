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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_CHARACTOR_DECLARATION")]
   public class doResidentPermitApplicationCharactorDeclaration : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_CHARACTOR_DECLARATION_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_charactor_declaration_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION_SOURCE_ID")]
        public long declaration_source_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_CHARACTER_DECLARATION_ID")]
        public long permit_master_character_declaration_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION")]
        public string declaration  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_MANDATORY")]
        public string is_mandatory  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION_FOR_ID")]
        public int declaration_for_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION_FOR_VALUE")]
        public string declaration_for_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION_TYPE_ID")]
        public int declaration_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION_TYPE_VALUE")]
        public string declaration_type_value  {get;set;} 
 
    } 
} 
