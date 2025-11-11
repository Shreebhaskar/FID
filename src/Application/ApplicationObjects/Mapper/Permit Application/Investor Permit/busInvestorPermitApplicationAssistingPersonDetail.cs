using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationAssistingPersonDetail
    {
        public void GetBus(entInvestorPermitApplicationAssistingPersonDetail aentInvestorPermitApplicationAssistingPersonDetail)
        {
            Mapper.GetBus(aentInvestorPermitApplicationAssistingPersonDetail, this.idoBase);

            if (aentInvestorPermitApplicationAssistingPersonDetail.PlstentInvestorPermitApplicationAssistingPersonDeclaration != null && aentInvestorPermitApplicationAssistingPersonDetail.PlstentInvestorPermitApplicationAssistingPersonDeclaration.Count > 0)
            {
                foreach (var lentCharcterdeclaration in aentInvestorPermitApplicationAssistingPersonDetail.PlstentInvestorPermitApplicationAssistingPersonDeclaration)
                {
                    busInvestorPermitApplicationDeclaration lbusInvestorPermitApplicationAssistingPersonDeclaration = new busInvestorPermitApplicationDeclaration();
                    lbusInvestorPermitApplicationAssistingPersonDeclaration.GetBus(lentCharcterdeclaration);
                    this.ilstbusInvestorPermitApplicationAssistingPersonDeclaration.Add(lbusInvestorPermitApplicationAssistingPersonDeclaration);
                }
            }
            this.ibusInvestorPermitApplicationAssistingPersonDeclarationComment = new busInvestorPermitApplicationAssistingPersonDeclarationComment();

            if (aentInvestorPermitApplicationAssistingPersonDetail.IentInvestorPermitApplicationAssistingPersonDeclarationComment != null)
            {

                this.ibusInvestorPermitApplicationAssistingPersonDeclarationComment.GetBus(aentInvestorPermitApplicationAssistingPersonDetail.IentInvestorPermitApplicationAssistingPersonDeclarationComment);
            }
        }

        public entInvestorPermitApplicationAssistingPersonDetail GetProto()
        {
            entInvestorPermitApplicationAssistingPersonDetail lentInvestorPermitApplicationAssistingPersonDetail = new entInvestorPermitApplicationAssistingPersonDetail();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationAssistingPersonDetail);


            if (this.ilstbusInvestorPermitApplicationAssistingPersonDeclaration != null && this.ilstbusInvestorPermitApplicationAssistingPersonDeclaration.Count > 0)
            {
                foreach (busInvestorPermitApplicationDeclaration obj in this.ilstbusInvestorPermitApplicationAssistingPersonDeclaration)
                {
                    lentInvestorPermitApplicationAssistingPersonDetail.PlstentInvestorPermitApplicationAssistingPersonDeclaration.Add(obj.GetProto());
                }
            }

            lentInvestorPermitApplicationAssistingPersonDetail.IentInvestorPermitApplicationAssistingPersonDeclarationComment = new entInvestorPermitApplicationAssistingPersonDeclarationComment();
            if (this.ibusInvestorPermitApplicationAssistingPersonDeclarationComment != null)
            {
                lentInvestorPermitApplicationAssistingPersonDetail.IentInvestorPermitApplicationAssistingPersonDeclarationComment = this.ibusInvestorPermitApplicationAssistingPersonDeclarationComment.GetProto();
            }



            CommonMapper.SetMessages(this, lentInvestorPermitApplicationAssistingPersonDetail);
            return lentInvestorPermitApplicationAssistingPersonDetail;
        }
    }
}
