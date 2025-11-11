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
    [ITGTable(TableName = "APP_EXEMPTION_APPLICATION_DECLARATION")]
   public class doExemptionApplicationDeclaration : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_DECLARATION_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_application_declaration_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_APPLICATION_DECLARATION_ID")]
        public long permit_master_application_declaration_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION")]
        public string declaration  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_MANDATORY")]
        public string is_mandatory  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_DOCUMENT_REQUIRED")]
        public string is_document_required  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_APPLICATION_DECLARATION")]
        public string is_application_declaration  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION_CODE")]
        public string declaration_code  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long exemption_application_primary_applicant_detail_id  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "DECLARATION_FOR_ID")]
        public int declaration_for_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DECLARATION_FOR_VALUE")]
        public string declaration_for_value { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "DECLARATION_SOURCE_ID")]
        public long declaration_source_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }



    }
} 
