using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public class cdoMPaisaTransaction 
    {
        public cdoMPaisaTransaction()
        {
        }
        [DataMember]
        public long requestID { get; set; }

        [DataMember]
        public int response { get; set; }

        [DataMember]
        public string ResultURL { get; set; }

        [DataMember]
        public string destinationurl { get; set; }

        [DataMember]
        public string token { get; set; }
        [DataMember]
        public string tokenv2 { get; set; }

        [DataMember]
        public string rID { get; set; }
        [DataMember]
        public string tID { get; set; }
        [DataMember]
        public string rCode { get; set; }
        [DataMember]
        public string responsecode { get; set; }
        [DataMember]
        public string requestidstatus { get; set;  }

        [DataMember]
        public string mobile_no { get; set; }

        [DataMember]
        public string authdigestv2 { get; set; }
    }
}
