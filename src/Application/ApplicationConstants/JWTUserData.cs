using System;
using System.Runtime.Serialization;

namespace ApplicationConstants
{
    [DataContract]
    [Serializable]
    public class JWTUserData
    {
        [DataMember]
        public long user_serial_id { get; set; }

        [DataMember]
        public string user_login_id { get; set; }

        [DataMember]
        public string user_code { get; set; }

        [DataMember]
        public string client_code { get; set; }

        [DataMember]
        public string Login_Type { get; set; }
    }
}
