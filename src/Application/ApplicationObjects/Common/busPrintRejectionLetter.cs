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
    public partial class busPrintRejectionLetter
    {
        [DataMember]
        public string NAME { get; set; }

        [DataMember]
        public string NATIONALITY { get; set; }

        [DataMember]
        public string DATE_OF_BIRTH { get; set; }

        [DataMember]
        public string GENDER { get; set; }

        [DataMember]
        public string PERMIT_CATEGORY { get; set; }

        [DataMember]
        public string ADDRESS { get; set; }

        [DataMember]
        public List<string> Reason { get; set; }
        [DataMember]
        public string PERMIT_APPLICATION_NO { get; set; }

        [DataMember]
        public string MODIFIED_DATE { get; set; }

        [DataMember]
        public string PERMIT_COMMENTS { get; set; }

        [DataMember]
        public string APPLICATION_CATEGORY_VALUE { get; set; }

        [DataMember]
        public string SUBMITED_DATE { get; set; }
        [DataMember]
        public string EXEMPTION_CATEGORY { get; set; }
        [DataMember]
        public string EXEMPTION_TYPE { get; set; }
        [DataMember]
        public string EXEMPTION_TYPE_VALUE { get; set; }


        [DataMember]
        public string PERMIT_CATEGORY_VALUE { get; set; }


    }
}
