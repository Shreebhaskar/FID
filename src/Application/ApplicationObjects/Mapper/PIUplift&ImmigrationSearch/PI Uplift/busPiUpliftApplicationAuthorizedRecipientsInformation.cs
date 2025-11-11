using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationAuthorizedRecipientsInformation
    {
        public void GetBus(entPiUpliftApplicationAuthorizedRecipientsInformation aentPiUpliftApplicationAuthorizedRecipientsInformation)
        {
            Mapper.GetBus(aentPiUpliftApplicationAuthorizedRecipientsInformation, this.idoBase);

            this.ientbussinessAddress = new entAddress();
            if (aentPiUpliftApplicationAuthorizedRecipientsInformation.IentbussinessAddress != null)
            {
                this.ientbussinessAddress = aentPiUpliftApplicationAuthorizedRecipientsInformation.IentbussinessAddress;
            }

            this.ientBusinessorResidentialAddress = new entAddress();
            if (aentPiUpliftApplicationAuthorizedRecipientsInformation.IentBusinessorResidentialAddress != null)
            {
                this.ientBusinessorResidentialAddress = aentPiUpliftApplicationAuthorizedRecipientsInformation.IentBusinessorResidentialAddress;
            }
        }

        public entPiUpliftApplicationAuthorizedRecipientsInformation GetProto()
        {
            entPiUpliftApplicationAuthorizedRecipientsInformation lentPiUpliftApplicationAuthorizedRecipientsInformation = new entPiUpliftApplicationAuthorizedRecipientsInformation();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationAuthorizedRecipientsInformation);

            lentPiUpliftApplicationAuthorizedRecipientsInformation.IentbussinessAddress = new entAddress();
            if (this.ientbussinessAddress != null)
            {
                lentPiUpliftApplicationAuthorizedRecipientsInformation.IentbussinessAddress = this.ientbussinessAddress;
            }


            lentPiUpliftApplicationAuthorizedRecipientsInformation.IentBusinessorResidentialAddress = new entAddress();
            if (this.ientBusinessorResidentialAddress != null)
            {
                lentPiUpliftApplicationAuthorizedRecipientsInformation.IentBusinessorResidentialAddress = this.ientBusinessorResidentialAddress;
            }

            CommonMapper.SetMessages(this, lentPiUpliftApplicationAuthorizedRecipientsInformation);

            return lentPiUpliftApplicationAuthorizedRecipientsInformation;
        }
    }
}
