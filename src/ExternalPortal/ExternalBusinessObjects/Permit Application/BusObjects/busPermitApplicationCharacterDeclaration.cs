using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitApplicationCharacterDeclaration : busBase
    {
        public busPermitApplicationCharacterDeclaration()
        {
            idoBase = new cdoPermitApplicationCharacterDeclaration();
        }


        [DataMember]
        public cdoPermitApplicationCharacterDeclaration idoBase { get; set; }
    }
}
