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
    public partial class busPiUpliftApplicationPrimaryApplicantDetail
    {
        public void GetBus(entPiUpliftApplicationPrimaryApplicantDetail aentPiUpliftApplicationPrimaryApplicantDetail)
        {
            Mapper.GetBus(aentPiUpliftApplicationPrimaryApplicantDetail, this.idoBase);

            this.ientResidentialAddress = new entAddress();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentPiUpliftApplicationPrimaryApplicantDetail.IentResidentialAddress;
            }

            this.ientPostalAddress = new entAddress();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.IentPostalAddress != null)
            {
                this.ientPostalAddress = aentPiUpliftApplicationPrimaryApplicantDetail.IentPostalAddress;
            }

            this.ientIntendedResidentialAddress = new entAddress();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.IntendedFijiResidentialAddressId != null)
            {
                this.ientIntendedResidentialAddress = aentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress;
            }

            this.ientIntendedPostalAddress = new entAddress();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedPostalAddress != null)
            {
                this.ientIntendedPostalAddress = aentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedPostalAddress;
            }

            this.lbusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport = new busPiUpliftApplicationPrimaryApplicantOtherCurrentPassport();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport != null)
            {
                this.lbusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport.GetBus(aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport);
            }

            this.lbusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport = new busPiUpliftApplicationPrimaryApplicantOtherPreviousPassport();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport != null)
            {
                this.lbusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport.GetBus(aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport);
            }

            this.lbusPiUpliftApplicationAssistingPersonDetail = new busPiUpliftApplicationAssistingPersonDetail();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAssistingPersonDetail != null)
            {
                this.lbusPiUpliftApplicationAssistingPersonDetail.GetBus(aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAssistingPersonDetail);
            }

            this.lbusPiUpliftApplicationAuthorizedRecipientsInformation = new busPiUpliftApplicationAuthorizedRecipientsInformation();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAuthorizedRecipientsInformation != null)
            {
                this.lbusPiUpliftApplicationAuthorizedRecipientsInformation.GetBus(aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAuthorizedRecipientsInformation);
            }

            this.lbusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit = new busPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit != null)
            {
                this.lbusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit.GetBus(aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit);
            }

            this.lbusPiUpliftApplicationFees = new busPiUpliftApplicationFees();
            if (aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationFees != null)
            {
                this.lbusPiUpliftApplicationFees.GetBus(aentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationFees);
            }

            if (aentPiUpliftApplicationPrimaryApplicantDetail.PlstentPiUpliftApplicationDeclaration != null && aentPiUpliftApplicationPrimaryApplicantDetail.PlstentPiUpliftApplicationDeclaration.Count > 0)
            {
                foreach (var lentCitizenshipApplicationDeclaration in aentPiUpliftApplicationPrimaryApplicantDetail.PlstentPiUpliftApplicationDeclaration)
                {
                    busPiUpliftApplicationDeclaration lbusPiUpliftApplicationDeclaration = new busPiUpliftApplicationDeclaration();
                    lbusPiUpliftApplicationDeclaration.GetBus(lentCitizenshipApplicationDeclaration);
                    if (this.lstbusPiUpliftApplicationDeclarations == null)
                    {
                        this.lstbusPiUpliftApplicationDeclarations = new List<busPiUpliftApplicationDeclaration>();
                    }

                    this.lstbusPiUpliftApplicationDeclarations.Add(lbusPiUpliftApplicationDeclaration);
                }
            }

            if (aentPiUpliftApplicationPrimaryApplicantDetail.PlstentPiUpliftApplicationDocuments != null && aentPiUpliftApplicationPrimaryApplicantDetail.PlstentPiUpliftApplicationDocuments.Count > 0)
            {
                foreach (var lentCitizenshipApplicationDeclaration in aentPiUpliftApplicationPrimaryApplicantDetail.PlstentPiUpliftApplicationDocuments)
                {
                    busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
                    lbusPiUpliftApplicationDocuments.GetBus(lentCitizenshipApplicationDeclaration);
                    if (this.lstbusPiUpliftApplicationDocuments == null)
                    {
                        this.lstbusPiUpliftApplicationDocuments = new List<busPiUpliftApplicationDocuments>();
                    }

                    this.lstbusPiUpliftApplicationDocuments.Add(lbusPiUpliftApplicationDocuments);
                }
            }
        }

        public entPiUpliftApplicationPrimaryApplicantDetail GetProto()
        {
            entPiUpliftApplicationPrimaryApplicantDetail lentPiUpliftApplicationPrimaryApplicantDetail = new entPiUpliftApplicationPrimaryApplicantDetail();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationPrimaryApplicantDetail);

            lentPiUpliftApplicationPrimaryApplicantDetail.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.IentResidentialAddress = this.ientResidentialAddress;
            }

            lentPiUpliftApplicationPrimaryApplicantDetail.IentPostalAddress = new entAddress();
            if (this.ientPostalAddress != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.IentPostalAddress = this.ientPostalAddress;
            }

            lentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = new entAddress();
            if (this.ientIntendedResidentialAddress != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = this.ientIntendedResidentialAddress;
            }

            lentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = new entAddress();
            if (this.ientIntendedPostalAddress != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = this.ientIntendedPostalAddress;
            }


            lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport = new entPiUpliftApplicationPrimaryApplicantOtherCurrentPassport();
            if (this.lbusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport = this.lbusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport.GetProto();
            }

            lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport = new entPiUpliftApplicationPrimaryApplicantOtherPreviousPassport();
            if (this.lbusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport = this.lbusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport.GetProto();
            }

            lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAssistingPersonDetail = new entPiUpliftApplicationAssistingPersonDetail();
            if (this.lbusPiUpliftApplicationAssistingPersonDetail != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAssistingPersonDetail = this.lbusPiUpliftApplicationAssistingPersonDetail.GetProto();
            }


            lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAuthorizedRecipientsInformation = new entPiUpliftApplicationAuthorizedRecipientsInformation();
            if (this.lbusPiUpliftApplicationAuthorizedRecipientsInformation != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationAuthorizedRecipientsInformation = this.lbusPiUpliftApplicationAuthorizedRecipientsInformation.GetProto();
            }

            lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationFees = new entPiUpliftApplicationFees();
            if (this.lbusPiUpliftApplicationFees != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationFees = this.lbusPiUpliftApplicationFees.GetProto();
            }


            lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit = new entPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit();
            if (this.lbusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit != null)
            {
                lentPiUpliftApplicationPrimaryApplicantDetail.PentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit = this.lbusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit.GetProto();
            }

            if (this.lstbusPiUpliftApplicationDocuments != null && this.lstbusPiUpliftApplicationDocuments.Count > 0)
            {
                foreach (busPiUpliftApplicationDocuments obj in this.lstbusPiUpliftApplicationDocuments)
                {
                    lentPiUpliftApplicationPrimaryApplicantDetail.PlstentPiUpliftApplicationDocuments.Add(obj.GetProto());
                }
            }

            if (this.lstbusPiUpliftApplicationDeclarations != null && this.lstbusPiUpliftApplicationDeclarations.Count > 0)
            {
                foreach (busPiUpliftApplicationDeclaration obj in this.lstbusPiUpliftApplicationDeclarations)
                {
                    lentPiUpliftApplicationPrimaryApplicantDetail.PlstentPiUpliftApplicationDeclaration.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentPiUpliftApplicationPrimaryApplicantDetail);

            return lentPiUpliftApplicationPrimaryApplicantDetail;
        }
    }
}
