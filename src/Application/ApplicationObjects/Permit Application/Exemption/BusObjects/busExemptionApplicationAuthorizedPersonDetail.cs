using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Master.Entity;

namespace ApplicationObjects
{

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationAuthorizedPersonDetail : busBase
    {
        public busExemptionApplicationAuthorizedPersonDetail()
        {
            idoBase = new cdoExemptionApplicationAuthorizedPersonDetail();
            ientBusinessorResidentialAddress = new entAddress();
            ientCorrespondenceAddress = new entAddress();
        }
        [DataMember]
        public cdoExemptionApplicationAuthorizedPersonDetail idoBase { get; set; }
        [DataMember]
        public entAddress ientBusinessorResidentialAddress { get; set; }
    [DataMember]
        public entAddress ientCorrespondenceAddress { get; set; }
    }
}
