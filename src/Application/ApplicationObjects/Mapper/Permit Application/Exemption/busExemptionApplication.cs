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
    public partial class busExemptionApplication
    {
        public void GetBus(entExemptionApplication aentExemptionApplication)
        {
            Mapper.GetBus(aentExemptionApplication, this.idoBase);

            this.ibusExemptionApplicationPrimaryApplicantDetail = new busExemptionApplicationPrimaryApplicantDetail();
            if (aentExemptionApplication.PentExemptionApplicationPrimaryApplicantDetail != null)
            {
                //  entExemptionApplication aentExemptionApplication = new entExemptionApplication();
                this.ibusExemptionApplicationPrimaryApplicantDetail.GetBus(aentExemptionApplication.PentExemptionApplicationPrimaryApplicantDetail);
            }

            this.ibusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
            if (aentExemptionApplication.PentExemptionApplicationDocuments != null)
            {
                //  entExemptionApplication aentExemptionApplication = new entExemptionApplication();
                this.ibusExemptionApplicationDocuments.GetBus(aentExemptionApplication.PentExemptionApplicationDocuments);
            }
            this.ibusExemptionExistingPermitApplication = new busExemptionExistingPermitApplication();
            if (aentExemptionApplication.PentExemptionExistingPermitApplication != null)
            {
                //  entExemptionApplication aentExemptionApplication = new entExemptionApplication();
                this.ibusExemptionExistingPermitApplication.GetBus(aentExemptionApplication.PentExemptionExistingPermitApplication);
            }
            if (aentExemptionApplication.PlstentExemptionExistingPermitApplication != null && aentExemptionApplication.PlstentExemptionExistingPermitApplication.Count > 0)
            {
                foreach (var PentExemptionExistingPermitApplication in aentExemptionApplication.PlstentExemptionExistingPermitApplication)
                {
                    busExemptionExistingPermitApplication lbusExemptionExistingPermitApplication = new busExemptionExistingPermitApplication();
                    lbusExemptionExistingPermitApplication.GetBus(PentExemptionExistingPermitApplication);
                    this.ilstbusExemptionExistingPermitApplication.Add(lbusExemptionExistingPermitApplication);
                }
            }
        
        }
        public entExemptionApplication GetProto()
        {
            entExemptionApplication lentExemptionApplication = new entExemptionApplication();
            Mapper.GetProto(this.idoBase, lentExemptionApplication);
            if (!string.IsNullOrWhiteSpace( this.idoBase.currently_outside_of_fiji))
            {
                lentExemptionApplication.CurrentlyOutsideOfFiji = this.idoBase.currently_outside_of_fiji;

            }

            if (this.ibusExemptionApplicationPrimaryApplicantDetail != null)
            {
                lentExemptionApplication.PentExemptionApplicationPrimaryApplicantDetail = new entExemptionApplicationPrimaryApplicantDetail();
                lentExemptionApplication.PentExemptionApplicationPrimaryApplicantDetail = this.ibusExemptionApplicationPrimaryApplicantDetail.GetProto();
            }
            else
            {
                lentExemptionApplication.PentExemptionApplicationPrimaryApplicantDetail = new entExemptionApplicationPrimaryApplicantDetail();
            }

            if (this.ibusExemptionApplicationDocuments != null)
            {
                lentExemptionApplication.PentExemptionApplicationDocuments = new entExemptionApplicationDocuments();
                lentExemptionApplication.PentExemptionApplicationDocuments = this.ibusExemptionApplicationDocuments.GetProto();
            }
            else
            {
                lentExemptionApplication.PentExemptionApplicationDocuments = new entExemptionApplicationDocuments();
            }
            if (this.ibusExemptionExistingPermitApplication != null)
            {
                lentExemptionApplication.PentExemptionExistingPermitApplication = new entExemptionExistingPermitApplication();
                lentExemptionApplication.PentExemptionExistingPermitApplication = this.ibusExemptionExistingPermitApplication.GetProto();
            }
            else
            {
                lentExemptionApplication.PentExemptionExistingPermitApplication = new entExemptionExistingPermitApplication();
            }

            if (this.ilstbusExemptionExistingPermitApplication != null && this.ilstbusExemptionExistingPermitApplication.Count > 0)
            {
                foreach (busExemptionExistingPermitApplication obj in this.ilstbusExemptionExistingPermitApplication)
                {
                    lentExemptionApplication.PlstentExemptionExistingPermitApplication.Add(obj.GetProto());
                }
            }
          
            CommonMapper.SetMessages(this, lentExemptionApplication);
            return lentExemptionApplication;
        }
    }
}
