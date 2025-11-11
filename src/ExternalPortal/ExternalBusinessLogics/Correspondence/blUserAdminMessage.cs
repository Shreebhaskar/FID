using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
  
    [DataContract]
    [Serializable]
    public class blUserAdminMessage : blBase
    {
        public blUserAdminMessage(busUserAdminMessage abusUserAdminMessage) : base(abusUserAdminMessage)
        {
            ibusUserAdminMessage = abusUserAdminMessage;
            iDLBase = new dlBase(abusUserAdminMessage.idoBase);
        }

        [DataMember]
        public busUserAdminMessage ibusUserAdminMessage { get; private set; }
    }
}
