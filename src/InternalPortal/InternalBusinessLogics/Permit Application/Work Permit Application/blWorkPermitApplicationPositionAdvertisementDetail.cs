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
    public class blWorkPermitApplicationPositionAdvertisementDetail : blBase
    {
        public blWorkPermitApplicationPositionAdvertisementDetail(busWorkPermitApplicationPositionAdvertisementDetail abusWorkPermitApplicationPositionAdvertisementDetail) : base(abusWorkPermitApplicationPositionAdvertisementDetail)
        {
            ibusWorkPermitApplicationPositionAdvertisementDetail = abusWorkPermitApplicationPositionAdvertisementDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPositionAdvertisementDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPositionAdvertisementDetail ibusWorkPermitApplicationPositionAdvertisementDetail { get; private set; }
    }
}
