using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationPrimaryApplicantDetail
    {
        public void GetBus(entImmigrationSearchApplicationPrimaryApplicantDetail aentImmigrationSearchApplicationPrimaryApplicantDetail)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail, this.idoBase);

            this.ientResidentialAddress = new entAddress();
            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentImmigrationSearchApplicationPrimaryApplicantDetail.IentResidentialAddress;
            }

            this.ientPostalAddress = new entAddress();
            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.IentPostalAddress != null)
            {
                this.ientPostalAddress = aentImmigrationSearchApplicationPrimaryApplicantDetail.IentPostalAddress;
            }

            //this.ientIntendedResidentialAddress = new entAddress();
            //if (aentPiUpliftApplicationPrimaryApplicantDetail.IntendedFijiResidentialAddressId != null)
            //{
            //    this.ientIntendedResidentialAddress = aentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress;
            //}

            //this.ientIntendedPostalAddress = new entAddress();
            //if (aentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedPostalAddress != null)
            //{
            //    this.ientIntendedPostalAddress = aentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedPostalAddress;
            //}

            this.ibusImmigrationSearchApplicationApplicantOtherCurrentPassport = new busImmigrationSearchApplicationApplicantOtherCurrentPassport();
            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationApplicantOtherCurrentPassport != null)
            {
                this.ibusImmigrationSearchApplicationApplicantOtherCurrentPassport.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationApplicantOtherCurrentPassport);
            }

            this.ibusImmigrationSearchApplicationApplicantOtherPreviousPassport = new busImmigrationSearchApplicationApplicantOtherPreviousPassport();
            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationApplicantOtherPreviousPassport != null)
            {
                this.ibusImmigrationSearchApplicationApplicantOtherPreviousPassport.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationApplicantOtherPreviousPassport);
            }

            this.ibusImmigrationSearchApplicationAssistingPersonDetail = new busImmigrationSearchApplicationAssistingPersonDetail();
            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationAssistingPersonDetail != null)
            {
                this.ibusImmigrationSearchApplicationAssistingPersonDetail.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationAssistingPersonDetail);
            }

            //this.ibusImmigrationSearchApplicationAuthorizedRecipientsInformation = new busImmigrationSearchApplicationAuthorizedRecipientsInformation();
            //if (aentImmigrationSearchApplicationPrimaryApplicantDetail.p != null)
            //{
            //    this.ibusImmigrationSearchApplicationAuthorizedRecipientsInformation.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAuthorizedRecipientsInformation);
            //}

            this.ibusImmigrationSearchApplicationPermitDetails = new busImmigrationSearchApplicationPermitDetails();
            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationPermitDetails != null)
            {
                this.ibusImmigrationSearchApplicationPermitDetails.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationPermitDetails);
            }

            this.lbusImmigrationSearchFees = new busImmigrationSearchFees();
            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchFees != null)
            {
                this.lbusImmigrationSearchFees.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchFees);
            }

            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationDeclaration != null && aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationDeclaration.Count > 0)
            {
                foreach (var lentCitizenshipApplicationDeclaration in aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationDeclaration)
                {
                    busImmigrationSearchApplicationDeclaration lbusImmigrationSearchApplicationDeclaration = new busImmigrationSearchApplicationDeclaration();
                    lbusImmigrationSearchApplicationDeclaration.GetBus(lentCitizenshipApplicationDeclaration);
                    if (this.lstbusImmigrationSearchApplicationDeclaration == null)
                    {
                        this.lstbusImmigrationSearchApplicationDeclaration = new List<busImmigrationSearchApplicationDeclaration>();
                    }

                    this.lstbusImmigrationSearchApplicationDeclaration.Add(lbusImmigrationSearchApplicationDeclaration);
                }
            }

            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PlstentImmigrationSearchApplicationDocuments != null && aentImmigrationSearchApplicationPrimaryApplicantDetail.PlstentImmigrationSearchApplicationDocuments.Count > 0)
            {
                foreach (var lentCitizenshipApplicationDeclaration in aentImmigrationSearchApplicationPrimaryApplicantDetail.PlstentImmigrationSearchApplicationDocuments)
                {
                    busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
                    lbusImmigrationSearchApplicationDocuments.GetBus(lentCitizenshipApplicationDeclaration);
                    if (this.lstbusImmigrationSearchApplicationDocuments == null)
                    {
                        this.lstbusImmigrationSearchApplicationDocuments = new List<busImmigrationSearchApplicationDocuments>();
                    }

                    this.lstbusImmigrationSearchApplicationDocuments.Add(lbusImmigrationSearchApplicationDocuments);
                }
            }

            this.ibusImmigrationSearchApplicationParentsDetails = new busImmigrationSearchApplicationParentsDetails();
            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationParentsDetails != null)
            {
                this.ibusImmigrationSearchApplicationParentsDetails.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationParentsDetails);
            }

            //this.ibusImmigrationSearchApplicationParentsDetails = new busImmigrationSearchApplicationParentsDetails();
            //if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationParentsDetails != null)
            //{
            //    this.ibusImmigrationSearchApplicationParentsDetails.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationParentsDetails);
            //}

            this.ibusImmigrationSearchApplicationProofOfCitizenshipDetails = new busImmigrationSearchApplicationProofOfCitizenshipDetails();
            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationProofOfCitizenshipDetails != null)
            {
                this.ibusImmigrationSearchApplicationProofOfCitizenshipDetails.GetBus(aentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationProofOfCitizenshipDetails);
            }

            if (aentImmigrationSearchApplicationPrimaryApplicantDetail.PlstentImmigrationSearchApplicationProofOfCitizenshipDetails != null && aentImmigrationSearchApplicationPrimaryApplicantDetail.PlstentImmigrationSearchApplicationProofOfCitizenshipDetails.Count > 0)
            {
                foreach (var lentCitizenshipApplicationDeclaration in aentImmigrationSearchApplicationPrimaryApplicantDetail.PlstentImmigrationSearchApplicationProofOfCitizenshipDetails)
                {
                    busImmigrationSearchApplicationProofOfCitizenshipDetails lbusImmigrationSearchApplicationProofOfCitizenshipDetails = new busImmigrationSearchApplicationProofOfCitizenshipDetails();
                    lbusImmigrationSearchApplicationProofOfCitizenshipDetails.GetBus(lentCitizenshipApplicationDeclaration);
                    if (this.ilstbusImmigrationSearchApplicationProofOfCitizenshipDetails == null)
                    {
                        this.ilstbusImmigrationSearchApplicationProofOfCitizenshipDetails = new List<busImmigrationSearchApplicationProofOfCitizenshipDetails>();
                    }

                    this.ilstbusImmigrationSearchApplicationProofOfCitizenshipDetails.Add(lbusImmigrationSearchApplicationProofOfCitizenshipDetails);
                }
            }
        }

        public entImmigrationSearchApplicationPrimaryApplicantDetail GetProto()
        {
            entImmigrationSearchApplicationPrimaryApplicantDetail lentImmigrationSearchApplicationPrimaryApplicantDetail = new entImmigrationSearchApplicationPrimaryApplicantDetail();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationPrimaryApplicantDetail);

            lentImmigrationSearchApplicationPrimaryApplicantDetail.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentImmigrationSearchApplicationPrimaryApplicantDetail.IentResidentialAddress = this.ientResidentialAddress;
            }

            lentImmigrationSearchApplicationPrimaryApplicantDetail.IentPostalAddress = new entAddress();
            if (this.ientPostalAddress != null)
            {
                lentImmigrationSearchApplicationPrimaryApplicantDetail.IentPostalAddress = this.ientPostalAddress;
            }

            //lentImmigrationSearchApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = new entAddress();
            //if (this.ientIntendedResidentialAddress != null)
            //{
            //    lentImmigrationSearchApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = this.ientIntendedResidentialAddress;
            //}

            //lentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = new entAddress();
            //if (this.ientIntendedPostalAddress != null)
            //{
            //    lentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = this.ientIntendedPostalAddress;
            //}


            lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationApplicantOtherCurrentPassport = new entImmigrationSearchApplicationApplicantOtherCurrentPassport();
            if (this.ibusImmigrationSearchApplicationApplicantOtherCurrentPassport != null)
            {
                lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationApplicantOtherCurrentPassport = this.ibusImmigrationSearchApplicationApplicantOtherCurrentPassport.GetProto();
            }

            lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationApplicantOtherPreviousPassport = new entImmigrationSearchApplicationApplicantOtherPreviousPassport();
            if (this.ibusImmigrationSearchApplicationApplicantOtherPreviousPassport != null)
            {
                lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationApplicantOtherPreviousPassport = this.ibusImmigrationSearchApplicationApplicantOtherPreviousPassport.GetProto();
            }

            lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationAssistingPersonDetail = new entImmigrationSearchApplicationAssistingPersonDetail();
            if (this.ibusImmigrationSearchApplicationAssistingPersonDetail != null)
            {
                lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationAssistingPersonDetail = this.ibusImmigrationSearchApplicationAssistingPersonDetail.GetProto();
            }


            //lentImmigrationSearchApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAuthorizedRecipientsInformation = new entPiUpliftApplicationAuthorizedRecipientsInformation();
            //if (this.lbusPiUpliftApplicationAuthorizedRecipientsInformation != null)
            //{
            //    lentImmigrationSearchApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAuthorizedRecipientsInformation = this.lbusPiUpliftApplicationAuthorizedRecipientsInformation.GetProto();
            //}

            lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchFees = new entImmigrationSearchFees();
            if (this.lbusImmigrationSearchFees != null)
            {
                lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchFees = this.lbusImmigrationSearchFees.GetProto();
            }


            lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationPermitDetails = new entImmigrationSearchApplicationPermitDetails();
            if (this.ibusImmigrationSearchApplicationPermitDetails != null)
            {
                lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationPermitDetails = this.ibusImmigrationSearchApplicationPermitDetails.GetProto();
            }

            if (this.lstbusImmigrationSearchApplicationDocuments != null && this.lstbusImmigrationSearchApplicationDocuments.Count > 0)
            {
                foreach (busImmigrationSearchApplicationDocuments obj in this.lstbusImmigrationSearchApplicationDocuments)
                {
                    lentImmigrationSearchApplicationPrimaryApplicantDetail.PlstentImmigrationSearchApplicationDocuments.Add(obj.GetProto());
                }
            }

            if (this.lstbusImmigrationSearchApplicationDeclaration != null && this.lstbusImmigrationSearchApplicationDeclaration.Count > 0)
            {
                foreach (busImmigrationSearchApplicationDeclaration obj in this.lstbusImmigrationSearchApplicationDeclaration)
                {
                    lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationDeclaration.Add(obj.GetProto());
                }
            }

            lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationParentsDetails = new entImmigrationSearchApplicationParentsDetails();
            if (this.ibusImmigrationSearchApplicationParentsDetails != null)
            {
                lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationParentsDetails = this.ibusImmigrationSearchApplicationParentsDetails.GetProto();
            }

            lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationProofOfCitizenshipDetails = new entImmigrationSearchApplicationProofOfCitizenshipDetails();
            if (this.ibusImmigrationSearchApplicationProofOfCitizenshipDetails != null)
            {
                lentImmigrationSearchApplicationPrimaryApplicantDetail.PentImmigrationSearchApplicationProofOfCitizenshipDetails = this.ibusImmigrationSearchApplicationProofOfCitizenshipDetails.GetProto();
            }

            if (this.ilstbusImmigrationSearchApplicationProofOfCitizenshipDetails != null && this.ilstbusImmigrationSearchApplicationProofOfCitizenshipDetails.Count > 0)
            {
                foreach (busImmigrationSearchApplicationProofOfCitizenshipDetails obj in this.ilstbusImmigrationSearchApplicationProofOfCitizenshipDetails)
                {
                    lentImmigrationSearchApplicationPrimaryApplicantDetail.PlstentImmigrationSearchApplicationProofOfCitizenshipDetails.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationPrimaryApplicantDetail);

            return lentImmigrationSearchApplicationPrimaryApplicantDetail;
        }
    }
}
