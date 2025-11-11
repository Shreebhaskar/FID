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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_FEES")]
   public class doResidentPermitApplicationFees : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_FEES_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_fees_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_ID")]
        public long resident_permit_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_MASTER_FEES_DETAIL_ID")]
        public long permit_master_fees_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FEE_AMOUNT", Precision = 8, Scale  = 2)]
        public decimal fee_amount  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TAX_PERCENTAGE", Precision = 5, Scale  = 2)]
        public decimal tax_percentage  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TAX_AMOUNT", Precision = 18, Scale  = 2)]
        public decimal tax_amount  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TOTAL_FEE", Precision = 18, Scale  = 2)]
        public decimal total_fee  {get;set;} 
 
    } 
} 
