using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace PaymentInterface.BusinessObjects
{
    public class cdoClient : doClient
    {
        public cdoClient()
        {
            status_id = PaymentInterfaceConstants.ProviderMaster.ProviderType.PROVIDER_TYPE_ID;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }
    }
}
