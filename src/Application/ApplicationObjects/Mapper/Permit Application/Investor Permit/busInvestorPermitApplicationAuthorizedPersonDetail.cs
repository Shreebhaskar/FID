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
    public partial class busInvestorPermitApplicationAuthorizedPersonDetail
    {
        public void GetBus(entInvestorPermitApplicationAuthorizedPersonDetail aentInvestorPermitApplicationAuthorizedPersonDetail)
        {
            Mapper.GetBus(aentInvestorPermitApplicationAuthorizedPersonDetail, this.idoBase);
            this.ientBusinessorResidentialAddress = new entAddress();
            if (aentInvestorPermitApplicationAuthorizedPersonDetail.IentBusinessorResidentialAddress != null)
            {

                this.ientBusinessorResidentialAddress = aentInvestorPermitApplicationAuthorizedPersonDetail.IentBusinessorResidentialAddress;
            }

            this.ientCorrespondenceAddress = new entAddress();
            if (aentInvestorPermitApplicationAuthorizedPersonDetail.IentCorrespondenceAddress != null)
            {

                this.ientCorrespondenceAddress = aentInvestorPermitApplicationAuthorizedPersonDetail.IentCorrespondenceAddress;

            }
        }

        public entInvestorPermitApplicationAuthorizedPersonDetail GetProto()
        {
            entInvestorPermitApplicationAuthorizedPersonDetail lentInvestorPermitApplicationAuthorizedPersonDetail = new entInvestorPermitApplicationAuthorizedPersonDetail();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationAuthorizedPersonDetail);

            lentInvestorPermitApplicationAuthorizedPersonDetail.IentBusinessorResidentialAddress = new entAddress();
            if (this.ientBusinessorResidentialAddress != null)
            {
                lentInvestorPermitApplicationAuthorizedPersonDetail.IentBusinessorResidentialAddress = this.ientBusinessorResidentialAddress;
            }

            lentInvestorPermitApplicationAuthorizedPersonDetail.IentCorrespondenceAddress = new entAddress();
            if (this.ientCorrespondenceAddress != null)
            {
                lentInvestorPermitApplicationAuthorizedPersonDetail.IentCorrespondenceAddress = this.ientCorrespondenceAddress;
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationAuthorizedPersonDetail);
            return lentInvestorPermitApplicationAuthorizedPersonDetail;
        }
    }
}
