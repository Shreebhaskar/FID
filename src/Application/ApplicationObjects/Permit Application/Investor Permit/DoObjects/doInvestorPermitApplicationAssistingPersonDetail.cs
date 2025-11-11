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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_ASSISTING_PERSON_DETAIL")]
   public class doInvestorPermitApplicationAssistingPersonDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_ASSISTING_PERSON_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_assisting_person_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long investor_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FULL_NAME")]
        public string full_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CONTACT_NUMBER")]
        public string contact_number  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PHOTO_FILE_ID")]
        public long photo_file_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SIGNATURE")]
        public string signature  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE")]
        public DateTime? date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_DECLARATION_DOCUMENT_FILE_ID")]
        public long person_declaration_document_file_id  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "IS_FILLED_BY")]
        public string is_filled_by { get; set; }

    } 
} 
