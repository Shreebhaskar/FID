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
    public class blInvestorPermitApplicationFees : blBase
    {
        public blInvestorPermitApplicationFees(busInvestorPermitApplicationFees abusInvestorPermitApplicationFees) : base(abusInvestorPermitApplicationFees)
        {
            ibusInvestorPermitApplicationFees = abusInvestorPermitApplicationFees;
            iDLBase = new dlBase(abusInvestorPermitApplicationFees.idoBase);
        }
        [DataMember]
        public busInvestorPermitApplicationFees ibusInvestorPermitApplicationFees { get; private set; }

    }
}
