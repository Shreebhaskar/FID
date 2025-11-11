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
    public partial class busAgentRegistrationContact
    {
        public void GetBus(entAgentRegistrationContact aentAgentRegistrationContact)
        {
            Mapper.GetBus(aentAgentRegistrationContact, this.idoBase);

            if (aentAgentRegistrationContact.IentAddress != null)
            {
                this.ientAddress = new Master.Entity.entAddress();
                this.ientAddress = aentAgentRegistrationContact.IentAddress;
            }
        }

        public entAgentRegistrationContact GetProto()
        {
            entAgentRegistrationContact lentAgentRegistrationContact = new entAgentRegistrationContact();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationContact);

            if (this.ientAddress != null)
            {
                lentAgentRegistrationContact.IentAddress = new Master.Entity.entAddress();
                lentAgentRegistrationContact.IentAddress = this.ientAddress;
            }
            else
            {
                lentAgentRegistrationContact.IentAddress = new Master.Entity.entAddress();
            }

            CommonMapper.SetMessages(this, lentAgentRegistrationContact);
            return lentAgentRegistrationContact;
        }
    }
}
