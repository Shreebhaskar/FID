using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason
    {
        public void GetBus(entPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason aentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason, this.idoBase);
        }

        public entPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason GetProto()
        {
            entPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason lentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = new entPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason);

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason);
            return lentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason;
        }
    }
}
