using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
   
    public partial class busWorkPermitApplicationPersonCurrentEmployment
    {
        public void GetBus(entWorkPermitApplicationPersonCurrentEmployement aentWorkPermitApplicationPersonCurrentEmployement)
        {
            Mapper.GetBus(aentWorkPermitApplicationPersonCurrentEmployement, this.idoBase);
            this.ientAddress = new entAddress();
            if (aentWorkPermitApplicationPersonCurrentEmployement.PentAddress != null)
            {
                this.ientAddress = aentWorkPermitApplicationPersonCurrentEmployement.PentAddress;
            }
        }

        public entWorkPermitApplicationPersonCurrentEmployement GetProto()
        {
            entWorkPermitApplicationPersonCurrentEmployement lentWorkPermitApplicationPersonCurrentEmployement = new entWorkPermitApplicationPersonCurrentEmployement();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPersonCurrentEmployement);

            lentWorkPermitApplicationPersonCurrentEmployement.PentAddress = new entAddress();
            if (this.ientAddress != null)
            {
                lentWorkPermitApplicationPersonCurrentEmployement.PentAddress = this.ientAddress;
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPersonCurrentEmployement);
            return lentWorkPermitApplicationPersonCurrentEmployement;
        }
    }
}
