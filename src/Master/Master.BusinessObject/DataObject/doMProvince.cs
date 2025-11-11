using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Master.BusinessObject
{

    [DataContract]
    [Serializable]
    [ITGTable(TableName = "app_m_province")]
    public class doMProvince : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "M_PROVINCE_ID", IsPrimary = true, IsIdentity = true)]
        public long m_province_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVINCE_NAME")]
        public string province_name { get; set; }

    }
}
