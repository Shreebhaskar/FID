using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationCustomerResponseDocument
    {
        public void GetBus(entPermitApplicationRecommendationCustomerResponseDocument aentPermitApplicationRecommendationCustomerResponseDocument)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationCustomerResponseDocument, this.idoBase);

            if (aentPermitApplicationRecommendationCustomerResponseDocument.PlstentPermitApplicationRecommendationCustomerResponseDocumentDetail != null && aentPermitApplicationRecommendationCustomerResponseDocument.PlstentPermitApplicationRecommendationCustomerResponseDocumentDetail.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationEmployeeDeclaration in aentPermitApplicationRecommendationCustomerResponseDocument.PlstentPermitApplicationRecommendationCustomerResponseDocumentDetail)
                {
                    busPermitApplicationRecommendationCustomerResponseDocumentDetail lbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new busPermitApplicationRecommendationCustomerResponseDocumentDetail();
                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetBus(lPentWorkPermitApplicationEmployeeDeclaration);
                    this.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail.Add(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail);
                }
            }
        }

        public entPermitApplicationRecommendationCustomerResponseDocument GetProto()
        {
            entPermitApplicationRecommendationCustomerResponseDocument lentPermitApplicationRecommendationCustomerResponseDocument = new entPermitApplicationRecommendationCustomerResponseDocument();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationCustomerResponseDocument);

            if (this.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && this.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail.Count > 0)
            {
                foreach (busPermitApplicationRecommendationCustomerResponseDocumentDetail obj in this.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail)
                {
                    lentPermitApplicationRecommendationCustomerResponseDocument.PlstentPermitApplicationRecommendationCustomerResponseDocumentDetail.Add(obj.GetProto());
                }
            }


            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationCustomerResponseDocument);
            return lentPermitApplicationRecommendationCustomerResponseDocument;
        }
    }
} 
