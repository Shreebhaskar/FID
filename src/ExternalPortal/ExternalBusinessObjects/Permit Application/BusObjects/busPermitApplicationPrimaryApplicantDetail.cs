using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitApplicationPrimaryApplicantDetail : busBase
    {
        public busPermitApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoPermitApplicationPrimaryApplicantDetail();
        }


        [DataMember]
        public cdoPermitApplicationPrimaryApplicantDetail idoBase { get; set; }
    }
}
