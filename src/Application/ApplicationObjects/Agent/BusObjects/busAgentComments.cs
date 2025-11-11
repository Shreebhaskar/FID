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
    public partial class busAgentComments : busBase
    {
        public busAgentComments()
        {
            idoBase = new cdoAgentComments();            
        }

        [DataMember]
        public cdoAgentComments idoBase { get; set; }
        
    }
}
