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
    public partial class busCitizenshipApplicationDocumentDetail
    {
        public void GetBus(entCitizenshipApplicationDocumentDetail aentCitizenshipApplicationDocumentDetail)
        {
            Mapper.GetBus(aentCitizenshipApplicationDocumentDetail, this.idoBase);

            this.ientDocumentFile = new entDocumentFile();
            if (aentCitizenshipApplicationDocumentDetail.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentCitizenshipApplicationDocumentDetail.PentDocumentFile;
            }

            if (aentCitizenshipApplicationDocumentDetail.PstentCitizenshipApplicationDocumentDetailRejectionReason != null && aentCitizenshipApplicationDocumentDetail.PstentCitizenshipApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentCitizenshipApplicationDocumentDetailRejectionReason in aentCitizenshipApplicationDocumentDetail.PstentCitizenshipApplicationDocumentDetailRejectionReason)
                {
                    busCitizenshipApplicationDocumentDetailRejectionReason LbusCitizenshipApplicationDocumentDetailRejectionReason = new busCitizenshipApplicationDocumentDetailRejectionReason();
                    LbusCitizenshipApplicationDocumentDetailRejectionReason.GetBus(lentCitizenshipApplicationDocumentDetailRejectionReason);
                    this.ilstbusCitizenshipApplicationDocumentDetailRejectionReason.Add(LbusCitizenshipApplicationDocumentDetailRejectionReason);
                }
            }
        }

        public entCitizenshipApplicationDocumentDetail GetProto()
        {
            entCitizenshipApplicationDocumentDetail lentCitizenshipApplicationDocumentDetail = new entCitizenshipApplicationDocumentDetail();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationDocumentDetail);

            lentCitizenshipApplicationDocumentDetail.PentDocumentFile = new entDocumentFile();
            if (this.ientDocumentFile != null)
            {
                lentCitizenshipApplicationDocumentDetail.PentDocumentFile = this.ientDocumentFile;
                lentCitizenshipApplicationDocumentDetail.PentDocumentFile.FileContent = string.Empty;
            }

            if (this.ilstbusCitizenshipApplicationDocumentDetailRejectionReason != null && this.ilstbusCitizenshipApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (busCitizenshipApplicationDocumentDetailRejectionReason obj in this.ilstbusCitizenshipApplicationDocumentDetailRejectionReason)
                {
                    lentCitizenshipApplicationDocumentDetail.PstentCitizenshipApplicationDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentCitizenshipApplicationDocumentDetail);

            return lentCitizenshipApplicationDocumentDetail;
        }


        public entCitizenshipApplicationDocumentDetailList GetProto(List<busCitizenshipApplicationDocumentDetail> lstbusCitizenshipApplicationDocumentDetail,busCitizenshipApplicationDocumentDetail llbusCitizenshipApplicationDocumentDetail)
        {
            entCitizenshipApplicationDocumentDetailList lstentCitizenshipApplicationDocumentDetailList = new entCitizenshipApplicationDocumentDetailList();
            if (lstbusCitizenshipApplicationDocumentDetail != null && lstbusCitizenshipApplicationDocumentDetail.Count > 0)
            {
                foreach (busCitizenshipApplicationDocumentDetail lbusCitizenshipApplicationDocumentDetail in lstbusCitizenshipApplicationDocumentDetail)
                {
                    lstentCitizenshipApplicationDocumentDetailList.PlstentCitizenshipApplicationDocumentDetail.Add(lbusCitizenshipApplicationDocumentDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(llbusCitizenshipApplicationDocumentDetail, lstentCitizenshipApplicationDocumentDetailList);
            return lstentCitizenshipApplicationDocumentDetailList;
        }
    }
}
