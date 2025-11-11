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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_REJECT_REASON")]
   public class doPermitApplicationRecommendationRejectReason : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_IREJECTD_REASON_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_irejectd_reason_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ID")]
        public long permit_application_recommendation_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REASON_ID")]
        public int reason_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REASON_VALUE")]
        public string reason_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_REASON")]
        public string other_reason { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SECTION_SUFFIX_1")]
        public string section_suffix_1 { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SECTION_SUFFIX_2")]
        public string section_suffix_2 { get;set;} 
 
    } 
} 
