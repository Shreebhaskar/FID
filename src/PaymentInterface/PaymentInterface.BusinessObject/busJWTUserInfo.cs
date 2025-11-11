using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PayGalax.BusinessObjects
{
    [Serializable]
    [DataContract]
    public class busJWTUserInfo
    {
        [DataMember]
        public string user_login_id { get; set; }

        [DataMember]
        public string username { get; set; }
    }
}
