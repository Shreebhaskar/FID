using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantDependentDetails
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantDependentDetails aentResidentPermitApplicationPrimaryApplicantDependentDetails)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantDependentDetails, this.idoBase);

            if (aentResidentPermitApplicationPrimaryApplicantDependentDetails.PlstentResidentPermitApplicationDocuments != null && aentResidentPermitApplicationPrimaryApplicantDependentDetails.PlstentResidentPermitApplicationDocuments.Count > 0)
            {
                foreach (var lresidentPermitApplicationDocuments in aentResidentPermitApplicationPrimaryApplicantDependentDetails.PlstentResidentPermitApplicationDocuments)
                {
                    busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
                    lbusResidentPermitApplicationDocuments.GetBus(lresidentPermitApplicationDocuments);
                    this.ilstbusResidentPermitApplicationDocuments.Add(lbusResidentPermitApplicationDocuments);
                }
            }

            this.ibusResidentPermitApplicationCharactorDeclarationComments = new busResidentPermitApplicationCharactorDeclarationComments();
            if (aentResidentPermitApplicationPrimaryApplicantDependentDetails.PentResidentPermitApplicationCharactorDeclarationComments != null)
            {

                this.ibusResidentPermitApplicationCharactorDeclarationComments.GetBus(aentResidentPermitApplicationPrimaryApplicantDependentDetails.PentResidentPermitApplicationCharactorDeclarationComments);
            }

            if (aentResidentPermitApplicationPrimaryApplicantDependentDetails.PlstentResidentPermitApplicationCharactorDeclaration != null && aentResidentPermitApplicationPrimaryApplicantDependentDetails.PlstentResidentPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (var lentResidentPermitApplicationCharactorDeclaration in aentResidentPermitApplicationPrimaryApplicantDependentDetails.PlstentResidentPermitApplicationCharactorDeclaration)
                {
                    busResidentPermitApplicationCharactorDeclaration lbusResidentPermitApplicationCharactorDeclaration = new busResidentPermitApplicationCharactorDeclaration();
                    lbusResidentPermitApplicationCharactorDeclaration.GetBus(lentResidentPermitApplicationCharactorDeclaration);
                    this.ilstbusResidentPermitApplicationCharactorDeclaration.Add(lbusResidentPermitApplicationCharactorDeclaration);
                }
            }
        }

        public entResidentPermitApplicationPrimaryApplicantDependentDetails GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantDependentDetails lentResidentPermitApplicationPrimaryApplicantDependentDetails = new entResidentPermitApplicationPrimaryApplicantDependentDetails();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantDependentDetails);


            if (this.ilstbusResidentPermitApplicationDocuments != null && this.ilstbusResidentPermitApplicationDocuments.Count > 0)
            {
                foreach (busResidentPermitApplicationDocuments obj in this.ilstbusResidentPermitApplicationDocuments)
                {
                    lentResidentPermitApplicationPrimaryApplicantDependentDetails.PlstentResidentPermitApplicationDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusResidentPermitApplicationCharactorDeclaration != null && this.ilstbusResidentPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (busResidentPermitApplicationCharactorDeclaration obj in this.ilstbusResidentPermitApplicationCharactorDeclaration)
                {
                    lentResidentPermitApplicationPrimaryApplicantDependentDetails.PlstentResidentPermitApplicationCharactorDeclaration.Add(obj.GetProto());
                }
            }

            lentResidentPermitApplicationPrimaryApplicantDependentDetails.PentResidentPermitApplicationCharactorDeclarationComments = new entResidentPermitApplicationCharactorDeclarationComments();
            if (this.ibusResidentPermitApplicationCharactorDeclarationComments != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDependentDetails.PentResidentPermitApplicationCharactorDeclarationComments = this.ibusResidentPermitApplicationCharactorDeclarationComments.GetProto();
            }


            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantDependentDetails);
            return lentResidentPermitApplicationPrimaryApplicantDependentDetails;
        }
        public entResidentPermitApplicationPrimaryApplicantDependentDetailsList GetProto(List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentDetails, busResidentPermitApplicationPrimaryApplicantDependentDetails llbusResidentPermitApplicationPrimaryApplicantDependentDetails)
        {
            entResidentPermitApplicationPrimaryApplicantDependentDetailsList lentResidentPermitApplicationPrimaryApplicantDependentDetailsList = new entResidentPermitApplicationPrimaryApplicantDependentDetailsList();
            foreach (busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentDetails in lstbusResidentPermitApplicationPrimaryApplicantDependentDetails)
            {
                lentResidentPermitApplicationPrimaryApplicantDependentDetailsList.PlstentResidentPermitApplicationPrimaryApplicantDependentDetails.Add(lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetProto());
            }

            CommonMapper.SetMessages(llbusResidentPermitApplicationPrimaryApplicantDependentDetails, lentResidentPermitApplicationPrimaryApplicantDependentDetailsList);
            return lentResidentPermitApplicationPrimaryApplicantDependentDetailsList;
        }
        public entResidentPermitApplicationPrimaryApplicantDependentDetailsList GetProto(List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentsDetail)
        {
            entResidentPermitApplicationPrimaryApplicantDependentDetailsList lentResidentPermitApplicationPrimaryApplicantDependentsDetailList = new entResidentPermitApplicationPrimaryApplicantDependentDetailsList();
            foreach (busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentsDetail in lstbusResidentPermitApplicationPrimaryApplicantDependentsDetail)
            {
                lentResidentPermitApplicationPrimaryApplicantDependentsDetailList.PlstentResidentPermitApplicationPrimaryApplicantDependentDetails.Add(lbusResidentPermitApplicationPrimaryApplicantDependentsDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantDependentsDetailList);
            return lentResidentPermitApplicationPrimaryApplicantDependentsDetailList;
        }


    }
}
