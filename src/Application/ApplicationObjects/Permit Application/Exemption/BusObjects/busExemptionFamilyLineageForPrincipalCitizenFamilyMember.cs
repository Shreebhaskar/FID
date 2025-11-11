using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{

    [DataContract]
    [Serializable]
    public partial class busExemptionFamilyLineageForPrincipalCitizenFamilyMember : busBase
    {
        public busExemptionFamilyLineageForPrincipalCitizenFamilyMember()
        {
            idoBase = new cdoExemptionFamilyLineageForPrincipalCitizenFamilyMember();
        }
        [DataMember]
        public cdoExemptionFamilyLineageForPrincipalCitizenFamilyMember idoBase { get; set; }
    }
}
