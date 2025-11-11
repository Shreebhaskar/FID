using Galaxy.BaseObjects;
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
    public partial class busUserAdminMessage : busBase
    {
        public busUserAdminMessage()
        {
            idoBase = new cdoUserAdminMessage();

        }

        [DataMember]
        public cdoUserAdminMessage idoBase { get; set; }


    }
}
