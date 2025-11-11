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
    public partial class busImmigrationSearchApplicationDocumentDetail
    {
        public void GetBus(entImmigrationSearchApplicationDocumentDetail aentImmigrationSearchApplicationDocumentDetail)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationDocumentDetail, this.idoBase);

            this.ientDocumentFile = new entDocumentFile();
            if (aentImmigrationSearchApplicationDocumentDetail.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentImmigrationSearchApplicationDocumentDetail.PentDocumentFile;
            }

            if (aentImmigrationSearchApplicationDocumentDetail.PlstentImmigrationSearchApplicationDocumentDetailRejectionReason != null && aentImmigrationSearchApplicationDocumentDetail.PlstentImmigrationSearchApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (var lentCitizenshipApplicationDocumentDetailRejectionReason in aentImmigrationSearchApplicationDocumentDetail.PlstentImmigrationSearchApplicationDocumentDetailRejectionReason)
                {
                    busImmigrationSearchApplicationDocumentDetailRejectionReason lbusImmigrationSearchApplicationDocumentDetailRejectionReason = new busImmigrationSearchApplicationDocumentDetailRejectionReason();
                    lbusImmigrationSearchApplicationDocumentDetailRejectionReason.GetBus(lentCitizenshipApplicationDocumentDetailRejectionReason);
                    this.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason.Add(lbusImmigrationSearchApplicationDocumentDetailRejectionReason);
                }
            }
        }

        public entImmigrationSearchApplicationDocumentDetail GetProto()
        {
            entImmigrationSearchApplicationDocumentDetail lentImmigrationSearchApplicationDocumentDetail = new entImmigrationSearchApplicationDocumentDetail();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationDocumentDetail);

            lentImmigrationSearchApplicationDocumentDetail.PentDocumentFile = new entDocumentFile();
            if (this.ientDocumentFile != null)
            {
                lentImmigrationSearchApplicationDocumentDetail.PentDocumentFile = this.ientDocumentFile;
                lentImmigrationSearchApplicationDocumentDetail.PentDocumentFile.FileContent = string.Empty;
            }

            if (this.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason != null && this.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason.Count > 0)
            {
                foreach (busImmigrationSearchApplicationDocumentDetailRejectionReason obj in this.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason)
                {
                    lentImmigrationSearchApplicationDocumentDetail.PlstentImmigrationSearchApplicationDocumentDetailRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationDocumentDetail);

            return lentImmigrationSearchApplicationDocumentDetail;
        }

        public entImmigrationSearchApplicationDocumentDetaillist GetProto(List<busImmigrationSearchApplicationDocumentDetail> lstbusImmigrationSearchApplicationDocumentDetail)
        {
            entImmigrationSearchApplicationDocumentDetaillist lstentImmigrationSearchApplicationDocumentDetaillist = new entImmigrationSearchApplicationDocumentDetaillist();
            if (lstbusImmigrationSearchApplicationDocumentDetail != null && lstbusImmigrationSearchApplicationDocumentDetail.Count > 0)
            {
                foreach (busImmigrationSearchApplicationDocumentDetail lbusImmigrationSearchApplicationDocumentDetail in lstbusImmigrationSearchApplicationDocumentDetail)
                {
                    lstentImmigrationSearchApplicationDocumentDetaillist.PlstentImmigrationSearchApplicationDocumentDetail.Add(lbusImmigrationSearchApplicationDocumentDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lstentImmigrationSearchApplicationDocumentDetaillist);
            return lstentImmigrationSearchApplicationDocumentDetaillist;
        }
    }
}
