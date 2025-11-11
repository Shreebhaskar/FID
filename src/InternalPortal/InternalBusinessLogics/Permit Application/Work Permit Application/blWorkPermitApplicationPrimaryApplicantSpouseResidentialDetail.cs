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
    public class blWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail abusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail) : base(abusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = abusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail { get; private set; }
    }
}
