using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationEmployedPersonDetail : busBase
    {
        public busInvestorPermitApplicationEmployedPersonDetail()
        {
            idoBase = new cdoInvestorPermitApplicationEmployedPersonDetail();

        }

        [DataMember]
        public cdoInvestorPermitApplicationEmployedPersonDetail idoBase { get; set; }
    }
}
