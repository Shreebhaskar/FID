using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class busPermitMasterDocument : busBase
    {
        public busPermitMasterDocument()
        {
            idoBase = new cdoPermitMasterDocument();
            ilstbusPermitMasterDocumentEntity = new List<busPermitMasterDocumentEntity>();
        }

        [DataMember]
        public cdoPermitMasterDocument idoBase { get; set; }

        [DataMember]
        public List<busPermitMasterDocumentEntity> ilstbusPermitMasterDocumentEntity { get; set; }
    }
}
