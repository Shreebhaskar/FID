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
    public partial class busImmigrationSearchApplicationAssistingPersonDetail
    {
        public void GetBus(entImmigrationSearchApplicationAssistingPersonDetail aentImmigrationSearchApplicationAssistingPersonDetail)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationAssistingPersonDetail, this.idoBase);

            this.ientbussinessAddress = new entAddress();
            if (aentImmigrationSearchApplicationAssistingPersonDetail.IentbussinessAddress != null)
            {
                this.ientbussinessAddress = aentImmigrationSearchApplicationAssistingPersonDetail.IentbussinessAddress;
            }

            if (aentImmigrationSearchApplicationAssistingPersonDetail.PlstentImmigrationSearchApplicationDocuments != null && aentImmigrationSearchApplicationAssistingPersonDetail.PlstentImmigrationSearchApplicationDocuments.Count > 0)
            {
                foreach (var obj in aentImmigrationSearchApplicationAssistingPersonDetail.PlstentImmigrationSearchApplicationDocuments)
                {
                    busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
                    lbusImmigrationSearchApplicationDocuments.GetBus(obj);

                    if (this.ilstbusImmigrationSearchApplicationDocuments == null)
                    {
                        this.ilstbusImmigrationSearchApplicationDocuments = new List<busImmigrationSearchApplicationDocuments>();
                    }
                    this.ilstbusImmigrationSearchApplicationDocuments.Add(lbusImmigrationSearchApplicationDocuments);
                }
            }
        }

        public entImmigrationSearchApplicationAssistingPersonDetail GetProto()
        {
            entImmigrationSearchApplicationAssistingPersonDetail lentImmigrationSearchApplicationAssistingPersonDetail = new entImmigrationSearchApplicationAssistingPersonDetail();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationAssistingPersonDetail);

            lentImmigrationSearchApplicationAssistingPersonDetail.IentbussinessAddress = new entAddress();
            if (this.ientbussinessAddress != null)
            {
                lentImmigrationSearchApplicationAssistingPersonDetail.IentbussinessAddress = this.ientbussinessAddress;
            }

            if (this.ilstbusImmigrationSearchApplicationDocuments != null && this.ilstbusImmigrationSearchApplicationDocuments.Count > 0)
            {
                foreach (busImmigrationSearchApplicationDocuments obj in this.ilstbusImmigrationSearchApplicationDocuments)
                {
                    lentImmigrationSearchApplicationAssistingPersonDetail.PlstentImmigrationSearchApplicationDocuments.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationAssistingPersonDetail);

            return lentImmigrationSearchApplicationAssistingPersonDetail;
        }
    }
}
