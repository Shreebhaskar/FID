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
    public class blResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails(busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails abusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails) : base(abusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails)
        {
            ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails = abusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails { get; private set; }

    }
}
