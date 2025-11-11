using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace Master.BusinessObject
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_ADDRESS")]
    public class doAddress : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "ADDRESS_ID", IsPrimary = true, IsIdentity = true)]
        public long address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_TYPE_ID")]
        public int reference_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_TYPE_VALUE")]
        public string reference_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POST_BOX_NO_LOCATION")]
        public string post_box_no_location { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ADDRESS")]
        public string address { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COUNTRY_ID")]
        public int country_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COUNTRY_VALUE")]
        public string country_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COUNTRY")]
        public string country { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVINCE_ID")]
        public int province_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVINCE_VALUE")]
        public string province_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVINCE_STATE")]
        public string province_state { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ISLAND_ID")]
        public int island_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ISLAND_VALUE")]
        public string island_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ISLAND_DISTRICT")]
        public string island_district { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TIKINA_ID")]
        public int tikina_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TIKINA_VALUE")]
        public string tikina_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CITY_TOWN")]
        public string city_town { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CITY_VILLAGE_ID")]
        public int city_village_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CITY_VILLAGE_VALUE")]
        public string city_village_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LINE_1")]
        public string line_1 { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LINE_2")]
        public string line_2 { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LATITUDE")]
        public string latitude { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LONGITUDE")]
        public string longitude { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LINE_3")]
        public string line_3 { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "M_ISLAND_ID")]
        public long m_island_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "M_PROVINCE_ID")]
        public long m_province_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "M_TIKINA_ID")]
        public long m_tikina_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "M_VILLAGE_ID")]
        public long m_village_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "M_DIVISION_ID")]
        public long m_division_id { get; set; }

        


    }
}
