using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using PaymentInterface.BusinessObjects;

namespace PaymentInterface.BusinessLogics
{
    public class blClient : blBase
    {
        public blClient(busClient abusClient) : base(abusClient)
        {
            ibusClient = abusClient;
            iDLBase = new dlBase(abusClient.idoBase);
        }
        [DataMember]
        public busClient ibusClient { get; private set; }
    }
}
