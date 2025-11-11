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
    public partial class busPermitApplicationRecommendationCustomerResponseDocumentDetail : busBase
    {
        public busPermitApplicationRecommendationCustomerResponseDocumentDetail()
        {
            idoBase = new cdoPermitApplicationRecommendationCustomerResponseDocumentDetail();

            ientDocumentFile = new entDocumentFile();
            ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason>();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationCustomerResponseDocumentDetail idoBase { get; set; }


        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason> ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason { get; set; }
    }
} 
