using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplication
    {
        public void GetBus(entPiUpliftApplication aentPiUpliftApplication)
        {
            Mapper.GetBus(aentPiUpliftApplication, this.idoBase);


            this.ibusPiUpliftApplicationPrimaryApplicantDetail = new busPiUpliftApplicationPrimaryApplicantDetail();
            if (aentPiUpliftApplication.PentPiUpliftApplicationPrimaryApplicantDetail != null)
            {
                this.ibusPiUpliftApplicationPrimaryApplicantDetail.GetBus(aentPiUpliftApplication.PentPiUpliftApplicationPrimaryApplicantDetail);
            }

            if (aentPiUpliftApplication.PlstentPiUpliftApplicationDocuments != null && aentPiUpliftApplication.PlstentPiUpliftApplicationDocuments.Count > 0)
            {
                foreach (var obj in aentPiUpliftApplication.PlstentPiUpliftApplicationDocuments)
                {
                    busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
                    lbusPiUpliftApplicationDocuments.GetBus(obj);
                    this.ilstbusPiUpliftApplicationDocuments.Add(lbusPiUpliftApplicationDocuments);
                }
            }

            this.lbusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
            if (aentPiUpliftApplication.PentPiUpliftApplicationDocuments != null)
            {
                this.lbusPiUpliftApplicationDocuments.GetBus(aentPiUpliftApplication.PentPiUpliftApplicationDocuments);
            }

            this.lbusPiUpliftApplicationRequiredInfoDocuments = new busPiUpliftApplicationDocuments();
            if (aentPiUpliftApplication.PentPiUpliftApplicationDocumentsRequiredInfo != null)
            {
                this.lbusPiUpliftApplicationRequiredInfoDocuments.GetBus(aentPiUpliftApplication.PentPiUpliftApplicationDocumentsRequiredInfo);
            }
        }

        public entPiUpliftApplication GetProto()
        {
            entPiUpliftApplication lentPiUpliftApplication = new entPiUpliftApplication();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplication);

            if (this.ibusPiUpliftApplicationPrimaryApplicantDetail != null)
            {
                lentPiUpliftApplication.PentPiUpliftApplicationPrimaryApplicantDetail = new entPiUpliftApplicationPrimaryApplicantDetail();
                lentPiUpliftApplication.PentPiUpliftApplicationPrimaryApplicantDetail = this.ibusPiUpliftApplicationPrimaryApplicantDetail.GetProto();
            }


            if (this.ilstbusPiUpliftApplicationDocuments != null && this.ilstbusPiUpliftApplicationDocuments.Count > 0)
            {
                foreach (busPiUpliftApplicationDocuments obj in this.ilstbusPiUpliftApplicationDocuments)
                {
                    lentPiUpliftApplication.PlstentPiUpliftApplicationDocuments.Add(obj.GetProto());
                }
            }
            lentPiUpliftApplication.PentPiUpliftApplicationDocuments = new entPiUpliftApplicationDocuments();
            if (this.lbusPiUpliftApplicationDocuments != null)
            {
                lentPiUpliftApplication.PentPiUpliftApplicationDocuments = this.lbusPiUpliftApplicationDocuments.GetProto();
            }

            lentPiUpliftApplication.PentPiUpliftApplicationDocumentsRequiredInfo = new entPiUpliftApplicationDocuments();
            if (this.lbusPiUpliftApplicationRequiredInfoDocuments != null)
            {
                lentPiUpliftApplication.PentPiUpliftApplicationDocumentsRequiredInfo = this.lbusPiUpliftApplicationRequiredInfoDocuments.GetProto();
            }

            CommonMapper.SetMessages(this, lentPiUpliftApplication);

            return lentPiUpliftApplication;
        }
    }
}
