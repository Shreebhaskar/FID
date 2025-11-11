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
   
    public partial class busInvestorPermitApplicationDocumentsDetail
    {
        public void GetBus(entInvestorPermitApplicationDocumentsDetail aentInvestorPermitApplicationDocumentsDetail)
        {
            Mapper.GetBus(aentInvestorPermitApplicationDocumentsDetail, this.idoBase);

            this.ientDocumentFile = new entDocumentFile();
            if (aentInvestorPermitApplicationDocumentsDetail.PentDocumentFile != null )
            {
                this.ientDocumentFile = aentInvestorPermitApplicationDocumentsDetail.PentDocumentFile;
            }
            if (aentInvestorPermitApplicationDocumentsDetail.PlstentInvestorPermitApplicationDocumentDetailRejectionReason != null && aentInvestorPermitApplicationDocumentsDetail.PlstentInvestorPermitApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentInvestorPermitApplicationDocumentDetailRejectionReason in aentInvestorPermitApplicationDocumentsDetail.PlstentInvestorPermitApplicationDocumentDetailRejectionReason)
                {
                    busInvestorPermitApplicationDocumentDetailRejectionReason lbusInvestorPermitApplicationDocumentDetailRejectionReason = new busInvestorPermitApplicationDocumentDetailRejectionReason();
                    lbusInvestorPermitApplicationDocumentDetailRejectionReason.GetBus(lentInvestorPermitApplicationDocumentDetailRejectionReason);
                    this.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason.Add(lbusInvestorPermitApplicationDocumentDetailRejectionReason);
                }
            }
        }

        public entInvestorPermitApplicationDocumentsDetail GetProto()
        {
            entInvestorPermitApplicationDocumentsDetail lentInvestorPermitApplicationDocumentsDetail = new entInvestorPermitApplicationDocumentsDetail();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationDocumentsDetail);

            lentInvestorPermitApplicationDocumentsDetail.PentDocumentFile = new entDocumentFile();
            if (this.ientDocumentFile != null )
            {
                lentInvestorPermitApplicationDocumentsDetail.PentDocumentFile = this.ientDocumentFile;
                if (lentInvestorPermitApplicationDocumentsDetail.PentDocumentFile.DocumentFileId > 0)
                {
                    lentInvestorPermitApplicationDocumentsDetail.PentDocumentFile.FileContent = string.Empty;
                }
            }
            if (this.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason != null && this.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (busInvestorPermitApplicationDocumentDetailRejectionReason obj in this.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason)
                {
                    lentInvestorPermitApplicationDocumentsDetail.PlstentInvestorPermitApplicationDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationDocumentsDetail);
            return lentInvestorPermitApplicationDocumentsDetail;
        }

        public entInvestorPermitApplicationDocumentsDetailList GetProto(List<busInvestorPermitApplicationDocumentsDetail> lstbusInvestorPermitApplicationDocumentsDetail)
        {
            entInvestorPermitApplicationDocumentsDetailList lentInvestorPermitApplicationDocumentsDetailList = new entInvestorPermitApplicationDocumentsDetailList();
            if(lstbusInvestorPermitApplicationDocumentsDetail != null && lstbusInvestorPermitApplicationDocumentsDetail.Count > 0)
            {
                foreach(busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail in lstbusInvestorPermitApplicationDocumentsDetail)
                {
                    lentInvestorPermitApplicationDocumentsDetailList.PlstentInvestorPermitApplicationDocumentsDetail.Add(lbusInvestorPermitApplicationDocumentsDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationDocumentsDetailList);
            return lentInvestorPermitApplicationDocumentsDetailList;
        }
    }
}
