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
    public partial class busEmbassyRegistrationContacts
    {
        public void GetBus(entEmbassyRegistrationContacts aentEmbassyRegistrationContacts)
        {
            Mapper.GetBus(aentEmbassyRegistrationContacts, this.idoBase);

            if (aentEmbassyRegistrationContacts.IentAddress != null)
            {
                this.ientAddress = new Master.Entity.entAddress();
                this.ientAddress = aentEmbassyRegistrationContacts.IentAddress;
            }
        }

        public entEmbassyRegistrationContacts GetProto()
        {
            entEmbassyRegistrationContacts lentEmbassyRegistrationContacts = new entEmbassyRegistrationContacts();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationContacts);

            if (this.ientAddress != null)
            {
                lentEmbassyRegistrationContacts.IentAddress = new Master.Entity.entAddress();
                lentEmbassyRegistrationContacts.IentAddress = this.ientAddress;
            }
            else
            {
                lentEmbassyRegistrationContacts.IentAddress = new Master.Entity.entAddress();
            }

            CommonMapper.SetMessages(this, lentEmbassyRegistrationContacts);
            return lentEmbassyRegistrationContacts;
        }
    }

}
