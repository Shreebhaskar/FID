using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji aentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji, this.idoBase);
        }

        public entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji);
            return lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji;
        }

        public entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList GetProto(List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji, busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji abusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji)
        {
            entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList = new entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList();
            foreach (busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji in lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji)
            {
                lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList.PlstentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.Add(lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.GetProto());
            }

            CommonMapper.SetMessages(abusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji, lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList);
            return lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList;
        }
    }
}
