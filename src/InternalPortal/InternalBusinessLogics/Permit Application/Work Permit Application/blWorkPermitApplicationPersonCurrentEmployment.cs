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
    public class blWorkPermitApplicationPersonCurrentEmployment : blBase
    {
        public blWorkPermitApplicationPersonCurrentEmployment(busWorkPermitApplicationPersonCurrentEmployment abusWorkPermitApplicationPersonCurrentEmployment) : base(abusWorkPermitApplicationPersonCurrentEmployment)
        {
            ibusWorkPermitApplicationPersonCurrentEmployment = abusWorkPermitApplicationPersonCurrentEmployment;
            iDLBase = new dlBase(abusWorkPermitApplicationPersonCurrentEmployment.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPersonCurrentEmployment ibusWorkPermitApplicationPersonCurrentEmployment { get; private set; }
    }
}
