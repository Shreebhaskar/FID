using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationDocument
    {
        public void GetBus(entPermitApplicationRecommendationDocument aentPermitApplicationRecommendationDocument)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationDocument, this.idoBase);

            this.ientDocumentFile = new Master.Entity.entDocumentFile();
            if (aentPermitApplicationRecommendationDocument.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentPermitApplicationRecommendationDocument.PentDocumentFile;
            }
        }

        public entPermitApplicationRecommendationDocument GetProto()
        {
            entPermitApplicationRecommendationDocument lentPermitApplicationRecommendationDocument = new entPermitApplicationRecommendationDocument();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationDocument);

            lentPermitApplicationRecommendationDocument.PentDocumentFile = new Master.Entity.entDocumentFile();
            if (this.ientDocumentFile != null)
            {
                lentPermitApplicationRecommendationDocument.PentDocumentFile = this.ientDocumentFile;
            }

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationDocument);
            return lentPermitApplicationRecommendationDocument;
        }

        public entPermitApplicationRecommendationDocumentList GetProto(List<busPermitApplicationRecommendationDocument> llstbusPermitApplicationRecommendationDocument)
        {
            entPermitApplicationRecommendationDocumentList lentPermitApplicationRecommendationDocumentList = new entPermitApplicationRecommendationDocumentList();
            if (llstbusPermitApplicationRecommendationDocument != null && llstbusPermitApplicationRecommendationDocument.Count > 0)
            {
                foreach (busPermitApplicationRecommendationDocument lbusPermitApplicationRecommendationDocument in llstbusPermitApplicationRecommendationDocument)
                {
                    lentPermitApplicationRecommendationDocumentList.PlstentPermitApplicationRecommendationDocument.Add(lbusPermitApplicationRecommendationDocument.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationDocumentList);
            return lentPermitApplicationRecommendationDocumentList;
        }
    }
}
