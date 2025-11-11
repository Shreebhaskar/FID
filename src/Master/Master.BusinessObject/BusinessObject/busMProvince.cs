using Galaxy.BaseObjects;
using Master.BusinessObject.CustomDataObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Master.BusinessObject
{
    public partial class busMProvince : busBase
    {
        public busMProvince()
        {
            idoBase = new cdoMProvince();
          //  ibusMProvinceIslandLink = new busMProvinceIslandLink();
           // ilstbusMProvinceIslandLinks = new List<busMProvinceIslandLink>();
        }
       [DataMember]
        public cdoMProvince idoBase { get; set; }
       // [DataMember]
        //public busMProvinceIslandLink ibusMProvinceIslandLink { get; set; }
      //  [DataMember]
       // public List<busMProvinceIslandLink> ilstbusMProvinceIslandLinks { get; set; }
    }
}
