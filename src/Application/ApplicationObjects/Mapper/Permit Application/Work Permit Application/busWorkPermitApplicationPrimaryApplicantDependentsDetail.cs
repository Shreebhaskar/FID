using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
  
    public partial class busWorkPermitApplicationPrimaryApplicantDependentsDetail
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantDependentsDetail aentWorkPermitApplicationPrimaryApplicantDependentsDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantDependentsDetail, this.idoBase);

            if (aentWorkPermitApplicationPrimaryApplicantDependentsDetail.PlstentWorkPermitApplicationDocuments != null && aentWorkPermitApplicationPrimaryApplicantDependentsDetail.PlstentWorkPermitApplicationDocuments.Count > 0)
            {
                foreach (var lWorkPermitApplicationDocuments in aentWorkPermitApplicationPrimaryApplicantDependentsDetail.PlstentWorkPermitApplicationDocuments)
                {
                    busWorkPermitApplicationDocuments lbusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationDocuments();
                    lbusWorkPermitApplicationPrimaryApplicantDetail.GetBus(lWorkPermitApplicationDocuments);
                    this.ilstbusWorkPermitApplicationDocuments.Add(lbusWorkPermitApplicationPrimaryApplicantDetail);
                }
            }

            this.ibusWorkPermitApplicationDependentCharactorDeclarationComment = new busWorkPermitApplicationDependentCharactorDeclarationComment();
            if (aentWorkPermitApplicationPrimaryApplicantDependentsDetail.IentWorkPermitApplicationDependentCharactorDeclarationComment != null)
            {

                this.ibusWorkPermitApplicationDependentCharactorDeclarationComment.GetBus(aentWorkPermitApplicationPrimaryApplicantDependentsDetail.IentWorkPermitApplicationDependentCharactorDeclarationComment);
            }

            if (aentWorkPermitApplicationPrimaryApplicantDependentsDetail.PlstentWorkPermitApplicationCharactorDeclaration != null && aentWorkPermitApplicationPrimaryApplicantDependentsDetail.PlstentWorkPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (var lentWorkPermitApplicationCharactorDeclaration in aentWorkPermitApplicationPrimaryApplicantDependentsDetail.PlstentWorkPermitApplicationCharactorDeclaration)
                {
                    busWorkPermitApplicationCharactorDeclaration lbusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationCharactorDeclaration();
                    lbusWorkPermitApplicationPrimaryApplicantDetail.GetBus(lentWorkPermitApplicationCharactorDeclaration);
                    this.ilstbusWorkPermitApplicationCharactorDeclaration.Add(lbusWorkPermitApplicationPrimaryApplicantDetail);
                }
            }
        }

        public entWorkPermitApplicationPrimaryApplicantDependentsDetail GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantDependentsDetail lentWorkPermitApplicationPrimaryApplicantDependentsDetail = new entWorkPermitApplicationPrimaryApplicantDependentsDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantDependentsDetail);

            if (this.ilstbusWorkPermitApplicationDocuments != null && this.ilstbusWorkPermitApplicationDocuments.Count > 0)
            {
                foreach (busWorkPermitApplicationDocuments obj in this.ilstbusWorkPermitApplicationDocuments)
                {
                    lentWorkPermitApplicationPrimaryApplicantDependentsDetail.PlstentWorkPermitApplicationDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusWorkPermitApplicationCharactorDeclaration != null && this.ilstbusWorkPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (busWorkPermitApplicationCharactorDeclaration obj in this.ilstbusWorkPermitApplicationCharactorDeclaration)
                {
                    lentWorkPermitApplicationPrimaryApplicantDependentsDetail.PlstentWorkPermitApplicationCharactorDeclaration.Add(obj.GetProto());
                }
            }

            lentWorkPermitApplicationPrimaryApplicantDependentsDetail.IentWorkPermitApplicationDependentCharactorDeclarationComment = new entWorkPermitApplicationDependentCharactorDeclarationComment();
            if (this.ibusWorkPermitApplicationDependentCharactorDeclarationComment != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDependentsDetail.IentWorkPermitApplicationDependentCharactorDeclarationComment = this.ibusWorkPermitApplicationDependentCharactorDeclarationComment.GetProto();
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantDependentsDetail);
            return lentWorkPermitApplicationPrimaryApplicantDependentsDetail;
        }

        public entWorkPermitApplicationPrimaryApplicantDependentsDetailList GetProto(List<busWorkPermitApplicationPrimaryApplicantDependentsDetail> lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
        {
            entWorkPermitApplicationPrimaryApplicantDependentsDetailList lentWorkPermitApplicationPrimaryApplicantDependentsDetailList = new entWorkPermitApplicationPrimaryApplicantDependentsDetailList();
            foreach (busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail in lstbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
            {
                lentWorkPermitApplicationPrimaryApplicantDependentsDetailList.PlstentWorkPermitApplicationPrimaryApplicantDependentsDetail.Add(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantDependentsDetailList);
            return lentWorkPermitApplicationPrimaryApplicantDependentsDetailList;
        }
    }
}
