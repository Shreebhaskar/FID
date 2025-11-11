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
    [ITGTable(TableName = "APP_PERMIT_MASTER_FEES_DETAIL")]
   public class doPermitMasterFeesDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_FEES_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_master_fees_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_FEES_ID")]
        public long permit_master_fees_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FEES_TYPE_ID")]
        public int fees_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FEES_TYPE_VALUE")]
        public string fees_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FEES_AMOUNT", Precision = 8, Scale  = 2)]
        public decimal fees_amount  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXPEMPTED_FOR_QUALIFIED_EMPLOYER")]
        public string expempted_for_qualified_employer  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
