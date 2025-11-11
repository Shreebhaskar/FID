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
    public class blWorkPermitApplicationLocalPersonAndPositionDetail : blBase
    {
        public blWorkPermitApplicationLocalPersonAndPositionDetail(busWorkPermitApplicationLocalPersonAndPositionDetail abusWorkPermitApplicationLocalPersonAndPositionDetail) : base(abusWorkPermitApplicationLocalPersonAndPositionDetail)
        {
            ibusWorkPermitApplicationLocalPersonAndPositionDetail = abusWorkPermitApplicationLocalPersonAndPositionDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationLocalPersonAndPositionDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationLocalPersonAndPositionDetail ibusWorkPermitApplicationLocalPersonAndPositionDetail { get; private set; }
    }
}
