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
    public partial class busPiUpliftApplicationAssistingPersonDetail
    {
        public void GetBus(entPiUpliftApplicationAssistingPersonDetail aentPiUpliftApplicationAssistingPersonDetail)
        {
            Mapper.GetBus(aentPiUpliftApplicationAssistingPersonDetail, this.idoBase);

            this.ientbussinessAddress = new entAddress();
            if (aentPiUpliftApplicationAssistingPersonDetail.IentbussinessAddress != null)
            {
                this.ientbussinessAddress = aentPiUpliftApplicationAssistingPersonDetail.IentbussinessAddress;
            }

            if (aentPiUpliftApplicationAssistingPersonDetail.PlstentPiUpliftApplicationAssistingPersonDocuments != null && aentPiUpliftApplicationAssistingPersonDetail.PlstentPiUpliftApplicationAssistingPersonDocuments.Count > 0)
            {
                foreach (var obj in aentPiUpliftApplicationAssistingPersonDetail.PlstentPiUpliftApplicationAssistingPersonDocuments)
                {
                    busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
                    lbusPiUpliftApplicationDocuments.GetBus(obj);

                    if (this.ilstbusPiUpliftApplicationDocuments == null)
                    {
                        this.ilstbusPiUpliftApplicationDocuments = new List<busPiUpliftApplicationDocuments>();
                    }
                    this.ilstbusPiUpliftApplicationDocuments.Add(lbusPiUpliftApplicationDocuments);
                }
            }
        }

        public entPiUpliftApplicationAssistingPersonDetail GetProto()
        {
            entPiUpliftApplicationAssistingPersonDetail lentPiUpliftApplicationAssistingPersonDetail = new entPiUpliftApplicationAssistingPersonDetail();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationAssistingPersonDetail);

            lentPiUpliftApplicationAssistingPersonDetail.IentbussinessAddress = new entAddress();
            if (this.ientbussinessAddress != null)
            {
                lentPiUpliftApplicationAssistingPersonDetail.IentbussinessAddress = this.ientbussinessAddress;
            }

            if (this.ilstbusPiUpliftApplicationDocuments != null && this.ilstbusPiUpliftApplicationDocuments.Count > 0)
            {
                foreach (busPiUpliftApplicationDocuments obj in this.ilstbusPiUpliftApplicationDocuments)
                {
                    lentPiUpliftApplicationAssistingPersonDetail.PlstentPiUpliftApplicationAssistingPersonDocuments.Add(obj.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentPiUpliftApplicationAssistingPersonDetail);

            return lentPiUpliftApplicationAssistingPersonDetail;
        }
    }
}
