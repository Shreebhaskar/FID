using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{

    public partial class busExemptionApplicationPrimaryApplicantExemptedPersonDetail
    {
        public void GetBus(entExemptionApplicationPrimaryApplicantExemptedPersonDetail aentExemptionApplicationPrimaryApplicantExemptedPersonDetail)
        {
            Mapper.GetBus(aentExemptionApplicationPrimaryApplicantExemptedPersonDetail, this.idoBase);
            if (aentExemptionApplicationPrimaryApplicantExemptedPersonDetail.PlstbusExemptionApplicationExemptedPersonDocuments != null && aentExemptionApplicationPrimaryApplicantExemptedPersonDetail.PlstbusExemptionApplicationExemptedPersonDocuments.Count > 0)
            {
                foreach (var lentExemptionApplicationPrimaryApplicantExemptedPersonDetail in aentExemptionApplicationPrimaryApplicantExemptedPersonDetail.PlstbusExemptionApplicationExemptedPersonDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationDocuments.GetBus(lentExemptionApplicationPrimaryApplicantExemptedPersonDetail);
                    this.ilstbusExemptionApplicationExemptedpersonDocuments.Add(lbusExemptionApplicationDocuments);
                }
            }
        }
        public entExemptionApplicationPrimaryApplicantExemptedPersonDetail GetProto()
        {
            entExemptionApplicationPrimaryApplicantExemptedPersonDetail lentExemptionApplicationPrimaryApplicantExemptedPersonDetail = new entExemptionApplicationPrimaryApplicantExemptedPersonDetail();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationPrimaryApplicantExemptedPersonDetail);
            if (this.ilstbusExemptionApplicationExemptedpersonDocuments != null && this.ilstbusExemptionApplicationExemptedpersonDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationExemptedpersonDocuments)
                {
                    lentExemptionApplicationPrimaryApplicantExemptedPersonDetail.PlstbusExemptionApplicationExemptedPersonDocuments.Add(obj.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantExemptedPersonDetail);
            return lentExemptionApplicationPrimaryApplicantExemptedPersonDetail;
        }
    }
}
