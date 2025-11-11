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
    public class blWorkPermitApplicationPersonPreviousEmployment : blBase
    {
        public blWorkPermitApplicationPersonPreviousEmployment(busWorkPermitApplicationPersonPreviousEmployment abusWorkPermitApplicationPersonPreviousEmployment) : base(abusWorkPermitApplicationPersonPreviousEmployment)
        {
            ibusWorkPermitApplicationPersonPreviousEmployment = abusWorkPermitApplicationPersonPreviousEmployment;
            iDLBase = new dlBase(abusWorkPermitApplicationPersonPreviousEmployment.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPersonPreviousEmployment ibusWorkPermitApplicationPersonPreviousEmployment { get; private set; }
    }
}
