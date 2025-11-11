using ApplicationConstants;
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
    public class cdoAdminMessage : doAdminMessage
    {
        public cdoAdminMessage()
        {
            
        }

        [DataMember]
        public string user_id { get; set; }


        [DataMember]
        public long body_max_character_size { get; set; }

        [DataMember]
        public string is_reply_message { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string category_description { get; set; }
        [DataMember]
        public long total_unread_messages_count { get; set; }
    }

}
