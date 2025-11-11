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
    public partial class busEmployerRegistrationContacts
    {
        public void GetBus(entEmployerRegistrationContacts aentEmployerRegistrationContacts)
        {
            Mapper.GetBus(aentEmployerRegistrationContacts, this.idoBase);

            if (aentEmployerRegistrationContacts.IentAddress != null)
            {
                this.ientAddress = new Master.Entity.entAddress();
                this.ientAddress = aentEmployerRegistrationContacts.IentAddress;
            }
        }

        public entEmployerRegistrationContacts GetProto()
        {
            entEmployerRegistrationContacts lentEmployerRegistrationContacts = new entEmployerRegistrationContacts();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationContacts);

            if (this.ientAddress != null)
            {
                lentEmployerRegistrationContacts.IentAddress = new Master.Entity.entAddress();
                lentEmployerRegistrationContacts.IentAddress = this.ientAddress;
            }
            else
            {
                lentEmployerRegistrationContacts.IentAddress = new Master.Entity.entAddress();
            }

            CommonMapper.SetMessages(this, lentEmployerRegistrationContacts);
            return lentEmployerRegistrationContacts;
        }
    }

}
