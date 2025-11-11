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
    public class blWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail(busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail abusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail) : base(abusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = abusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail { get; private set; }
    }
}
