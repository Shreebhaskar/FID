using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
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
    public partial class busAdminMessages : busBase
    {
        public busAdminMessages()
        {
            idoBase = new cdoAdminMessage();
            ibusUserAdminMessage=new busUserAdminMessage();
        }

        [DataMember]
        public cdoAdminMessage idoBase { get; set; }
        [DataMember]
        public busUserAdminMessage ibusUserAdminMessage { get; set; }
        [DataMember]
        public long total_unread_messages_count { get; set; }



    }
}
