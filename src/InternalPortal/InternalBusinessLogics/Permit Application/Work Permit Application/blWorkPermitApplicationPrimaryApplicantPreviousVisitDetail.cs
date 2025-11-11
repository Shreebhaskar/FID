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
    public class blWorkPermitApplicationPrimaryApplicantPreviousVisitDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantPreviousVisitDetail(busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail abusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail) : base(abusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = abusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail { get; private set; }
    }
}
