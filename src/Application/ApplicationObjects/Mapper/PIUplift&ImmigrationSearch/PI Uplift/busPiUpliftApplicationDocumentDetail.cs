using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationDocumentDetail
    {
        public void GetBus(entPiUpliftApplicationDocumentDetail aentPiUpliftApplicationDocumentDetail)
        {
            Mapper.GetBus(aentPiUpliftApplicationDocumentDetail, this.idoBase);

            this.ientDocumentFile = new entDocumentFile();
            if (aentPiUpliftApplicationDocumentDetail.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentPiUpliftApplicationDocumentDetail.PentDocumentFile;
            }

            if (aentPiUpliftApplicationDocumentDetail.PlstentPiUpliftApplicationDocumentDetailRejectionReason != null && aentPiUpliftApplicationDocumentDetail.PlstentPiUpliftApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentCitizenshipApplicationDocumentDetailRejectionReason in aentPiUpliftApplicationDocumentDetail.PlstentPiUpliftApplicationDocumentDetailRejectionReason)
                {
                    busPiUpliftApplicationDocumentDetailRejectionReason lbusPiUpliftApplicationDocumentDetailRejectionReason = new busPiUpliftApplicationDocumentDetailRejectionReason();
                    lbusPiUpliftApplicationDocumentDetailRejectionReason.GetBus(lentCitizenshipApplicationDocumentDetailRejectionReason);
                    this.ilstbusPiUpliftApplicationDocumentDetailRejectionReason.Add(lbusPiUpliftApplicationDocumentDetailRejectionReason);
                }
            }
        }

        public entPiUpliftApplicationDocumentDetail GetProto()
        {
            entPiUpliftApplicationDocumentDetail lentPiUpliftApplicationDocumentDetail = new entPiUpliftApplicationDocumentDetail();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationDocumentDetail);

            lentPiUpliftApplicationDocumentDetail.PentDocumentFile = new entDocumentFile();
            if (this.ientDocumentFile != null)
            {
                lentPiUpliftApplicationDocumentDetail.PentDocumentFile = this.ientDocumentFile;
                lentPiUpliftApplicationDocumentDetail.PentDocumentFile.FileContent = string.Empty;
            }

            if (this.ilstbusPiUpliftApplicationDocumentDetailRejectionReason != null && this.ilstbusPiUpliftApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (busPiUpliftApplicationDocumentDetailRejectionReason obj in this.ilstbusPiUpliftApplicationDocumentDetailRejectionReason)
                {
                    lentPiUpliftApplicationDocumentDetail.PlstentPiUpliftApplicationDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentPiUpliftApplicationDocumentDetail);

            return lentPiUpliftApplicationDocumentDetail;
        }

        public entPiUpliftApplicationDocumentDetailList GetProto(List<busPiUpliftApplicationDocumentDetail> lstbusPiUpliftApplicationDocumentDetail)
        {
            entPiUpliftApplicationDocumentDetailList lstentPiUpliftApplicationDocumentDetailList = new entPiUpliftApplicationDocumentDetailList();
            if (lstbusPiUpliftApplicationDocumentDetail != null && lstbusPiUpliftApplicationDocumentDetail.Count > 0)
            {
                foreach (busPiUpliftApplicationDocumentDetail lbusPiUpliftApplicationDocumentDetail in lstbusPiUpliftApplicationDocumentDetail)
                {
                    lstentPiUpliftApplicationDocumentDetailList.PlstentPiUpliftApplicationDocumentDetail.Add(lbusPiUpliftApplicationDocumentDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lstentPiUpliftApplicationDocumentDetailList);
            return lstentPiUpliftApplicationDocumentDetailList;
        }
    }
}
