using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationConditionalApprove
    {
        public void GetBus(entPermitApplicationRecommendationConditionalApprove aentPermitApplicationRecommendationConditionalApprove)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationConditionalApprove, this.idoBase);

            this.ibusPermitApplicationRecommendationCustomerResponse = new busPermitApplicationRecommendationCustomerResponse();
            if (aentPermitApplicationRecommendationConditionalApprove.PentPermitApplicationRecommendationCustomerResponse != null )
            {
                this.ibusPermitApplicationRecommendationCustomerResponse.GetBus(aentPermitApplicationRecommendationConditionalApprove.PentPermitApplicationRecommendationCustomerResponse);
            }
        }

        public entPermitApplicationRecommendationConditionalApprove GetProto()
        {
            entPermitApplicationRecommendationConditionalApprove lentPermitApplicationRecommendationConditionalApprove = new entPermitApplicationRecommendationConditionalApprove();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationConditionalApprove);

            lentPermitApplicationRecommendationConditionalApprove.PentPermitApplicationRecommendationCustomerResponse = new entPermitApplicationRecommendationCustomerResponse();
            if (this.ibusPermitApplicationRecommendationCustomerResponse != null)
            {
                lentPermitApplicationRecommendationConditionalApprove.PentPermitApplicationRecommendationCustomerResponse = this.ibusPermitApplicationRecommendationCustomerResponse.GetProto();
            }
            else
            {
                lentPermitApplicationRecommendationConditionalApprove.PentPermitApplicationRecommendationCustomerResponse.PentPermitApplicationRecommendationCustomerResponseDocument = new entPermitApplicationRecommendationCustomerResponseDocument();
            }

                CommonMapper.SetMessages(this, lentPermitApplicationRecommendationConditionalApprove);
            return lentPermitApplicationRecommendationConditionalApprove;
        }
    }
}
