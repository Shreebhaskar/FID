using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace PaymentInterface.BusinessObjects
{
    public class busClient : busBase
    {
        public busClient()
        {
            idoBase = new cdoClient();
        }
        [DataMember]
        public cdoClient idoBase { get; set; }
    }
}
