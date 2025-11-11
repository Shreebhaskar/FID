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
    public partial class busMasterApplicationDeclaration
    {
        [DataMember]
        public long PERMIT_MASTER_APPLICATION_DECLARATION_ID { get; set; }

        [DataMember]
        public string DECLARATION { get; set; }

        [DataMember]
        public string EXPEMPTED_FOR_QUALIFIED_EMPLOYER { get; set; }

        [DataMember]
        public string IS_MANDATORY { get; set; }
    }
}
