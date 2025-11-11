using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICANT_TRAVEL_HISTORY_DETAILS")]
   public class doImmigrationSearchApplicantTravelHistoryDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICANT_TRAVEL_HISTORY_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_applicant_travel_history_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_ID")]
        public long immigration_search_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PASSPORT_NO")]
        public string passport_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ENTRY_DATE")]
        public DateTime? entry_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXIT_DATE")]
        public DateTime? exit_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NATIONALITY_ID")]
        public int nationality_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FLIGHT_NO_OR_SHIP_NO")]
        public string flight_no_or_ship_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DESTINATION_OR_ARRIVAL_FROM")]
        public string destination_or_arrival_from  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
