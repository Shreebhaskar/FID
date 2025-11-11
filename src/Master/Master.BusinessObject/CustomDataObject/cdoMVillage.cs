using Master.BusinessObject.DataObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Master.BusinessObject.CustomDataObject
{
    [DataContract]
    [Serializable]
    public class cdoMVillage : doMVillage
    {
        public cdoMVillage()
        {

        }
        //[DataMember]
        //public long m_province_id { get; set; }
        //[DataMember]
        //public long m_island_id { get; set; }
        [DataMember]
        public string m_province_name { get; set; }
        [DataMember]
        public string m_island_name { get; set; }
        [DataMember]
        public string m_tikina_name { get; set; }
    }
}

