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
    public class blWorkPermitApplicationInformation : blBase
    {
        public blWorkPermitApplicationInformation(busWorkPermitApplication abusWorkPermitApplication) : base(abusWorkPermitApplication)
        {
            ibusWorkPermitApplication = abusWorkPermitApplication;
            iDLBase = new dlBase(abusWorkPermitApplication.idoBase);
        }

        [DataMember]
        public busWorkPermitApplication ibusWorkPermitApplication { get; private set; }
    }
}
