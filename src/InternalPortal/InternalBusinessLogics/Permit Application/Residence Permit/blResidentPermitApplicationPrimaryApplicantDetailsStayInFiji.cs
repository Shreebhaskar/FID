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
    public class blResidentPermitApplicationPrimaryApplicantDetailsStayInFiji : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantDetailsStayInFiji(busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji abusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji) : base(abusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji)
        {
            ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji = abusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji { get; private set; }
    }
}
