using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplication
    {
        public void GetBus(entImmigrationSearchApplication aentImmigrationSearchApplication)
        {
            Mapper.GetBus(aentImmigrationSearchApplication, this.idoBase);

            this.ibusImmigrationSearchApplicationPrimaryApplicantDetail = new busImmigrationSearchApplicationPrimaryApplicantDetail();
            if (aentImmigrationSearchApplication.PentImmigrationSearchApplicationPrimaryApplicantDetail != null)
            {
                this.ibusImmigrationSearchApplicationPrimaryApplicantDetail.GetBus(aentImmigrationSearchApplication.PentImmigrationSearchApplicationPrimaryApplicantDetail);
            }

            if (aentImmigrationSearchApplication.PlstentImmigrationSearchApplicationDocuments != null && aentImmigrationSearchApplication.PlstentImmigrationSearchApplicationDocuments.Count > 0)
            {
                foreach (var obj in aentImmigrationSearchApplication.PlstentImmigrationSearchApplicationDocuments)
                {
                    busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
                    lbusImmigrationSearchApplicationDocuments.GetBus(obj);
                    this.ilstbusImmigrationSearchApplicationDocuments.Add(lbusImmigrationSearchApplicationDocuments);
                }
            }

            this.lbusImmigrationSearchApplicationRequiredInfoDocuments = new busImmigrationSearchApplicationDocuments();
            if (aentImmigrationSearchApplication.PentImmigrationSearchApplicationDocumentsRequiredInfo != null)
            {
                this.lbusImmigrationSearchApplicationRequiredInfoDocuments.GetBus(aentImmigrationSearchApplication.PentImmigrationSearchApplicationDocumentsRequiredInfo);
            }

            this.ibusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
            if (aentImmigrationSearchApplication.PentImmigrationSearchApplicationDocuments != null)
            {
                this.ibusImmigrationSearchApplicationDocuments.GetBus(aentImmigrationSearchApplication.PentImmigrationSearchApplicationDocuments);
            }

            if (aentImmigrationSearchApplication.LstentImmigrationSearchApplicantPassportDetails != null && aentImmigrationSearchApplication.LstentImmigrationSearchApplicantPassportDetails.Count > 0)
            {
                foreach (var obj in aentImmigrationSearchApplication.LstentImmigrationSearchApplicantPassportDetails)
                {
                    busImmigrationSearchApplicantPassportDetails lbusImmigrationSearchApplicantPassportDetails = new busImmigrationSearchApplicantPassportDetails();
                    lbusImmigrationSearchApplicantPassportDetails.GetBus(obj);
                    this.ilstbusImmigrationSearchApplicantPassportDetails.Add(lbusImmigrationSearchApplicantPassportDetails);
                }
            }

            if (aentImmigrationSearchApplication.LstentImmigrationSearchApplicantPermitDetails != null && aentImmigrationSearchApplication.LstentImmigrationSearchApplicantPermitDetails.Count > 0)
            {
                foreach (var obj in aentImmigrationSearchApplication.LstentImmigrationSearchApplicantPermitDetails)
                {
                    busImmigrationSearchApplicantPermitDetails lbusImmigrationSearchApplicantPermitDetails = new busImmigrationSearchApplicantPermitDetails();
                    lbusImmigrationSearchApplicantPermitDetails.GetBus(obj);
                    this.ilstbusImmigrationSearchApplicantPermitDetails.Add(lbusImmigrationSearchApplicantPermitDetails);
                }
            }

            if (aentImmigrationSearchApplication.LstentImmigrationSearchApplicantTravelHistoryDetails != null && aentImmigrationSearchApplication.LstentImmigrationSearchApplicantTravelHistoryDetails.Count > 0)
            {
                foreach (var obj in aentImmigrationSearchApplication.LstentImmigrationSearchApplicantTravelHistoryDetails)
                {
                    busImmigrationSearchApplicantTravelHistoryDetails lbusImmigrationSearchApplicantTravelHistoryDetails = new busImmigrationSearchApplicantTravelHistoryDetails();
                    lbusImmigrationSearchApplicantTravelHistoryDetails.GetBus(obj);
                    this.ilstbusImmigrationSearchApplicantTravelHistoryDetails.Add(lbusImmigrationSearchApplicantTravelHistoryDetails);
                }
            }

            this.ibusImmigrationSearchApplicantExemptionbyDesentQualify = new busImmigrationSearchApplicantExemptionbyDesentQualify();
            if (aentImmigrationSearchApplication.PentImmigrationSearchApplicantExemptionbyDesentQualify != null)
            {
                this.ibusImmigrationSearchApplicantExemptionbyDesentQualify.GetBus(aentImmigrationSearchApplication.PentImmigrationSearchApplicantExemptionbyDesentQualify);
            }
        }

        public entImmigrationSearchApplication GetProto()
        {
            entImmigrationSearchApplication lentImmigrationSearchApplication = new entImmigrationSearchApplication();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplication);

            if (this.ibusImmigrationSearchApplicationPrimaryApplicantDetail != null)
            {
                lentImmigrationSearchApplication.PentImmigrationSearchApplicationPrimaryApplicantDetail = new entImmigrationSearchApplicationPrimaryApplicantDetail();
                lentImmigrationSearchApplication.PentImmigrationSearchApplicationPrimaryApplicantDetail = this.ibusImmigrationSearchApplicationPrimaryApplicantDetail.GetProto();
            }


            if (this.ilstbusImmigrationSearchApplicationDocuments != null && this.ilstbusImmigrationSearchApplicationDocuments.Count > 0)
            {
                foreach (busImmigrationSearchApplicationDocuments obj in this.ilstbusImmigrationSearchApplicationDocuments)
                {
                    lentImmigrationSearchApplication.PlstentImmigrationSearchApplicationDocuments.Add(obj.GetProto());
                }
            }
            lentImmigrationSearchApplication.PentImmigrationSearchApplicationDocuments = new entImmigrationSearchApplicationDocuments();
            if (this.ibusImmigrationSearchApplicationDocuments != null)
            {
                lentImmigrationSearchApplication.PentImmigrationSearchApplicationDocuments = this.ibusImmigrationSearchApplicationDocuments.GetProto();
            }

            lentImmigrationSearchApplication.PentImmigrationSearchApplicationDocumentsRequiredInfo = new entImmigrationSearchApplicationDocuments();
            if (this.lbusImmigrationSearchApplicationRequiredInfoDocuments != null)
            {
                lentImmigrationSearchApplication.PentImmigrationSearchApplicationDocumentsRequiredInfo = this.lbusImmigrationSearchApplicationRequiredInfoDocuments.GetProto();
            }

            if (this.ilstbusImmigrationSearchApplicantPassportDetails != null && this.ilstbusImmigrationSearchApplicantPassportDetails.Count > 0)
            {
                foreach (var obj in this.ilstbusImmigrationSearchApplicantPassportDetails)
                {
                    lentImmigrationSearchApplication.LstentImmigrationSearchApplicantPassportDetails.Add(obj.GetProto());
                }
            }

            if (this.ilstbusImmigrationSearchApplicantPermitDetails != null && this.ilstbusImmigrationSearchApplicantPermitDetails.Count > 0)
            {
                foreach (var obj in this.ilstbusImmigrationSearchApplicantPermitDetails)
                {
                    lentImmigrationSearchApplication.LstentImmigrationSearchApplicantPermitDetails.Add(obj.GetProto());
                }
            }

            if (this.ilstbusImmigrationSearchApplicantTravelHistoryDetails != null && this.ilstbusImmigrationSearchApplicantTravelHistoryDetails.Count > 0)
            {
                foreach (var obj in this.ilstbusImmigrationSearchApplicantTravelHistoryDetails)
                {
                    lentImmigrationSearchApplication.LstentImmigrationSearchApplicantTravelHistoryDetails.Add(obj.GetProto());
                }
            }

            lentImmigrationSearchApplication.PentImmigrationSearchApplicantExemptionbyDesentQualify = new entImmigrationSearchApplicantExemptionbyDesentQualify();
            if (this.ibusImmigrationSearchApplicantExemptionbyDesentQualify != null)
            {
                lentImmigrationSearchApplication.PentImmigrationSearchApplicantExemptionbyDesentQualify = this.ibusImmigrationSearchApplicantExemptionbyDesentQualify.GetProto();
            }

            return lentImmigrationSearchApplication;
        }
    }
}

