using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInstitutionRegistrationContacts
    {
        public void GetBus(entInstitutionRegistrationContacts aentInstitutionRegistrationContacts)
        {
            Mapper.GetBus(aentInstitutionRegistrationContacts, this.idoBase);

            if (aentInstitutionRegistrationContacts.IentAddress != null)
            {
                this.ientAddress = new Master.Entity.entAddress();
                this.ientAddress = aentInstitutionRegistrationContacts.IentAddress;
            }
        }

        public entInstitutionRegistrationContacts GetProto()
        {
            entInstitutionRegistrationContacts lentInstitutionRegistrationContacts = new entInstitutionRegistrationContacts();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationContacts);

            if (this.ientAddress != null)
            {
                lentInstitutionRegistrationContacts.IentAddress = new Master.Entity.entAddress();
                lentInstitutionRegistrationContacts.IentAddress = this.ientAddress;
            }
            else
            {
                lentInstitutionRegistrationContacts.IentAddress = new Master.Entity.entAddress();
            }

            CommonMapper.SetMessages(this, lentInstitutionRegistrationContacts);
            return lentInstitutionRegistrationContacts;
        }
    }

}
