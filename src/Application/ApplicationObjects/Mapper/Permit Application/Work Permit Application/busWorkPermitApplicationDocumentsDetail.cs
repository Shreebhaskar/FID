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
   
    public partial class busWorkPermitApplicationDocumentsDetail
    {
        public void GetBus(entWorkPermitApplicationDocumentsDetail aentWorkPermitApplicationDocumentsDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationDocumentsDetail, this.idoBase);

            this.ientDocumentFile = new entDocumentFile();
            if (aentWorkPermitApplicationDocumentsDetail.PentDocumentFile != null )
            {
                this.ientDocumentFile = aentWorkPermitApplicationDocumentsDetail.PentDocumentFile;
            }
            if (aentWorkPermitApplicationDocumentsDetail.PlstentWorkPermitApplicationDocumentDetailRejectionReason != null && aentWorkPermitApplicationDocumentsDetail.PlstentWorkPermitApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentWorkPermitApplicationDocumentDetailRejectionReason in aentWorkPermitApplicationDocumentsDetail.PlstentWorkPermitApplicationDocumentDetailRejectionReason)
                {
                    busWorkPermitApplicationDocumentDetailRejectionReason lbusWorkPermitApplicationDocumentDetailRejectionReason = new busWorkPermitApplicationDocumentDetailRejectionReason();
                    lbusWorkPermitApplicationDocumentDetailRejectionReason.GetBus(lentWorkPermitApplicationDocumentDetailRejectionReason);
                    this.ilstbusWorkPermitApplicationDocumentDetailRejectionReason.Add(lbusWorkPermitApplicationDocumentDetailRejectionReason);
                }
            }
        }

        public entWorkPermitApplicationDocumentsDetail GetProto()
        {
            entWorkPermitApplicationDocumentsDetail lentWorkPermitApplicationDocumentsDetail = new entWorkPermitApplicationDocumentsDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationDocumentsDetail);

            lentWorkPermitApplicationDocumentsDetail.PentDocumentFile = new entDocumentFile();
            if (this.ientDocumentFile != null )
            {
                lentWorkPermitApplicationDocumentsDetail.PentDocumentFile = this.ientDocumentFile;
                if (lentWorkPermitApplicationDocumentsDetail.PentDocumentFile.DocumentFileId > 0)
                {
                    lentWorkPermitApplicationDocumentsDetail.PentDocumentFile.FileContent = string.Empty;
                }
            }
            if (this.ilstbusWorkPermitApplicationDocumentDetailRejectionReason != null && this.ilstbusWorkPermitApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (busWorkPermitApplicationDocumentDetailRejectionReason obj in this.ilstbusWorkPermitApplicationDocumentDetailRejectionReason)
                {
                    lentWorkPermitApplicationDocumentsDetail.PlstentWorkPermitApplicationDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationDocumentsDetail);
            return lentWorkPermitApplicationDocumentsDetail;
        }

        public entWorkPermitApplicationDocumentsDetailList GetProto(List<busWorkPermitApplicationDocumentsDetail> lstbusWorkPermitApplicationDocumentsDetail)
        {
            entWorkPermitApplicationDocumentsDetailList lentWorkPermitApplicationDocumentsDetailList = new entWorkPermitApplicationDocumentsDetailList();
            if(lstbusWorkPermitApplicationDocumentsDetail != null && lstbusWorkPermitApplicationDocumentsDetail.Count > 0)
            {
                foreach(busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail in lstbusWorkPermitApplicationDocumentsDetail)
                {
                    lentWorkPermitApplicationDocumentsDetailList.PlstentWorkPermitApplicationDocumentsDetail.Add(lbusWorkPermitApplicationDocumentsDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationDocumentsDetailList);
            return lentWorkPermitApplicationDocumentsDetailList;
        }
    }
}
