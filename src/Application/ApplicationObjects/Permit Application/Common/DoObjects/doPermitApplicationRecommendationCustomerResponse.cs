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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE")]
   public class doPermitApplicationRecommendationCustomerResponse : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_customer_response_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ONHOLD_ID")]
        public long permit_application_recommendation_onhold_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CONDITIONAL_APPROVE_ID")]
        public long permit_application_recommendation_conditional_approve_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CUSTOMER_RESPONSE")]
        public string customer_response  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;} 
 
    } 
} 
