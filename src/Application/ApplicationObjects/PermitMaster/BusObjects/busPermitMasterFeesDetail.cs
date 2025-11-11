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
    public class busPermitMasterFeesDetail : busBase
    {
        public busPermitMasterFeesDetail()
        {
            idoBase = new cdoPermitMasterFeesDetail();
            ilstbusPermitMasterFeesEntity = new List<busPermitMasterFeesEntity>();
        }

        [DataMember]
        public cdoPermitMasterFeesDetail idoBase { get; set; }

        [DataMember]
        public List<busPermitMasterFeesEntity> ilstbusPermitMasterFeesEntity { get; set; }
    }
}
