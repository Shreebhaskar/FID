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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_EMPLOYED_PERSON_DETAIL")]
   public class doInvestorPermitApplicationEmployedPersonDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_EMPLOYED_PERSON_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_employed_person_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_COMPANY_DETAIL_ID")]
        public long investor_permit_application_company_detail_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMPLOYED_PERSON_NAME")]
        public string employed_person_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMPLOYED_PERSON_POSITION")]
        public string employed_person_position  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_LOCAL")]
        public string is_local  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_EXPATRIATE")]
        public string is_expatriate  {get;set;} 
 
    } 
} 
