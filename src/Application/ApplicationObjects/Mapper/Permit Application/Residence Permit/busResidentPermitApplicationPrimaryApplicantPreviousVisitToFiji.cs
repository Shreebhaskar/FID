using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji aentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji, this.idoBase);
        }

        public entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji);
            return lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji;
        }
        public entResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList GetProto(List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji, busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji abusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji)
        {
            entResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList = new entResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList();
            foreach (busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji in lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji)
            {
                lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList.PlstentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.Add(lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto());
            }

            CommonMapper.SetMessages(abusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji, lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList);
            return lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList;
        }
    }


}
