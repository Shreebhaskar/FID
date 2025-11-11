using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationPrimaryApplicantDependentsDetail
    {

        public void GetBus(entInvestorPermitApplicationPrimaryApplicantDependentsDetail aentInvestorPermitApplicationPrimaryApplicantDependentsDetail)
        {
            Mapper.GetBus(aentInvestorPermitApplicationPrimaryApplicantDependentsDetail, this.idoBase);

            if (aentInvestorPermitApplicationPrimaryApplicantDependentsDetail.PlstentInvestorPermitApplicationDocuments != null && aentInvestorPermitApplicationPrimaryApplicantDependentsDetail.PlstentInvestorPermitApplicationDocuments.Count > 0)
            {
                foreach (var lInvestorPermitApplicationDocuments in aentInvestorPermitApplicationPrimaryApplicantDependentsDetail.PlstentInvestorPermitApplicationDocuments)
                {
                    busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationDocuments();
                    lbusInvestorPermitApplicationPrimaryApplicantDetail.GetBus(lInvestorPermitApplicationDocuments);
                    this.ilstbusInvestorPermitApplicationDocuments.Add(lbusInvestorPermitApplicationPrimaryApplicantDetail);
                }
            }

            this.ibusInvestorPermitApplicationDependentCharactorDeclarationComment = new busInvestorPermitApplicationDependentCharactorDeclarationComment();
            if (aentInvestorPermitApplicationPrimaryApplicantDependentsDetail.IentInvestorPermitApplicationDependentCharactorDeclarationComment != null)
            {

                this.ibusInvestorPermitApplicationDependentCharactorDeclarationComment.GetBus(aentInvestorPermitApplicationPrimaryApplicantDependentsDetail.IentInvestorPermitApplicationDependentCharactorDeclarationComment);
            }

            if (aentInvestorPermitApplicationPrimaryApplicantDependentsDetail.PlstentInvestorPermitApplicationCharacterDeclaration != null && aentInvestorPermitApplicationPrimaryApplicantDependentsDetail.PlstentInvestorPermitApplicationCharacterDeclaration.Count > 0)
            {
                foreach (var lentInvestorPermitApplicationCharactorDeclaration in aentInvestorPermitApplicationPrimaryApplicantDependentsDetail.PlstentInvestorPermitApplicationCharacterDeclaration)
                {
                    busInvestorPermitApplicationCharacterDeclaration lbusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationCharacterDeclaration();
                    lbusInvestorPermitApplicationPrimaryApplicantDetail.GetBus(lentInvestorPermitApplicationCharactorDeclaration);
                    this.ilstbusInvestorPermitApplicationCharacterDeclaration.Add(lbusInvestorPermitApplicationPrimaryApplicantDetail);
                }
            }
        }

        public entInvestorPermitApplicationPrimaryApplicantDependentsDetail GetProto()
        {
            entInvestorPermitApplicationPrimaryApplicantDependentsDetail lentInvestorPermitApplicationPrimaryApplicantDependentsDetail = new entInvestorPermitApplicationPrimaryApplicantDependentsDetail();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationPrimaryApplicantDependentsDetail);

            if (this.ilstbusInvestorPermitApplicationDocuments != null && this.ilstbusInvestorPermitApplicationDocuments.Count > 0)
            {
                foreach (busInvestorPermitApplicationDocuments obj in this.ilstbusInvestorPermitApplicationDocuments)
                {
                    lentInvestorPermitApplicationPrimaryApplicantDependentsDetail.PlstentInvestorPermitApplicationDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInvestorPermitApplicationCharacterDeclaration != null && this.ilstbusInvestorPermitApplicationCharacterDeclaration.Count > 0)
            {
                foreach (busInvestorPermitApplicationCharacterDeclaration obj in this.ilstbusInvestorPermitApplicationCharacterDeclaration)
                {
                    lentInvestorPermitApplicationPrimaryApplicantDependentsDetail.PlstentInvestorPermitApplicationCharacterDeclaration.Add(obj.GetProto());
                }
            }

            lentInvestorPermitApplicationPrimaryApplicantDependentsDetail.IentInvestorPermitApplicationDependentCharactorDeclarationComment = new entInvestorPermitApplicationDependentCharactorDeclarationComment();
            if (this.ibusInvestorPermitApplicationDependentCharactorDeclarationComment != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDependentsDetail.IentInvestorPermitApplicationDependentCharactorDeclarationComment = this.ibusInvestorPermitApplicationDependentCharactorDeclarationComment.GetProto();
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationPrimaryApplicantDependentsDetail);
            return lentInvestorPermitApplicationPrimaryApplicantDependentsDetail;
        }

        public entInvestorPermitApplicationPrimaryApplicantDependentsDetailList GetProto(List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
        {
            entInvestorPermitApplicationPrimaryApplicantDependentsDetailList lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList = new entInvestorPermitApplicationPrimaryApplicantDependentsDetailList();
            foreach (busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail in lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
            {
                lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList.PlstentInvestorPermitApplicationPrimaryApplicantDependentsDetail.Add(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList);
            return lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList;
        }
    }
}
