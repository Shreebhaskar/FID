using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
  

    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationFees : blBase
    {
        public blWorkPermitApplicationFees(busWorkPermitApplicationFees abusWorkPermitApplicationFees) : base(abusWorkPermitApplicationFees)
        {
            ibusWorkPermitApplicationFees = abusWorkPermitApplicationFees;
            iDLBase = new dlBase(abusWorkPermitApplicationFees.idoBase);
        }
        [DataMember]
        public busWorkPermitApplicationFees ibusWorkPermitApplicationFees { get; private set; }

    }
}
