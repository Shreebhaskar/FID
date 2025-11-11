using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji aentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji, this.idoBase);
        }

        public entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji);
            return lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji;
        }

        public entResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList GetProto(List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji, busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji abusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji)
        {
            entResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList = new entResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList();
            foreach (busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji in lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji)
            {
                lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList.PstentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.Add(lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.GetProto());
            }

            CommonMapper.SetMessages(abusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji, lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList);
            return lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList;
        }
    }
}
