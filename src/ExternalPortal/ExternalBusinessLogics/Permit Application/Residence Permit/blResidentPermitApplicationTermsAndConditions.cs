using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics.Permit_Application.Residence_Permit
{

    [DataContract]
    [Serializable]
    public class blResidentPermitApplicationTermsAndConditions : blBase
    {
        public blResidentPermitApplicationTermsAndConditions(busResidentPermitApplicationTermsAndConditions abusResidentPermitApplicationTermsAndConditions) : base(abusResidentPermitApplicationTermsAndConditions)
        {
            ibusResidentPermitApplicationTermsAndConditions = abusResidentPermitApplicationTermsAndConditions;
            iDLBase = new dlBase(abusResidentPermitApplicationTermsAndConditions.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationTermsAndConditions ibusResidentPermitApplicationTermsAndConditions { get; private set; }

    }
}
