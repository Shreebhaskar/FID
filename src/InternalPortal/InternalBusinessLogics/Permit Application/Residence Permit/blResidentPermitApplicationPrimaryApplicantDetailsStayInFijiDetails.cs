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
    public class blResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails(busResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails abusResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails) : base(abusResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails)
        {
            ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails = abusResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails { get; private set; }
    }
}
