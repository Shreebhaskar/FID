using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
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
    public partial class busMasterCharacterDeclaration
    {
        [DataMember]
        public long PERMIT_MASTER_CHARACTER_DECLARATION_ID { get; set; }

        [DataMember]
        public string DECLARATION { get; set; }

        [DataMember]
        public string EXPEMPTED_FOR_QUALIFIED_EMPLOYER { get; set; }

        [DataMember]
        public string IS_MANDATORY { get; set; }
    }
}
