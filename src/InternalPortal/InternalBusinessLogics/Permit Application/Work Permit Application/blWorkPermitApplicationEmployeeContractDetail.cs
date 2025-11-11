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
    public class blWorkPermitApplicationEmployeeContractDetail : blBase
    {
        public blWorkPermitApplicationEmployeeContractDetail(busWorkPermitApplicationEmployeeContractDetail abusWorkPermitApplicationEmployeeContractDetail) : base(abusWorkPermitApplicationEmployeeContractDetail)
        {
            ibusWorkPermitApplicationEmployeeContractDetail = abusWorkPermitApplicationEmployeeContractDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployeeContractDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployeeContractDetail ibusWorkPermitApplicationEmployeeContractDetail { get; private set; }
    }
}
