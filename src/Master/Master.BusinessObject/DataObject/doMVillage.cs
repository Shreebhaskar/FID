using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Master.BusinessObject.DataObject
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "app_m_village")]
    public class doMVillage : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "M_VILLAGE_ID", IsPrimary = true, IsIdentity = true)]
        public long m_village_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "M_TIKINA_ID")]
        public long m_tikina_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VILLAGE_NAME")]
        public string village_name { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "M_PROVINCE_ID")]
        public long m_province_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "M_ISLAND_ID")]
        public long m_island_id { get; set; }

    }
}
