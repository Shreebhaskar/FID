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
    public class blResidentPermitApplicationFees : blBase
    {
        public blResidentPermitApplicationFees(busResidentPermitApplicationFees abusResidentPermitApplicationFees) : base(abusResidentPermitApplicationFees)
        {
            ibusResidentPermitApplicationFees = abusResidentPermitApplicationFees;
            iDLBase = new dlBase(ibusResidentPermitApplicationFees.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationFees ibusResidentPermitApplicationFees { get; private set; }
    }
}
