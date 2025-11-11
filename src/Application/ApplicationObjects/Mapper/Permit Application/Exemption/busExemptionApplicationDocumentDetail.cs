using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationDocumentDetail
    {
        public void GetBus(entExemptionApplicationDocumentDetail aentExemptionApplicationDocumentDetail)
        {
            Mapper.GetBus(aentExemptionApplicationDocumentDetail, this.idoBase);
            this.ientDocumentFile = new entDocumentFile();
            if (aentExemptionApplicationDocumentDetail.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentExemptionApplicationDocumentDetail.PentDocumentFile;
            }
            if (aentExemptionApplicationDocumentDetail.PlstentExemptionApplicationDocumentDetailRejectionReason != null && aentExemptionApplicationDocumentDetail.PlstentExemptionApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentExemptionApplicationDocumentDetailRejectionReason in aentExemptionApplicationDocumentDetail.PlstentExemptionApplicationDocumentDetailRejectionReason)
                {
                    busExemptionApplicationDocumentDetailRejectionReason lbusExemptionApplicationDocumentDetailRejectionReason = new busExemptionApplicationDocumentDetailRejectionReason();
                    lbusExemptionApplicationDocumentDetailRejectionReason.GetBus(lentExemptionApplicationDocumentDetailRejectionReason);
                    this.ilstbusExemptionApplicationDocumentDetailRejectionReason.Add(lbusExemptionApplicationDocumentDetailRejectionReason);
                }
            }
        }
        public entExemptionApplicationDocumentDetail GetProto()
        {
            entExemptionApplicationDocumentDetail lentExemptionApplicationDocumentDetail = new entExemptionApplicationDocumentDetail();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationDocumentDetail);
            lentExemptionApplicationDocumentDetail.PentDocumentFile = new entDocumentFile();
            if (this.ientDocumentFile != null)
            {
                lentExemptionApplicationDocumentDetail.PentDocumentFile = this.ientDocumentFile;
                if (lentExemptionApplicationDocumentDetail.PentDocumentFile.DocumentFileId > 0)
                {
                    lentExemptionApplicationDocumentDetail.PentDocumentFile.FileContent = string.Empty;
                }
            }
            if (this.ilstbusExemptionApplicationDocumentDetailRejectionReason != null && this.ilstbusExemptionApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (busExemptionApplicationDocumentDetailRejectionReason obj in this.ilstbusExemptionApplicationDocumentDetailRejectionReason)
                {
                    lentExemptionApplicationDocumentDetail.PlstentExemptionApplicationDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentExemptionApplicationDocumentDetail);
            return lentExemptionApplicationDocumentDetail;
        }
        public entExemptionApplicationDocumentDetailList GetProto(List<busExemptionApplicationDocumentDetail> lstbusExemptionApplicationDocumentsDetail)
        {
            entExemptionApplicationDocumentDetailList lentExemptionApplicationDocumentsDetailList = new entExemptionApplicationDocumentDetailList();
            if (lstbusExemptionApplicationDocumentsDetail != null && lstbusExemptionApplicationDocumentsDetail.Count > 0)
            {
                foreach (busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentsDetail in lstbusExemptionApplicationDocumentsDetail)
                {
                    lentExemptionApplicationDocumentsDetailList.PlstentExemptionApplicationDocumentDetail.Add(lbusExemptionApplicationDocumentsDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentExemptionApplicationDocumentsDetailList);
            return lentExemptionApplicationDocumentsDetailList;
        }
    }
}
