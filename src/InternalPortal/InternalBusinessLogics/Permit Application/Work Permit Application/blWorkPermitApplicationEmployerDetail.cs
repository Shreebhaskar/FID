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
    public class blWorkPermitApplicationEmployerDetail : blBase
    {
        public blWorkPermitApplicationEmployerDetail(busWorkPermitApplicationEmployerDetail abusWorkPermitApplicationEmployerDetail) : base(abusWorkPermitApplicationEmployerDetail)
        {
            ibusWorkPermitApplicationEmployerDetail = abusWorkPermitApplicationEmployerDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployerDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployerDetail ibusWorkPermitApplicationEmployerDetail { get; private set; }
    }
}
