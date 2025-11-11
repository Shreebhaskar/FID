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
    public class busPermitMasterCharacterDeclaration : busBase
    {
        public busPermitMasterCharacterDeclaration()
        {
            idoBase = new cdoPermitMasterCharacterDeclaration();
            ilstbusPermitMasterCharacterDeclarationEntity = new List<busPermitMasterCharacterDeclarationEntity>();
        }

        [DataMember]
        public cdoPermitMasterCharacterDeclaration idoBase { get; set; }

        [DataMember]
        public List<busPermitMasterCharacterDeclarationEntity> ilstbusPermitMasterCharacterDeclarationEntity { get; set; }
    }
}
