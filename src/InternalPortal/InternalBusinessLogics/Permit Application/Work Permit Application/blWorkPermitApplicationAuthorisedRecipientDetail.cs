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
    public class blWorkPermitApplicationAuthorisedRecipientDetail : blBase
    {
        public blWorkPermitApplicationAuthorisedRecipientDetail(busWorkPermitApplicationAuthorisedRecipientDetail abusWorkPermitApplicationAuthorisedRecipientDetail) : base(abusWorkPermitApplicationAuthorisedRecipientDetail)
        {
            ibusWorkPermitApplicationAuthorisedRecipientDetail = abusWorkPermitApplicationAuthorisedRecipientDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationAuthorisedRecipientDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationAuthorisedRecipientDetail ibusWorkPermitApplicationAuthorisedRecipientDetail { get; private set; }
    }
}
