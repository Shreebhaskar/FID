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
    public partial class busResidentPermitApplicationPrimaryApplicantContactDetailInFiji
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantContactDetailInFiji aentResidentPermitApplicationPrimaryApplicantContactDetailInFiji)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantContactDetailInFiji, this.idoBase);
            this.ientResidentialAddress = new entAddress();
            if (aentResidentPermitApplicationPrimaryApplicantContactDetailInFiji.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentResidentPermitApplicationPrimaryApplicantContactDetailInFiji.IentResidentialAddress;
            }
        }

        public entResidentPermitApplicationPrimaryApplicantContactDetailInFiji GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantContactDetailInFiji lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new entResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji);
            lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji.IentResidentialAddress = this.ientResidentialAddress;
            }


            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji);
            return lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji;
        }
        public entResidentPermitApplicationPrimaryApplicantContactDetailInFijiList GetProto(List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji, busResidentPermitApplicationPrimaryApplicantContactDetailInFiji abusResidentPermitApplicationPrimaryApplicantContactDetailInFiji)
        {
            entResidentPermitApplicationPrimaryApplicantContactDetailInFijiList lentResidentPermitApplicationPrimaryApplicantContactDetailInFijiList = new entResidentPermitApplicationPrimaryApplicantContactDetailInFijiList();
            foreach (busResidentPermitApplicationPrimaryApplicantContactDetailInFiji lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji in lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji)
            {
                lentResidentPermitApplicationPrimaryApplicantContactDetailInFijiList.PlstentResidentPermitApplicationPrimaryApplicantContactDetailInFiji.Add(lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto());
            }

            CommonMapper.SetMessages(abusResidentPermitApplicationPrimaryApplicantContactDetailInFiji, lentResidentPermitApplicationPrimaryApplicantContactDetailInFijiList);
            return lentResidentPermitApplicationPrimaryApplicantContactDetailInFijiList;
        }
    }
}
