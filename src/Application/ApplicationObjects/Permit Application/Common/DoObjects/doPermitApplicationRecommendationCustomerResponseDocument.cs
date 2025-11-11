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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT")]
   public class doPermitApplicationRecommendationCustomerResponseDocument : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_customer_response_document_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_ID")]
        public long permit_application_recommendation_customer_response_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_ID")]
        public int document_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_VALUE")]
        public string document_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_DOCUMENT_ID")]
        public long permit_master_document_id  {get;set;} 
 
    } 
} 
