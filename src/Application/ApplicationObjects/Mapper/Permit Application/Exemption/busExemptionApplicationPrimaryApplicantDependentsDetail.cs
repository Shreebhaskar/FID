using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{ 

    public partial class busExemptionApplicationPrimaryApplicantDependentsDetail
    {
        public void GetBus(entExemptionApplicationPrimaryApplicantDependentsDetail aentExemptionApplicationPrimaryApplicantDependentsDetail)
        {
            Mapper.GetBus(aentExemptionApplicationPrimaryApplicantDependentsDetail, this.idoBase);
            if (aentExemptionApplicationPrimaryApplicantDependentsDetail.PlstentExemptionApplicationDocuments != null && aentExemptionApplicationPrimaryApplicantDependentsDetail.PlstentExemptionApplicationDocuments.Count > 0)
            {
                foreach (var lExemptionApplicationDocuments in aentExemptionApplicationPrimaryApplicantDependentsDetail.PlstentExemptionApplicationDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationPrimaryApplicantDetail = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationPrimaryApplicantDetail.GetBus(lExemptionApplicationDocuments);
                    this.ilstbusExemptionApplicationDocuments.Add(lbusExemptionApplicationPrimaryApplicantDetail);
                }
            }
        }
        public entExemptionApplicationPrimaryApplicantDependentsDetail GetProto()
        {
            entExemptionApplicationPrimaryApplicantDependentsDetail lentExemptionApplicationPrimaryApplicantDependentsDetail = new entExemptionApplicationPrimaryApplicantDependentsDetail();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationPrimaryApplicantDependentsDetail);

            if (this.ilstbusExemptionApplicationDocuments != null && this.ilstbusExemptionApplicationDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationDocuments)
                {
                    lentExemptionApplicationPrimaryApplicantDependentsDetail.PlstentExemptionApplicationDocuments.Add(obj.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantDependentsDetail);
            return lentExemptionApplicationPrimaryApplicantDependentsDetail;
        }

        public entExemptionApplicationPrimaryApplicantDependentsDetailList GetProto(List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail)
        {
            entExemptionApplicationPrimaryApplicantDependentsDetailList lentExemptionApplicationPrimaryApplicantDependentsDetailList = new entExemptionApplicationPrimaryApplicantDependentsDetailList();
            if (lstbusExemptionApplicationPrimaryApplicantDependentsDetail != null && lstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
            {
                foreach (busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail in lstbusExemptionApplicationPrimaryApplicantDependentsDetail)
                {
                    lentExemptionApplicationPrimaryApplicantDependentsDetailList.PlstentExemptionApplicationPrimaryApplicantDependentsDetail.Add(lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantDependentsDetailList);
            return lentExemptionApplicationPrimaryApplicantDependentsDetailList;
        }
        public entExemptionApplicationPrimaryApplicantDependentsDetailList GetProto(List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail, busExemptionApplicationPrimaryApplicantDependentsDetail llbusExemptionApplicationPrimaryApplicantDependentsDetail)
        {
            entExemptionApplicationPrimaryApplicantDependentsDetailList lstentExemptionApplicationPrimaryApplicantDependentsDetailList = new entExemptionApplicationPrimaryApplicantDependentsDetailList();
            foreach (busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail in lstbusExemptionApplicationPrimaryApplicantDependentsDetail)
            {
                lstentExemptionApplicationPrimaryApplicantDependentsDetailList.PlstentExemptionApplicationPrimaryApplicantDependentsDetail.Add(lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto());
            }

            CommonMapper.SetMessages(llbusExemptionApplicationPrimaryApplicantDependentsDetail, lstentExemptionApplicationPrimaryApplicantDependentsDetailList);
            return lstentExemptionApplicationPrimaryApplicantDependentsDetailList;
        }
    }
}
