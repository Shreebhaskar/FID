using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
  
    [DataContract]
    [Serializable]
    public class blUserMessage : blBase
    {
        public blUserMessage(busUserMessage abusUserMessage) : base(abusUserMessage)
        {
            ibusUserMessage = abusUserMessage;
            iDLBase = new dlBase(abusUserMessage.idoBase);
        }

        [DataMember]
        public busUserMessage ibusUserMessage { get; private set; }
    }
}
