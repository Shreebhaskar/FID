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
    public partial class busVisitorsVisaApplicationPrimaryApplicantDetail
    {
        public void GetBus(entVisitorsVisaApplicationPrimaryApplicantDetail aentVisitorsVisaApplicationPrimaryApplicantDetail)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationPrimaryApplicantDetail, this.idoBase);

            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationPrimaryApplicantDependentsDetail != null && aentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationPrimaryApplicantDependentsDetail.Count > 0)
            {
                foreach (var lentVisitorsVisaApplicationPrimaryApplicantDetail in aentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationPrimaryApplicantDependentsDetail)
                {
                    busVisitorsVisaApplicationPrimaryApplicantDependentsDetail lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
                    lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetBus(lentVisitorsVisaApplicationPrimaryApplicantDetail);

                    this.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.Add(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail);
                }
            }

            this.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail = new busVisitorsVisaApplicationPrimaryApplicantStayDetail();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationPrimaryApplicantStayDetail != null)
            {
                this.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.GetBus(aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationPrimaryApplicantStayDetail);
            }

            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail != null && aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.Count > 0)
            {
                foreach (var lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail in aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail)
                {
                    busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
                    lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.GetBus(lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail);
                    this.ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.Add(lbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail);
                }
            }

            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PslstentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji != null && aentVisitorsVisaApplicationPrimaryApplicantDetail.PslstentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
            {
                foreach (var lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji in aentVisitorsVisaApplicationPrimaryApplicantDetail.PslstentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji)
                {
                    busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji();
                    lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.GetBus(lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji);
                    this.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.Add(lbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji);
                }
            }


            this.ibusVisitorsPermitEntensionApplicationDetail = new busVisitorsPermitEntensionApplicationDetail();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionApplicationDetail != null)
            {
                this.ibusVisitorsPermitEntensionApplicationDetail.GetBus(aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionApplicationDetail);
            }

            this.ibusVisitorsPermitEntensionFinancialDetail = new busVisitorsPermitEntensionFinancialDetail();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionFinancialDetail != null)
            {
                this.ibusVisitorsPermitEntensionFinancialDetail.GetBus(aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionFinancialDetail);
            }

            this.ientHomeAddress = new entAddress();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.IentHomeAddress != null)
            {
                this.ientHomeAddress = aentVisitorsVisaApplicationPrimaryApplicantDetail.IentHomeAddress;
            }

            this.ientPostalHomeAddress = new entAddress();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.IentPostalHomeAddress != null)
            {
                this.ientPostalHomeAddress = aentVisitorsVisaApplicationPrimaryApplicantDetail.IentPostalHomeAddress;
            }

            this.ientOccupaionAddress = new entAddress();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.IentOccupaionAddress != null)
            {
                this.ientOccupaionAddress = aentVisitorsVisaApplicationPrimaryApplicantDetail.IentOccupaionAddress;
            }

            this.ientIntendedEntensionResidentialFijiAddress = new entAddress();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.IentIntendedEntensionResidentialFijiAddress != null)
            {
                this.ientIntendedEntensionResidentialFijiAddress = aentVisitorsVisaApplicationPrimaryApplicantDetail.IentIntendedEntensionResidentialFijiAddress;
            }

            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationCharactorDeclaration != null && aentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationCharactorDeclaration.Count > 0)
            {
                foreach (var lentVisitorsVisaApplicationCharactorDeclaration in aentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationCharactorDeclaration)
                {
                    busVisitorsVisaApplicationCharactorDeclaration lbusVisitorsVisaApplicationCharactorDeclaration = new busVisitorsVisaApplicationCharactorDeclaration();
                    lbusVisitorsVisaApplicationCharactorDeclaration.GetBus(lentVisitorsVisaApplicationCharactorDeclaration);
                    this.ilstbusVisitorsVisaApplicationCharactorDeclaration.Add(lbusVisitorsVisaApplicationCharactorDeclaration);
                }
            }

            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationDeclaration != null && aentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationDeclaration.Count > 0)
            {
                foreach (var lentVisitorsVisaApplicationDeclaration in aentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationDeclaration)
                {
                    busVisitorsVisaApplicationDeclaration lbusVisitorsVisaApplicationDeclaration = new busVisitorsVisaApplicationDeclaration();
                    lbusVisitorsVisaApplicationDeclaration.GetBus(lentVisitorsVisaApplicationDeclaration);
                    this.ilstbusVisitorsVisaApplicationDeclaration.Add(lbusVisitorsVisaApplicationDeclaration);
                }
            }

            this.ibusVisitorsVisaApplicationCharactorDeclarationComments = new busVisitorsVisaApplicationCharactorDeclarationComments();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationCharactorDeclarationComments != null)
            {
                this.ibusVisitorsVisaApplicationCharactorDeclarationComments.GetBus(aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationCharactorDeclarationComments);
            }

            this.ientResidingResidentialAddress = new entAddress();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.IresidingResidentialAddress != null)
            {
                this.ientResidingResidentialAddress = aentVisitorsVisaApplicationPrimaryApplicantDetail.IresidingResidentialAddress;
            }

            this.ientResidingPostalAddress = new entAddress();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.IresidingPostalAddress != null)
            {
                this.ientResidingPostalAddress = aentVisitorsVisaApplicationPrimaryApplicantDetail.IresidingPostalAddress;
            }

            this.ibusVisitorsPermitEntensionMedicalDetail = new busVisitorsPermitEntensionMedicalDetail();
            if (aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionMedicalDetail != null)
            {
                this.ibusVisitorsPermitEntensionMedicalDetail.GetBus(aentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionMedicalDetail);
            }

        }

        public entVisitorsVisaApplicationPrimaryApplicantDetail GetProto()
        {
            entVisitorsVisaApplicationPrimaryApplicantDetail lentVisitorsVisaApplicationPrimaryApplicantDetail = new entVisitorsVisaApplicationPrimaryApplicantDetail();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationPrimaryApplicantDetail);

            if (this.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail != null && this.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.Count > 0)
            {
                foreach (busVisitorsVisaApplicationPrimaryApplicantDependentsDetail obj in this.ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail)
                {
                    lentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationPrimaryApplicantDependentsDetail.Add(obj.GetProto());
                }
            }

            lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationPrimaryApplicantStayDetail = new entVisitorsVisaApplicationPrimaryApplicantStayDetail();
            if (this.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationPrimaryApplicantStayDetail = this.ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.GetProto();
            }


            if (this.ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail != null && this.ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.Count > 0)
            {
                foreach (busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail obj in this.ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail)
                {
                    lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.Add(obj.GetProto());
                }
            }

            if (this.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji != null && this.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
            {
                foreach (busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji obj in this.ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji)
                {
                    lentVisitorsVisaApplicationPrimaryApplicantDetail.PslstentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.Add(obj.GetProto());
                }
            }

            lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionFinancialDetail = new entVisitorsPermitEntensionFinancialDetail();
            if (this.ibusVisitorsPermitEntensionFinancialDetail != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionFinancialDetail = this.ibusVisitorsPermitEntensionFinancialDetail.GetProto();
            }


            lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionApplicationDetail = new entVisitorsPermitEntensionApplicationDetail();
            if (this.ibusVisitorsPermitEntensionApplicationDetail != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionApplicationDetail = this.ibusVisitorsPermitEntensionApplicationDetail.GetProto();
            }


            lentVisitorsVisaApplicationPrimaryApplicantDetail.IentHomeAddress = new entAddress();
            if (this.ientHomeAddress != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.IentHomeAddress = this.ientHomeAddress;
            }

            lentVisitorsVisaApplicationPrimaryApplicantDetail.IentPostalHomeAddress = new entAddress();
            if (this.ientPostalHomeAddress != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.IentPostalHomeAddress = this.ientPostalHomeAddress;
            }

            lentVisitorsVisaApplicationPrimaryApplicantDetail.IentOccupaionAddress = new entAddress();
            if (this.ientOccupaionAddress != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.IentOccupaionAddress = this.ientOccupaionAddress;
            }

            lentVisitorsVisaApplicationPrimaryApplicantDetail.IentIntendedEntensionResidentialFijiAddress = new entAddress();
            if (this.ientIntendedEntensionResidentialFijiAddress != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.IentIntendedEntensionResidentialFijiAddress = this.ientIntendedEntensionResidentialFijiAddress;
            }

            if (this.ilstbusVisitorsVisaApplicationCharactorDeclaration != null && this.ilstbusVisitorsVisaApplicationCharactorDeclaration.Count > 0)
            {
                foreach (busVisitorsVisaApplicationCharactorDeclaration obj in this.ilstbusVisitorsVisaApplicationCharactorDeclaration)
                {
                    lentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationCharactorDeclaration.Add(obj.GetProto());
                }
            }

            if (this.ilstbusVisitorsVisaApplicationDeclaration != null && this.ilstbusVisitorsVisaApplicationDeclaration.Count > 0)
            {
                foreach (busVisitorsVisaApplicationDeclaration obj in this.ilstbusVisitorsVisaApplicationDeclaration)
                {
                    lentVisitorsVisaApplicationPrimaryApplicantDetail.PlstentVisitorsVisaApplicationDeclaration.Add(obj.GetProto());
                }
            }

            lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationCharactorDeclarationComments = new entVisitorsVisaApplicationCharactorDeclarationComments();
            if (this.ibusVisitorsVisaApplicationCharactorDeclarationComments != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsVisaApplicationCharactorDeclarationComments = this.ibusVisitorsVisaApplicationCharactorDeclarationComments.GetProto();
            }

            lentVisitorsVisaApplicationPrimaryApplicantDetail.IresidingPostalAddress = new entAddress();
            if (this.ientResidingPostalAddress != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.IresidingPostalAddress = this.ientResidingPostalAddress;
            }

            lentVisitorsVisaApplicationPrimaryApplicantDetail.IresidingResidentialAddress = new entAddress();
            if (this.ientResidingResidentialAddress != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.IresidingResidentialAddress = this.ientResidingResidentialAddress;
            }

            lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionMedicalDetail = new entVisitorsPermitEntensionMedicalDetail();
            if (this.ibusVisitorsPermitEntensionMedicalDetail != null)
            {
                lentVisitorsVisaApplicationPrimaryApplicantDetail.PentVisitorsPermitEntensionMedicalDetail = this.ibusVisitorsPermitEntensionMedicalDetail.GetProto();
            }

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationPrimaryApplicantDetail);

            return lentVisitorsVisaApplicationPrimaryApplicantDetail;
        }
    }
}
