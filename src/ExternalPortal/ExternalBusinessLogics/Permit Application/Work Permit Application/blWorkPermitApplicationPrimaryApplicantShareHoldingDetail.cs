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
    public class blWorkPermitApplicationPrimaryApplicantShareHoldingDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantShareHoldingDetail(busWorkPermitApplicationPrimaryApplicantShareHoldingDetail abusWorkPermitApplicationPrimaryApplicantShareHoldingDetail) : base(abusWorkPermitApplicationPrimaryApplicantShareHoldingDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantShareHoldingDetail = abusWorkPermitApplicationPrimaryApplicantShareHoldingDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantShareHoldingDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantShareHoldingDetail ibusWorkPermitApplicationPrimaryApplicantShareHoldingDetail { get; private set; }
    }
}
