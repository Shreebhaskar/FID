using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busEmployerAgentLink : busBase
    {
        public busEmployerAgentLink()
        {
            idoBase = new cdoEmployerAgentLink();
            ibusAgent = new busAgent();
            ibusEmployerAgentLinkSearchResultSet = new busSearchResultSet<busEmployerAgentLinkSearchSet>();
            ilstbusEmployerAgentLinkPermitType = new List<busEmployerAgentLinkPermitType>();
        }


        [DataMember]
        public cdoEmployerAgentLink idoBase { get; set; }

        [DataMember]
        public busAgent ibusAgent { get; set; }

        [DataMember]
        public busSearchResultSet<busEmployerAgentLinkSearchSet> ibusEmployerAgentLinkSearchResultSet { get; set; }   
        
        [DataMember]
        public List<busEmployerAgentLinkPermitType> ilstbusEmployerAgentLinkPermitType { get; set; }
    }
}
