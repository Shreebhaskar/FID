using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_CHARACTOR_DECLARATION_COMMENTS")]
   public class doCitizenshipApplicationCharactorDeclarationComments : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_CHARACTOR_DECLARATION_COMMENTS_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_charactor_declaration_comments_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DECLARATION_SOURCE_ID")]
        public long declaration_source_id  {get;set;} 
 
    } 
} 
