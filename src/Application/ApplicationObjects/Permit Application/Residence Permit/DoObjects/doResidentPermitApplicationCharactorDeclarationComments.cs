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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_CHARACTOR_DECLARATION_COMMENTS")]
   public class doResidentPermitApplicationCharactorDeclarationComments : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_CHARACTOR_DECLARATION_COMMENTS_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_charactor_declaration_comments_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long resident_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "DECLARATION_SOURCE_ID")]
        public long declaration_source_id { get; set; }
    } 
} 
