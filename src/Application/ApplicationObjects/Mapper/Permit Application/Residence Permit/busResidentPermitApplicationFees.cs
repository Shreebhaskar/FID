using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationFees
    {
        public void GetBus(entResidentPermitApplicationFees aentResidentPermitApplicationFees)
        {
            Mapper.GetBus(aentResidentPermitApplicationFees, this.idoBase);
        }

        public entResidentPermitApplicationFees GetProto()
        {
            entResidentPermitApplicationFees lentResidentPermitApplicationFees = new entResidentPermitApplicationFees();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationFees);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationFees);
            return lentResidentPermitApplicationFees;
        }
    }
}
