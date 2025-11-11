using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationAuthorizedRecipientsInformation
    {
        public void GetBus(entCitizenshipApplicationAuthorizedRecipientsInformation aentCitizenshipApplicationAuthorizedRecipientsInformation)
        {
            Mapper.GetBus(aentCitizenshipApplicationAuthorizedRecipientsInformation, this.idoBase);
            this.ientbussinessAddress = new entAddress();
            if (aentCitizenshipApplicationAuthorizedRecipientsInformation.IentbussinessAddress != null)
            {
                this.ientbussinessAddress = aentCitizenshipApplicationAuthorizedRecipientsInformation.IentbussinessAddress;
            }

            this.ientBusinessorResidentialAddress = new entAddress();
            if (aentCitizenshipApplicationAuthorizedRecipientsInformation.IentBusinessorResidentialAddress != null)
            {
                this.ientBusinessorResidentialAddress = aentCitizenshipApplicationAuthorizedRecipientsInformation.IentBusinessorResidentialAddress;
            }
        }

        public entCitizenshipApplicationAuthorizedRecipientsInformation GetProto()
        {
            entCitizenshipApplicationAuthorizedRecipientsInformation lentCitizenshipApplicationAuthorizedRecipientsInformation = new entCitizenshipApplicationAuthorizedRecipientsInformation();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationAuthorizedRecipientsInformation);

            lentCitizenshipApplicationAuthorizedRecipientsInformation.IentbussinessAddress = new entAddress();
            if (this.ientbussinessAddress != null)
            {
                lentCitizenshipApplicationAuthorizedRecipientsInformation.IentbussinessAddress = this.ientbussinessAddress;
            }


            lentCitizenshipApplicationAuthorizedRecipientsInformation.IentBusinessorResidentialAddress = new entAddress();
            if (this.ientBusinessorResidentialAddress != null)
            {
                lentCitizenshipApplicationAuthorizedRecipientsInformation.IentBusinessorResidentialAddress = this.ientBusinessorResidentialAddress;
            }

            CommonMapper.SetMessages(this, lentCitizenshipApplicationAuthorizedRecipientsInformation);

            return lentCitizenshipApplicationAuthorizedRecipientsInformation;
        }
    }
}
