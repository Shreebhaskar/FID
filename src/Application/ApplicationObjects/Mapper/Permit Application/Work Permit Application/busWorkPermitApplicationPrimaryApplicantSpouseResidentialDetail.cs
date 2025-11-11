using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail, this.idoBase);

            this.ientPrimaryApplicantAddress = new entAddress();
            if (aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.PentPrimaryApplicantAddress != null)
            {
                this.ientPrimaryApplicantAddress = aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.PentPrimaryApplicantAddress;
            }

            this.ientSpouseAddress = new entAddress();
            if (aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.PentSpouseAddress != null)
            {
                this.ientSpouseAddress = aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.PentSpouseAddress;
            }
        }

        public entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail);

            lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.PentPrimaryApplicantAddress = new entAddress();
            if (this.ientPrimaryApplicantAddress != null)
            {
                lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.PentPrimaryApplicantAddress = this.ientPrimaryApplicantAddress;
            }

            lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.PentSpouseAddress = new entAddress();
            if (this.ientSpouseAddress != null)
            {
                lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.PentSpouseAddress = this.ientSpouseAddress;
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail);
            return lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail;
        }


        public entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList GetProto(List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail> lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList = new entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList();
            foreach (busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail in lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail)
            {
                lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList.PlstentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.Add(lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList);
            return lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList;
        }
    }
}
