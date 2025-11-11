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
    public class cdoMProvince : doMProvince
    {
        public cdoMProvince()
        {
        }
        [DataMember]
        public int mislandid { get; set; }
    }
}
