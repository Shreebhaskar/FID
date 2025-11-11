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
    public partial class busVisitorsVisaApplicationDocumentDetail
    {
        public void GetBus(entVisitorsVisaApplicationDocumentDetail aentVisitorsVisaApplicationDocumentDetail)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationDocumentDetail, this.idoBase);

            if (aentVisitorsVisaApplicationDocumentDetail.PentVisitorsVisaApplicationDocumentDetailRejectionReason != null && aentVisitorsVisaApplicationDocumentDetail.PentVisitorsVisaApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentVisitorsVisaApplicationDocumentDetailRejectionReason in aentVisitorsVisaApplicationDocumentDetail.PentVisitorsVisaApplicationDocumentDetailRejectionReason)
                {
                    busVisitorsVisaApplicationDocumentDetailRejectionReason lbusVisitorsVisaApplicationDocumentDetailRejectionReason = new busVisitorsVisaApplicationDocumentDetailRejectionReason();
                    lbusVisitorsVisaApplicationDocumentDetailRejectionReason.GetBus(lentVisitorsVisaApplicationDocumentDetailRejectionReason);
                    this.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons.Add(lbusVisitorsVisaApplicationDocumentDetailRejectionReason);
                }
            }

            this.ientDocumentFile = new entDocumentFile();
            if (aentVisitorsVisaApplicationDocumentDetail.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentVisitorsVisaApplicationDocumentDetail.PentDocumentFile;
            }


        }

        public entVisitorsVisaApplicationDocumentDetail GetProto()
        {
            entVisitorsVisaApplicationDocumentDetail lentVisitorsVisaApplicationDocumentDetail = new entVisitorsVisaApplicationDocumentDetail();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationDocumentDetail);

            if (this.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons != null && this.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons.Count > 0)
            {
                foreach (busVisitorsVisaApplicationDocumentDetailRejectionReason obj in this.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons)
                {
                    lentVisitorsVisaApplicationDocumentDetail.PentVisitorsVisaApplicationDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }
            lentVisitorsVisaApplicationDocumentDetail.PentDocumentFile = new entDocumentFile();
            if (this.ientDocumentFile != null)
            {
                lentVisitorsVisaApplicationDocumentDetail.PentDocumentFile = this.ientDocumentFile;
            }

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationDocumentDetail);
            return lentVisitorsVisaApplicationDocumentDetail;
        }
        public entVisitorsVisaApplicationDocumentDetailList GetProto(List<busVisitorsVisaApplicationDocumentDetail> lstbusVisitorsVisaApplicationDocumentDetail)
        {
            entVisitorsVisaApplicationDocumentDetailList lentVisitorsVisaApplicationDocumentDetailList = new entVisitorsVisaApplicationDocumentDetailList();
            if (lstbusVisitorsVisaApplicationDocumentDetail != null && lstbusVisitorsVisaApplicationDocumentDetail.Count > 0)
            {
                foreach (busVisitorsVisaApplicationDocumentDetail lbusVisitorsVisaApplicationDocumentDetail in lstbusVisitorsVisaApplicationDocumentDetail)
                {
                    lentVisitorsVisaApplicationDocumentDetailList.PententVisitorsVisaApplicationDocumentDetail.Add(lbusVisitorsVisaApplicationDocumentDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationDocumentDetailList);
            return lentVisitorsVisaApplicationDocumentDetailList;
        }
    }
}
