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
    public partial class busCitizenshipApplication
    {
        public void GetBus(entCitizenshipApplication aentCitizenshipApplication)
        {
            Mapper.GetBus(aentCitizenshipApplication, this.idoBase);

            this.ibusCitizenshipApplicationPrimaryApplicantDetail = new busCitizenshipApplicationPrimaryApplicantDetail();
            if (aentCitizenshipApplication.PentCitizenshipApplicationPrimaryApplicantDetail != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantDetail.GetBus(aentCitizenshipApplication.PentCitizenshipApplicationPrimaryApplicantDetail);
            }

            if (aentCitizenshipApplication.PlstentCitizenshipApplicationDocuments != null && aentCitizenshipApplication.PlstentCitizenshipApplicationDocuments.Count > 0)
            {
                foreach (var obj in aentCitizenshipApplication.PlstentCitizenshipApplicationDocuments)
                {
                    busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
                    lbusCitizenshipApplicationDocuments.GetBus(obj);
                    this.ilstbusCitizenshipApplicationDocuments.Add(lbusCitizenshipApplicationDocuments);
                }
            }

            this.ibusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
            if (aentCitizenshipApplication.PentCitizenshipApplicationDocuments != null)
            {
                this.ibusCitizenshipApplicationDocuments.GetBus(aentCitizenshipApplication.PentCitizenshipApplicationDocuments);
            }

            this.ibusCitizenshipApplicationRequiredInfoDocuments = new busCitizenshipApplicationDocuments();
            if (aentCitizenshipApplication.PentCitizenshipApplicationRequiredInfoDocuments != null)
            {
                this.ibusCitizenshipApplicationRequiredInfoDocuments.GetBus(aentCitizenshipApplication.PentCitizenshipApplicationRequiredInfoDocuments);
            }

            this.ientCitizenshipDocumentFile = new entDocumentFile();
            if (aentCitizenshipApplication.PentCitizenshipDocumentFile != null)
            {
                this.ientCitizenshipDocumentFile = aentCitizenshipApplication.PentCitizenshipDocumentFile;
            }
        }

        public entCitizenshipApplication GetProto()
        {
            entCitizenshipApplication lentCitizenshipApplication = new entCitizenshipApplication();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplication);

            //lentCitizenshipApplication.CurrentlyOutsideOfFiji = this.idoBase.currently_outside_of_fiji;

            if (this.ibusCitizenshipApplicationPrimaryApplicantDetail != null)
            {
                lentCitizenshipApplication.PentCitizenshipApplicationPrimaryApplicantDetail = new entCitizenshipApplicationPrimaryApplicantDetail();
                lentCitizenshipApplication.PentCitizenshipApplicationPrimaryApplicantDetail = this.ibusCitizenshipApplicationPrimaryApplicantDetail.GetProto();
            }


            if (this.ilstbusCitizenshipApplicationDocuments != null && this.ilstbusCitizenshipApplicationDocuments.Count > 0)
            {
                foreach (busCitizenshipApplicationDocuments obj in this.ilstbusCitizenshipApplicationDocuments)
                {
                    lentCitizenshipApplication.PlstentCitizenshipApplicationDocuments.Add(obj.GetProto());
                }
            }
            lentCitizenshipApplication.PentCitizenshipApplicationDocuments = new entCitizenshipApplicationDocuments();
            if (this.ibusCitizenshipApplicationDocuments != null)
            {
                lentCitizenshipApplication.PentCitizenshipApplicationDocuments = this.ibusCitizenshipApplicationDocuments.GetProto();
            }

            lentCitizenshipApplication.PentCitizenshipApplicationRequiredInfoDocuments = new entCitizenshipApplicationDocuments();
            if (this.ibusCitizenshipApplicationRequiredInfoDocuments != null)
            {
                lentCitizenshipApplication.PentCitizenshipApplicationRequiredInfoDocuments = this.ibusCitizenshipApplicationRequiredInfoDocuments.GetProto();
            }

            lentCitizenshipApplication.PentCitizenshipDocumentFile = new entDocumentFile();
            if (this.ientCitizenshipDocumentFile != null)
            {
                lentCitizenshipApplication.PentCitizenshipDocumentFile = this.ientCitizenshipDocumentFile;
                lentCitizenshipApplication.PentCitizenshipDocumentFile.FileContent = string.Empty;
            }

            CommonMapper.SetMessages(this, lentCitizenshipApplication);
            return lentCitizenshipApplication;
        }
    }
}
