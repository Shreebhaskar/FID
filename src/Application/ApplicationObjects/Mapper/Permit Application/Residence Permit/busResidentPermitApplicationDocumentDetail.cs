using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationDocumentDetail
    {
        public void GetBus(entResidentPermitApplicationDocumentDetail aentResidentPermitApplicationDocumentDetail)
        {
            Mapper.GetBus(aentResidentPermitApplicationDocumentDetail, this.idoBase);

            this.ientDocumentFile = new entDocumentFile();
            if (aentResidentPermitApplicationDocumentDetail.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentResidentPermitApplicationDocumentDetail.PentDocumentFile;
            }
            if (aentResidentPermitApplicationDocumentDetail.PlstentResidentPermitApplicationDocumentDetailRejectionReason != null && aentResidentPermitApplicationDocumentDetail.PlstentResidentPermitApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentResidentPermitApplicationDocumentDetailRejectionReason in aentResidentPermitApplicationDocumentDetail.PlstentResidentPermitApplicationDocumentDetailRejectionReason)
                {
                    busResidentPermitApplicationDocumentDetailRejectionReason lbusResidentPermitApplicationDocumentDetailRejectionReason = new busResidentPermitApplicationDocumentDetailRejectionReason();
                    lbusResidentPermitApplicationDocumentDetailRejectionReason.GetBus(lentResidentPermitApplicationDocumentDetailRejectionReason);
                    this.ilstbusResidentPermitApplicationDocumentDetailRejectionReason.Add(lbusResidentPermitApplicationDocumentDetailRejectionReason);
                }
            }
        }

        public entResidentPermitApplicationDocumentDetail GetProto()
        {
            entResidentPermitApplicationDocumentDetail lentResidentPermitApplicationDocumentDetail = new entResidentPermitApplicationDocumentDetail();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationDocumentDetail);

            lentResidentPermitApplicationDocumentDetail.PentDocumentFile = new entDocumentFile();
            if (this.ientDocumentFile != null)
            {
                lentResidentPermitApplicationDocumentDetail.PentDocumentFile = this.ientDocumentFile;
                lentResidentPermitApplicationDocumentDetail.PentDocumentFile.FileContent = string.Empty;
            }

            if (this.ilstbusResidentPermitApplicationDocumentDetailRejectionReason != null && this.ilstbusResidentPermitApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (busResidentPermitApplicationDocumentDetailRejectionReason obj in this.ilstbusResidentPermitApplicationDocumentDetailRejectionReason)
                {
                    lentResidentPermitApplicationDocumentDetail.PlstentResidentPermitApplicationDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentResidentPermitApplicationDocumentDetail);
            return lentResidentPermitApplicationDocumentDetail;
        }
        public entResidentPermitApplicationDocumentDetailList GetProto(List<busResidentPermitApplicationDocumentDetail> lstbusResidentPermitApplicationDocumentsDetail)
        {
            entResidentPermitApplicationDocumentDetailList lstResidentPermitApplicationDocumentDetailList = new entResidentPermitApplicationDocumentDetailList();
            if (lstResidentPermitApplicationDocumentDetailList != null && lstbusResidentPermitApplicationDocumentsDetail.Count > 0)
            {
                foreach (busResidentPermitApplicationDocumentDetail lbusResidentPermitApplicationDocumentsDetail in lstbusResidentPermitApplicationDocumentsDetail)
                {
                    lstResidentPermitApplicationDocumentDetailList.PlstentResidentPermitApplicationDocumentDetail.Add(lbusResidentPermitApplicationDocumentsDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lstResidentPermitApplicationDocumentDetailList);
            return lstResidentPermitApplicationDocumentDetailList;
        }
    }

}
