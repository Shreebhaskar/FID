using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace PolicePortal.BusinessObject
{
    [Serializable]
    [DataContract]
    public class JWTUserData : busBase
    {
        [DataMember]
        public string client_code { get; set; }
        [DataMember]
        public long user_serial_id { get; set; }
        [DataMember]
        public string user_login_id { get; set; }

        [DataMember]
        public string username { get; set; }

        [DataMember]
        public string isPasswordValidation { get; set; }

    }
}
