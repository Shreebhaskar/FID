using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
   
    public partial class busStudyPermitApplicationDocumentsDetail
    {
        public void GetBus(entStudyPermitApplicationDocumentDetail aentStudyPermitApplicationDocumentsDetail)
        {
            Mapper.GetBus(aentStudyPermitApplicationDocumentsDetail, this.idoBase);

            this.ientDocumentFile = new entDocumentFile();
            if (aentStudyPermitApplicationDocumentsDetail.PentDocumentFile != null )
            {
                this.ientDocumentFile = aentStudyPermitApplicationDocumentsDetail.PentDocumentFile;
            }

            if (aentStudyPermitApplicationDocumentsDetail.PlstentStudyPermitApplicationDocumentDetailRejectionReason != null && aentStudyPermitApplicationDocumentsDetail.PlstentStudyPermitApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentstudyPermitApplicationDocumentDetailRejectionReason in aentStudyPermitApplicationDocumentsDetail.PlstentStudyPermitApplicationDocumentDetailRejectionReason)
                {
                    busStudyPermitApplicationDocumentDetailRejectionReason lbusStudyPermitApplicationDocumentDetailRejectionReason = new busStudyPermitApplicationDocumentDetailRejectionReason();
                    lbusStudyPermitApplicationDocumentDetailRejectionReason.GetBus(lentstudyPermitApplicationDocumentDetailRejectionReason);
                    this.ilstbusStudyPermitApplicationDocumentDetailRejectionReason.Add(lbusStudyPermitApplicationDocumentDetailRejectionReason);
                }
            }
        }

        public entStudyPermitApplicationDocumentDetail GetProto()
        {
            entStudyPermitApplicationDocumentDetail lentStudyPermitApplicationDocumentsDetail = new entStudyPermitApplicationDocumentDetail();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationDocumentsDetail);

            lentStudyPermitApplicationDocumentsDetail.PentDocumentFile = new entDocumentFile();
            if (this.ientDocumentFile != null )
            {
                lentStudyPermitApplicationDocumentsDetail.PentDocumentFile = this.ientDocumentFile;
                lentStudyPermitApplicationDocumentsDetail.PentDocumentFile.FileContent=string.Empty;
            }

            if (this.ilstbusStudyPermitApplicationDocumentDetailRejectionReason != null && this.ilstbusStudyPermitApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (busStudyPermitApplicationDocumentDetailRejectionReason obj in this.ilstbusStudyPermitApplicationDocumentDetailRejectionReason)
                {
                    lentStudyPermitApplicationDocumentsDetail.PlstentStudyPermitApplicationDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentStudyPermitApplicationDocumentsDetail);
            return lentStudyPermitApplicationDocumentsDetail;
        }

        public entStudyPermitApplicationDocumentDetailList GetProto(List<busStudyPermitApplicationDocumentsDetail> lstbusStudyPermitApplicationDocumentsDetail)
        {
            entStudyPermitApplicationDocumentDetailList lstStudyPermitApplicationDocumentDetailList = new entStudyPermitApplicationDocumentDetailList();
            if (lstStudyPermitApplicationDocumentDetailList != null && lstbusStudyPermitApplicationDocumentsDetail.Count> 0)
            {
                foreach (busStudyPermitApplicationDocumentsDetail lbusStudyPermitApplicationDocumentsDetail in lstbusStudyPermitApplicationDocumentsDetail)
                {
                    lstStudyPermitApplicationDocumentDetailList.PlstentStudyPermitApplicationDocumentDetail.Add(lbusStudyPermitApplicationDocumentsDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lstStudyPermitApplicationDocumentDetailList);
            return lstStudyPermitApplicationDocumentDetailList;
        }
    }
}
