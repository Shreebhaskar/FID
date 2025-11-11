using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationPrimaryApplicantEmploymentDetail
    {
        public void GetBus(entExemptionApplicationPrimaryApplicantEmploymentDetail abusExemptionApplicationPrimaryApplicantEmploymentDetail)
        {
            Mapper.GetBus(abusExemptionApplicationPrimaryApplicantEmploymentDetail, this.idoBase);
            if (abusExemptionApplicationPrimaryApplicantEmploymentDetail.PlstbusExemptionApplicationEmployemnetPersonDocuments != null && abusExemptionApplicationPrimaryApplicantEmploymentDetail.PlstbusExemptionApplicationEmployemnetPersonDocuments.Count > 0)
            {
                foreach (var lentExemptionApplicationPrimaryApplicantEmploymentDetail in abusExemptionApplicationPrimaryApplicantEmploymentDetail.PlstbusExemptionApplicationEmployemnetPersonDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationDocuments.GetBus(lentExemptionApplicationPrimaryApplicantEmploymentDetail);
                    this.ilstbusExemptionApplicationEmployemnetPersonDocuments.Add(lbusExemptionApplicationDocuments);
                }
            }
        }
        public entExemptionApplicationPrimaryApplicantEmploymentDetail GetProto()
        {
            entExemptionApplicationPrimaryApplicantEmploymentDetail lentExemptionApplicationPrimaryApplicantEmploymentDetail = new entExemptionApplicationPrimaryApplicantEmploymentDetail();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationPrimaryApplicantEmploymentDetail);
            if (this.ilstbusExemptionApplicationEmployemnetPersonDocuments != null && this.ilstbusExemptionApplicationEmployemnetPersonDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationEmployemnetPersonDocuments)
                {
                    lentExemptionApplicationPrimaryApplicantEmploymentDetail.PlstbusExemptionApplicationEmployemnetPersonDocuments.Add(obj.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantEmploymentDetail);
            return lentExemptionApplicationPrimaryApplicantEmploymentDetail;
        }
    }
}
