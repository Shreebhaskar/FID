
using Galaxy.BaseModules;
using Galaxy.BaseObjects;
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
    public class busConfigValue : busBase
    {
        public busConfigValue()
        {
            idoBase = new cdoConfigValue();
            ilstConfigMetaData = new List<busConfigMetaData>();
        }

        [DataMember]
        public cdoConfigValue idoBase { get; set; }
        [DataMember]
        public List<busConfigMetaData> ilstConfigMetaData { get; set; }

        [DataMember]
        public string teamBranches { get; set; }
        [DataMember]
        public string teamstatus { get; set; }
       
    }
}
