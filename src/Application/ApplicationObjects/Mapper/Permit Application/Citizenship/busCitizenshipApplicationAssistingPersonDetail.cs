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
    public partial class busCitizenshipApplicationAssistingPersonDetail
    {
        public void GetBus(entCitizenshipApplicationAssistingPersonDetail aentCitizenshipApplicationAssistingPersonDetail)
        {
            Mapper.GetBus(aentCitizenshipApplicationAssistingPersonDetail, this.idoBase);

            this.ientbussinessAddress = new entAddress();
            if (aentCitizenshipApplicationAssistingPersonDetail.IentbussinessAddress != null)
            {
                this.ientbussinessAddress = aentCitizenshipApplicationAssistingPersonDetail.IentbussinessAddress;
            }

            if (aentCitizenshipApplicationAssistingPersonDetail.PlstbusentCitizenshipAssistingPersonDocuments != null && aentCitizenshipApplicationAssistingPersonDetail.PlstbusentCitizenshipAssistingPersonDocuments.Count > 0)
            {
                foreach (var obj in aentCitizenshipApplicationAssistingPersonDetail.PlstbusentCitizenshipAssistingPersonDocuments)
                {
                    busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
                    lbusCitizenshipApplicationDocuments.GetBus(obj);

                    if(this.ilstbusCitizenshipApplicationDocuments == null)
                    {
                        this.ilstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
                    }
                    this.ilstbusCitizenshipApplicationDocuments.Add(lbusCitizenshipApplicationDocuments);
                }
            }
        }

        public entCitizenshipApplicationAssistingPersonDetail GetProto()
        {
            entCitizenshipApplicationAssistingPersonDetail lentCitizenshipApplicationAssistingPersonDetail = new entCitizenshipApplicationAssistingPersonDetail();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationAssistingPersonDetail);

            lentCitizenshipApplicationAssistingPersonDetail.IentbussinessAddress = new entAddress();
            if (this.ientbussinessAddress != null)
            {
                lentCitizenshipApplicationAssistingPersonDetail.IentbussinessAddress = this.ientbussinessAddress;
            }

            if (this.ilstbusCitizenshipApplicationDocuments != null && this.ilstbusCitizenshipApplicationDocuments.Count > 0)
            {
                foreach (busCitizenshipApplicationDocuments obj in this.ilstbusCitizenshipApplicationDocuments)
                {
                    lentCitizenshipApplicationAssistingPersonDetail.PlstbusentCitizenshipAssistingPersonDocuments.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentCitizenshipApplicationAssistingPersonDetail);

            return lentCitizenshipApplicationAssistingPersonDetail;
        }
    }
}
