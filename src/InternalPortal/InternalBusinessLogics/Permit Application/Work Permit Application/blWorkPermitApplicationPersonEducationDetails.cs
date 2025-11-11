using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPersonEducationDetails : blBase
    {
        public blWorkPermitApplicationPersonEducationDetails(busWorkPermitApplicationPersonEducationDetails abusWorkPermitApplicationPersonEducationDetails) : base(abusWorkPermitApplicationPersonEducationDetails)
        {
            ibusWorkPermitApplicationPersonEducationDetails = abusWorkPermitApplicationPersonEducationDetails;
            iDLBase = new dlBase(abusWorkPermitApplicationPersonEducationDetails.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPersonEducationDetails ibusWorkPermitApplicationPersonEducationDetails { get; private set; }
    }
}
