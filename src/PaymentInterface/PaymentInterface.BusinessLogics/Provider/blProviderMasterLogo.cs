using Galaxy.BaseObjectLogics;
using PaymentInterface.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessLogics
{
    public class blProviderMasterLogo : blBase
    {
        public blProviderMasterLogo(busProviderMasterLogo abusProviderMasterLogo) : base(abusProviderMasterLogo)
        {
            ibusProviderMasterLogo = abusProviderMasterLogo;
        }
        public busProviderMasterLogo ibusProviderMasterLogo { get; set; }
    }
}
