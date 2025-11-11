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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_ASSURED_INCOME_DETAILS")]
   public class doResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_ASSURED_INCOME_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_primary_applicant_assured_income_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long resident_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SOURCE_OF_ASSURED_INCOME")]
        public string source_of_assured_income  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "AMOUNT", Precision = 18, Scale  = 0)]
        public decimal amount  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TRANSFER_FREQUENCY_ID")]
        public int transfer_frequency_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TRANSFER_FREQUENCY_VALUE")]
        public string transfer_frequency_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "AMOUNT_TO_BE_TRANSFERRED")]
        public string amount_to_be_transferred  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RECEIVING_FUNDS_IN_FIJI")]
        public string receiving_funds_in_fiji  {get;set;} 
 
    } 
} 
