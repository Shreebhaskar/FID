using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationOnhold
    {
        public void GetBus(entPermitApplicationRecommendationOnhold aentPermitApplicationRecommendationOnhold)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationOnhold, this.idoBase);

            this.ibusPermitApplicationRecommendationCustomerResponse = new busPermitApplicationRecommendationCustomerResponse();
            if (aentPermitApplicationRecommendationOnhold.PentPermitApplicationRecommendationCustomerResponse != null)
            {
                this.ibusPermitApplicationRecommendationCustomerResponse.GetBus(aentPermitApplicationRecommendationOnhold.PentPermitApplicationRecommendationCustomerResponse);
            }
            if (aentPermitApplicationRecommendationOnhold.PlstentPermitApplicationRecommendationOnholdReason != null && aentPermitApplicationRecommendationOnhold.PlstentPermitApplicationRecommendationOnholdReason.Count > 0)
            {
                foreach (var lentPermitApplicationRecommendationOnholdReason in aentPermitApplicationRecommendationOnhold.PlstentPermitApplicationRecommendationOnholdReason)
                {
                    busPermitApplicationRecommendationOnholdReason lbusPermitApplicationRecommendationOnholdReason = new busPermitApplicationRecommendationOnholdReason();
                    lbusPermitApplicationRecommendationOnholdReason.GetBus(lentPermitApplicationRecommendationOnholdReason);
                    this.ilstbusPermitApplicationRecommendationOnholdReason.Add(lbusPermitApplicationRecommendationOnholdReason);
                }
            }
        }

        public entPermitApplicationRecommendationOnhold GetProto()
        {
            entPermitApplicationRecommendationOnhold lentPermitApplicationRecommendationOnhold = new entPermitApplicationRecommendationOnhold();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationOnhold);

            lentPermitApplicationRecommendationOnhold.PentPermitApplicationRecommendationCustomerResponse = new entPermitApplicationRecommendationCustomerResponse();
            if (this.ibusPermitApplicationRecommendationCustomerResponse != null)
            {
                lentPermitApplicationRecommendationOnhold.PentPermitApplicationRecommendationCustomerResponse = this.ibusPermitApplicationRecommendationCustomerResponse.GetProto();
            }
            else
            {
                ////////lentPermitApplicationRecommendationOnhold.PentPermitApplicationRecommendationCustomerResponse.PentPermitApplicationRecommendationCustomerResponseDocument = new entPermitApplicationRecommendationCustomerResponseDocument();
            }

            if (this.ilstbusPermitApplicationRecommendationOnholdReason != null && this.ilstbusPermitApplicationRecommendationOnholdReason.Count > 0)
            {
                foreach (busPermitApplicationRecommendationOnholdReason obj in this.ilstbusPermitApplicationRecommendationOnholdReason)
                {
                    lentPermitApplicationRecommendationOnhold.PlstentPermitApplicationRecommendationOnholdReason.Add(obj.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationOnhold);
            return lentPermitApplicationRecommendationOnhold;
        }
    }
}
