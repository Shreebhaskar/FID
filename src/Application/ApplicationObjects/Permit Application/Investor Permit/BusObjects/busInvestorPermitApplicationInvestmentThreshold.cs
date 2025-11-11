using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationInvestmentThreshold : busBase
    {
        public busInvestorPermitApplicationInvestmentThreshold()
        {
            idoBase = new cdoInvestorPermitApplicationInvestmentThreshold();

        }

        [DataMember]
        public cdoInvestorPermitApplicationInvestmentThreshold idoBase { get; set; }
    }
}
