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


    public partial class busExemptionApplicationAssistingPersonDetail
    {
        public void GetBus(entExemptionApplicationAssistingPersonDetail aentExemptionApplicationAssistingPersonDetail)
        {
            Mapper.GetBus(aentExemptionApplicationAssistingPersonDetail, this.idoBase);
            if (aentExemptionApplicationAssistingPersonDetail.PlstbusExemptionApplicationAssistingPersonDocuments != null && aentExemptionApplicationAssistingPersonDetail.PlstbusExemptionApplicationAssistingPersonDocuments.Count > 0)
            {
                foreach (var lentExemptionApplicationAssistingPersonDocuments in aentExemptionApplicationAssistingPersonDetail.PlstbusExemptionApplicationAssistingPersonDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationDocuments.GetBus(lentExemptionApplicationAssistingPersonDocuments);
                    this.ilstbusExemptionApplicationAssistingPersonDocuments.Add(lbusExemptionApplicationDocuments);
                }
            }
            this.ientBusinesslocationAddress = new entAddress();
            if (aentExemptionApplicationAssistingPersonDetail.PentBusinesslocationAddress != null)
            {
                this.ientBusinesslocationAddress = aentExemptionApplicationAssistingPersonDetail.PentBusinesslocationAddress;
            }

        }
        public entExemptionApplicationAssistingPersonDetail GetProto()
        {
            entExemptionApplicationAssistingPersonDetail lentExemptionApplicationAssistingPersonDetail = new entExemptionApplicationAssistingPersonDetail();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationAssistingPersonDetail);
            if (this.ilstbusExemptionApplicationAssistingPersonDocuments != null && this.ilstbusExemptionApplicationAssistingPersonDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationAssistingPersonDocuments)
                {
                    lentExemptionApplicationAssistingPersonDetail.PlstbusExemptionApplicationAssistingPersonDocuments.Add(obj.GetProto());
                }
            }
            lentExemptionApplicationAssistingPersonDetail.PentBusinesslocationAddress = new entAddress();
            if (this.ientBusinesslocationAddress != null)
            {
                lentExemptionApplicationAssistingPersonDetail.PentBusinesslocationAddress = this.ientBusinesslocationAddress;
            }
            CommonMapper.SetMessages(this, lentExemptionApplicationAssistingPersonDetail);
            return lentExemptionApplicationAssistingPersonDetail;
        }
    }
}
