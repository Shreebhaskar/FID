using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoOfflinePaymentTransaction : doOfflinePaymentTransaction
    {
        public cdoOfflinePaymentTransaction()
        {
            source_ref_id = 5006;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string source_ref_description { get; set ;}

        [DataMember]       
        public string flag_is_internal { get; set; }
    }
}
