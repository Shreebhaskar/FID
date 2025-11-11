using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busEmployerComments : busBase
    {
        public busEmployerComments()
        {
            idoBase = new cdoEmployerComments();            
        }

        [DataMember]
        public cdoEmployerComments idoBase { get; set; }
        
    }
}
