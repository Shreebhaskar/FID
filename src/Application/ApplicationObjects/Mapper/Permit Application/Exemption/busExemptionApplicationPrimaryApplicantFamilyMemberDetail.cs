using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationPrimaryApplicantFamilyMemberDetail
    {
        public void GetBus(entExemptionApplicationPrimaryApplicantFamilyMemberDetail aentExemptionApplicationPrimaryApplicantFamilyMemberDetail)
        {
            Mapper.GetBus(aentExemptionApplicationPrimaryApplicantFamilyMemberDetail, this.idoBase);

            if (aentExemptionApplicationPrimaryApplicantFamilyMemberDetail.PlstbusExemptionApplicationFijiCitizenParentDocuments != null && aentExemptionApplicationPrimaryApplicantFamilyMemberDetail.PlstbusExemptionApplicationFijiCitizenParentDocuments.Count > 0)
            {
                foreach (var lentExemptionApplicationGuardianDetailsInFiji in aentExemptionApplicationPrimaryApplicantFamilyMemberDetail.PlstbusExemptionApplicationFijiCitizenParentDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationDocuments.GetBus(lentExemptionApplicationGuardianDetailsInFiji);
                    this.ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments.Add(lbusExemptionApplicationDocuments);
                }
            }
        }
        public entExemptionApplicationPrimaryApplicantFamilyMemberDetail GetProto()
        {
            entExemptionApplicationPrimaryApplicantFamilyMemberDetail lentExemptionApplicationPrimaryApplicantFamilyMemberDetail = new entExemptionApplicationPrimaryApplicantFamilyMemberDetail();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationPrimaryApplicantFamilyMemberDetail);
            if (this.ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments != null && this.ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments)
                {
                    lentExemptionApplicationPrimaryApplicantFamilyMemberDetail.PlstbusExemptionApplicationFijiCitizenParentDocuments.Add(obj.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantFamilyMemberDetail);
            return lentExemptionApplicationPrimaryApplicantFamilyMemberDetail;
        }
    }
}
