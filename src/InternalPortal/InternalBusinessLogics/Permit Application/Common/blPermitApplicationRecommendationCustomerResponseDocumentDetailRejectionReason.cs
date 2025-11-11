using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason : blBase
    {
        public blPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason(busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason abusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason) : base(abusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason)
        {
            ibusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = abusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason;
            iDLBase = new dlBase(abusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason ibusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason { get; private set; }
    }
}
