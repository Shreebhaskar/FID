using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationFees
    {
        public void GetBus(entCitizenshipApplicationFees aentCitizenshipApplicationFees)
        {
            Mapper.GetBus(aentCitizenshipApplicationFees, this.idoBase);
        }

        public entCitizenshipApplicationFees GetProto()
        {
            entCitizenshipApplicationFees lentCitizenshipApplicationFees = new entCitizenshipApplicationFees();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationFees);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationFees);

            return lentCitizenshipApplicationFees;
        }
    }
}
