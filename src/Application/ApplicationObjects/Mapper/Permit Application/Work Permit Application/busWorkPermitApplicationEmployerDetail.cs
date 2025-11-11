using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
  
    public partial class busWorkPermitApplicationEmployerDetail
    {
        public void GetBus(entWorkPermitApplicationEmployerDetail aentWorkPermitApplicationEmployerDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationEmployerDetail, this.idoBase);

            this.ibusWorkPermitApplicationEmployerDeclarationSummary = new busWorkPermitApplicationEmployerDeclarationSummary();
            if (aentWorkPermitApplicationEmployerDetail.PentWorkPermitApplicationEmployerDeclarationSummary != null)
            {

                this.ibusWorkPermitApplicationEmployerDeclarationSummary.GetBus(aentWorkPermitApplicationEmployerDetail.PentWorkPermitApplicationEmployerDeclarationSummary);
            }

            this.ientAddress = new entAddress();
            if (aentWorkPermitApplicationEmployerDetail.PentAddress != null)
            {
                this.ientAddress = aentWorkPermitApplicationEmployerDetail.PentAddress;
            }

            if (aentWorkPermitApplicationEmployerDetail.PlstentWorkPermitApplicationDocuments != null && aentWorkPermitApplicationEmployerDetail.PlstentWorkPermitApplicationDocuments.Count > 0)
            {
                foreach (var lWorkPermitApplicationDocuments in aentWorkPermitApplicationEmployerDetail.PlstentWorkPermitApplicationDocuments)
                {
                    busWorkPermitApplicationDocuments lbusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationDocuments();
                    lbusWorkPermitApplicationPrimaryApplicantDetail.GetBus(lWorkPermitApplicationDocuments);
                    this.ilstbusWorkPermitApplicationDocuments.Add(lbusWorkPermitApplicationPrimaryApplicantDetail);
                }
            }

            if (aentWorkPermitApplicationEmployerDetail.PlstentLocalEmployerPersonEmployedPositionDetail != null && aentWorkPermitApplicationEmployerDetail.PlstentLocalEmployerPersonEmployedPositionDetail.Count > 0)
            {
                foreach (var employedperson in aentWorkPermitApplicationEmployerDetail.PlstentLocalEmployerPersonEmployedPositionDetail)
                {
                    busEmployerPersonEmployedPositionDetails lbusEmployerPersonEmployedPositionDetails = new busEmployerPersonEmployedPositionDetails();
                    lbusEmployerPersonEmployedPositionDetails.GetBus(employedperson);
                    this.ilsbusLocalEmployerPersonEmployedPositionDetails.Add(lbusEmployerPersonEmployedPositionDetails);
                }
            }


            if (aentWorkPermitApplicationEmployerDetail.PlstentExpatrateEmployerPersonEmployedPositionDetail != null && aentWorkPermitApplicationEmployerDetail.PlstentExpatrateEmployerPersonEmployedPositionDetail.Count > 0)
            {
                foreach (var employedperson in aentWorkPermitApplicationEmployerDetail.PlstentExpatrateEmployerPersonEmployedPositionDetail)
                {
                    busEmployerPersonEmployedPositionDetails lbusEmployerPersonEmployedPositionDetails = new busEmployerPersonEmployedPositionDetails();
                    lbusEmployerPersonEmployedPositionDetails.GetBus(employedperson);
                    this.ilsbusExpatriateEmployerPersonEmployedPositionDetails.Add(lbusEmployerPersonEmployedPositionDetails);
                }
            }
        }

        public entWorkPermitApplicationEmployerDetail GetProto()
        {
            entWorkPermitApplicationEmployerDetail lentWorkPermitApplicationEmployerDetail = new entWorkPermitApplicationEmployerDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationEmployerDetail);

            lentWorkPermitApplicationEmployerDetail.PentWorkPermitApplicationEmployerDeclarationSummary = new entWorkPermitApplicationEmployerDeclarationSummary();
            if (this.ibusWorkPermitApplicationEmployerDeclarationSummary != null)
            {
                lentWorkPermitApplicationEmployerDetail.PentWorkPermitApplicationEmployerDeclarationSummary = this.ibusWorkPermitApplicationEmployerDeclarationSummary.GetProto();
            }

            lentWorkPermitApplicationEmployerDetail.PentAddress = new entAddress();
            if (this.ientAddress != null)
            {
                lentWorkPermitApplicationEmployerDetail.PentAddress = this.ientAddress;
            }

            if (this.ilstbusWorkPermitApplicationDocuments != null && this.ilstbusWorkPermitApplicationDocuments.Count > 0)
            {
                foreach (busWorkPermitApplicationDocuments obj in this.ilstbusWorkPermitApplicationDocuments)
                {
                    lentWorkPermitApplicationEmployerDetail.PlstentWorkPermitApplicationDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilsbusLocalEmployerPersonEmployedPositionDetails != null && this.ilsbusLocalEmployerPersonEmployedPositionDetails.Count > 0)
            {
                foreach (busEmployerPersonEmployedPositionDetails obj in this.ilsbusLocalEmployerPersonEmployedPositionDetails)
                {
                    lentWorkPermitApplicationEmployerDetail.PlstentLocalEmployerPersonEmployedPositionDetail.Add(obj.GetProto());
                }
            }

            if (this.ilsbusExpatriateEmployerPersonEmployedPositionDetails != null && this.ilsbusExpatriateEmployerPersonEmployedPositionDetails.Count > 0)
            {
                foreach (busEmployerPersonEmployedPositionDetails obj in this.ilsbusExpatriateEmployerPersonEmployedPositionDetails)
                {
                    lentWorkPermitApplicationEmployerDetail.PlstentExpatrateEmployerPersonEmployedPositionDetail.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationEmployerDetail);
            return lentWorkPermitApplicationEmployerDetail;
        }
    }
}
