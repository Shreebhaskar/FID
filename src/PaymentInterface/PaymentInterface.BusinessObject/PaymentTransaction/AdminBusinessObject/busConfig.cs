
using Galaxy.BaseModules;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PayGalax.BusinessObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public class busConfig : busBase
    {
        public busConfig()
        {
            idoBase = new cdoConfig();
            ilstConfigValues = new List<busConfigValue>();
        }

        [DataMember]
        public cdoConfig idoBase { get; set; }
        
        [DataMember]
        [ITGChildBus(IsCollection = true, IsCasecadeSelect = true, IsCasecadeUpdate = true, IsCascadeDelete = true)]
        public List<busConfigValue> ilstConfigValues { get; set; }
    }
}
