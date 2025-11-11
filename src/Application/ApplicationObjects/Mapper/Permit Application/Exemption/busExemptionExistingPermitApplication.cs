using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{

    public partial class busExemptionExistingPermitApplication
    {
        public void GetBus(entExemptionExistingPermitApplication aentExemptionExistingPermitApplication)
        {
            Mapper.GetBus(aentExemptionExistingPermitApplication, this.idoBase);
        }
        public entExemptionExistingPermitApplication GetProto()
        {
            entExemptionExistingPermitApplication lentExemptionExistingPermitApplication = new entExemptionExistingPermitApplication();
            Mapper.GetProto(this.idoBase, lentExemptionExistingPermitApplication);
            CommonMapper.SetMessages(this, lentExemptionExistingPermitApplication);
            return lentExemptionExistingPermitApplication;
        }
    }
}
