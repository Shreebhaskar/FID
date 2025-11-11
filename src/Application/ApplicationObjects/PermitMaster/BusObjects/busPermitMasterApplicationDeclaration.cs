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
    public class busPermitMasterApplicationDeclaration : busBase
    {
        public busPermitMasterApplicationDeclaration()
        {
            idoBase = new cdoPermitMasterApplicationDeclaration();
            ilstbusPermitMasterApplicationDeclarationEntity = new List<busPermitMasterApplicationDeclarationEntity>();
        }

        [DataMember]
        public cdoPermitMasterApplicationDeclaration idoBase { get; set; }

        [DataMember]
        public List<busPermitMasterApplicationDeclarationEntity> ilstbusPermitMasterApplicationDeclarationEntity { get; set; }
    }
}
