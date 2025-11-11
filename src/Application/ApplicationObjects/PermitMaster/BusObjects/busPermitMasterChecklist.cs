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
    public class busPermitMasterChecklist : busBase
    {
        public busPermitMasterChecklist()
        {
            idoBase = new cdoPermitMasterChecklistEntity();
            ilstbusPermitMasterChecklistEntity = new List<busPermitMasterChecklistEntity>();
        }

        [DataMember]
        public cdoPermitMasterChecklistEntity idoBase { get; set; }

        [DataMember]
        public List<busPermitMasterChecklistEntity> ilstbusPermitMasterChecklistEntity { get; set; }
    }
}
