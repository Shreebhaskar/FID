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
    public partial class busPermitApplicationRecommendationDocument : busBase
    {
        public busPermitApplicationRecommendationDocument()
        {
            idoBase = new cdoPermitApplicationRecommendationDocument();
            ientDocumentFile = new entDocumentFile();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationDocument idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }
    }
}
