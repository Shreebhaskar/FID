using Galaxy.BaseObjects;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationAuthorizedPersonDetail : busBase
    {
        public busInvestorPermitApplicationAuthorizedPersonDetail()
        {
            idoBase = new cdoInvestorPermitApplicationAuthorizedPersonDetail();
            ientBusinessorResidentialAddress = new entAddress();
            ientCorrespondenceAddress = new entAddress();

        }

        [DataMember]
        public cdoInvestorPermitApplicationAuthorizedPersonDetail idoBase { get; set; }

        [DataMember]
        public entAddress ientBusinessorResidentialAddress { get; set; }

        [DataMember]
        public entAddress ientCorrespondenceAddress { get; set; }

    }
}
