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
    public partial class busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji
    {
        public void GetBus(entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji aentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji, this.idoBase);

            this.icontact_person_residential_address = new entAddress();
            if (aentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.IcontactPersonResidentialAddress != null)
            {
                this.icontact_person_residential_address = aentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.IcontactPersonResidentialAddress;
            }

        }

        public entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji GetProto()
        {
            entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji);

            lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.IcontactPersonResidentialAddress = new entAddress();
            if (this.icontact_person_residential_address != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.IcontactPersonResidentialAddress = this.icontact_person_residential_address;
            }


            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji);

            return lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji;
        }


        public entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList GetProto(List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji)
        {
            entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList = new entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList();
            foreach (busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji in lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji)
            {
                lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList.PlstentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.Add(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.GetProto());
            }

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList);
            return lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList;
        }
    }
}
