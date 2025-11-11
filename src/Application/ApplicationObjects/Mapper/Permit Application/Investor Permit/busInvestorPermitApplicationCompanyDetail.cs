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
    public partial class busInvestorPermitApplicationCompanyDetail
    {
        public void GetBus(entInvestorPermitApplicationCompanyDetail aentInvestorPermitApplicationCompanyDetail)
        {
            Mapper.GetBus(aentInvestorPermitApplicationCompanyDetail, this.idoBase);

            if (aentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationEmployedPersonDetail != null && aentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationEmployedPersonDetail.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail in aentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationEmployedPersonDetail)
                {
                    busInvestorPermitApplicationEmployedPersonDetail lbusInvestorPermitApplicationEmployedPersonDetail = new busInvestorPermitApplicationEmployedPersonDetail();
                    lbusInvestorPermitApplicationEmployedPersonDetail.GetBus(lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail);
                    this.ilstbusInvestorPermitApplicationEmployedPersonDetail.Add(lbusInvestorPermitApplicationEmployedPersonDetail);
                }
            }

            if (aentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationInvestmentThreshold != null && aentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationInvestmentThreshold.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail in aentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationInvestmentThreshold)
                {
                    busInvestorPermitApplicationInvestmentThreshold lbusInvestorPermitApplicationInvestmentThreshold = new busInvestorPermitApplicationInvestmentThreshold();
                    lbusInvestorPermitApplicationInvestmentThreshold.GetBus(lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail);
                    this.ilstbusInvestorPermitApplicationInvestmentThreshold.Add(lbusInvestorPermitApplicationInvestmentThreshold);
                }
            }

            if (aentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationDocuments != null && aentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationDocuments.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail in aentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationDocuments)
                {
                    busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
                    lbusInvestorPermitApplicationDocuments.GetBus(lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail);
                    this.ilstbusInvestorPermitApplicationDocuments.Add(lbusInvestorPermitApplicationDocuments);
                }
            }

            this.ientcompanyAddress = new entAddress();
            if (aentInvestorPermitApplicationCompanyDetail.IentCompanyAddress != null)
            {
                this.ientcompanyAddress = aentInvestorPermitApplicationCompanyDetail.IentCompanyAddress;
            }


        }

        public entInvestorPermitApplicationCompanyDetail GetProto()
        {
            entInvestorPermitApplicationCompanyDetail lentInvestorPermitApplicationCompanyDetail = new entInvestorPermitApplicationCompanyDetail();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationCompanyDetail);

            if (this.ilstbusInvestorPermitApplicationEmployedPersonDetail != null && this.ilstbusInvestorPermitApplicationEmployedPersonDetail.Count > 0)
            {
                foreach (busInvestorPermitApplicationEmployedPersonDetail obj in this.ilstbusInvestorPermitApplicationEmployedPersonDetail)
                {
                    lentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationEmployedPersonDetail.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInvestorPermitApplicationInvestmentThreshold != null && this.ilstbusInvestorPermitApplicationInvestmentThreshold.Count > 0)
            {
                foreach (busInvestorPermitApplicationInvestmentThreshold obj in this.ilstbusInvestorPermitApplicationInvestmentThreshold)
                {
                    lentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationInvestmentThreshold.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInvestorPermitApplicationDocuments != null && this.ilstbusInvestorPermitApplicationDocuments.Count > 0)
            {
                foreach (busInvestorPermitApplicationDocuments obj in this.ilstbusInvestorPermitApplicationDocuments)
                {
                    lentInvestorPermitApplicationCompanyDetail.PlstentInvestorPermitApplicationDocuments.Add(obj.GetProto());
                }
            }


            lentInvestorPermitApplicationCompanyDetail.IentCompanyAddress = new entAddress();
            if (this.ientcompanyAddress != null)
            {
                lentInvestorPermitApplicationCompanyDetail.IentCompanyAddress = this.ientcompanyAddress;
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationCompanyDetail);
            return lentInvestorPermitApplicationCompanyDetail;
        }
    }
}
