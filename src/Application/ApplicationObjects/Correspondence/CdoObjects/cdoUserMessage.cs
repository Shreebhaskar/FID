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
    public class  cdoUserMessage : doUserMessage
    {
        public cdoUserMessage()
        { 
        }
            [DataMember]
        public long total_unread_messages_count { get; set; }
        [DataMember]
        public long total_messages_count { get; set; }
        [DataMember]
        public long category_description { get; set; }
        [DataMember]
        public long body_max_character_size { get; set; }




    }

}
