using ApplicationEntity;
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
    public partial class busPermitApplicationRecommendationCustomerResponseDocumentDetail
    {
        public void GetBus(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationCustomerResponseDocumentDetail, this.idoBase);

            this.ientDocumentFile = new Master.Entity.entDocumentFile();
            if (aentPermitApplicationRecommendationCustomerResponseDocumentDetail.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentPermitApplicationRecommendationCustomerResponseDocumentDetail.PentDocumentFile;
            }
            if (aentPermitApplicationRecommendationCustomerResponseDocumentDetail.PlstentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason != null && aentPermitApplicationRecommendationCustomerResponseDocumentDetail.PlstentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason in aentPermitApplicationRecommendationCustomerResponseDocumentDetail.PlstentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason)
                {
                    busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason lbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = new busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason();
                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.GetBus(lentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason);
                    this.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.Add(lbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason);
                }
            }
        }

        public entPermitApplicationRecommendationCustomerResponseDocumentDetail GetProto()
        {
            entPermitApplicationRecommendationCustomerResponseDocumentDetail lentPermitApplicationRecommendationCustomerResponseDocumentDetail = new entPermitApplicationRecommendationCustomerResponseDocumentDetail();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationCustomerResponseDocumentDetail);


            lentPermitApplicationRecommendationCustomerResponseDocumentDetail.PentDocumentFile = new Master.Entity.entDocumentFile();
            if (this.ientDocumentFile != null)
            {
                lentPermitApplicationRecommendationCustomerResponseDocumentDetail.PentDocumentFile = this.ientDocumentFile;
            }
            if (this.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason != null && this.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.Count > 0)
            {
                foreach (busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason obj in this.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason)
                {
                    lentPermitApplicationRecommendationCustomerResponseDocumentDetail.PlstentPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationCustomerResponseDocumentDetail);
            return lentPermitApplicationRecommendationCustomerResponseDocumentDetail;
        }

        public entPermitApplicationRecommendationCustomerResponseDocumentDetailList GetProto(List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            entPermitApplicationRecommendationCustomerResponseDocumentDetailList lentPermitApplicationRecommendationCustomerResponseDocumentDetailList = new entPermitApplicationRecommendationCustomerResponseDocumentDetailList();
            if (lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail.Count > 0)
            {
                foreach (busPermitApplicationRecommendationCustomerResponseDocumentDetail lbusPermitApplicationRecommendationCustomerResponseDocumentDetail in lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail)
                {
                    lentPermitApplicationRecommendationCustomerResponseDocumentDetailList.PlstentPermitApplicationRecommendationCustomerResponseDocumentDetail.Add(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationCustomerResponseDocumentDetailList);
            return lentPermitApplicationRecommendationCustomerResponseDocumentDetailList;
        }
    }
} 
