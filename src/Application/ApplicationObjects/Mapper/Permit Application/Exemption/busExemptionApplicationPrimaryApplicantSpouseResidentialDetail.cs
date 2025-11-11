using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationPrimaryApplicantSpouseResidentialDetail
    {
        public void GetBus(entExemptionApplicationPrimaryApplicantSpouseResidentialDetail aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            Mapper.GetBus(aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail, this.idoBase);
            this.ientPrimaryApplicantAddress = new entAddress();
            if (aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.PentPrimaryApplicantAddress != null)
            {
                this.ientPrimaryApplicantAddress = aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.PentPrimaryApplicantAddress;
            }

            this.ientSpouseAddress = new entAddress();
            if (aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.PentSpouseAddress != null)
            {
                this.ientSpouseAddress = aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.PentSpouseAddress;
            }
        }
        public entExemptionApplicationPrimaryApplicantSpouseResidentialDetail GetProto()
        {
            entExemptionApplicationPrimaryApplicantSpouseResidentialDetail lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new entExemptionApplicationPrimaryApplicantSpouseResidentialDetail();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail);
            lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.PentPrimaryApplicantAddress = new entAddress();
            if (this.ientPrimaryApplicantAddress != null)
            {
                lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.PentPrimaryApplicantAddress = this.ientPrimaryApplicantAddress;
            }

            lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.PentSpouseAddress = new entAddress();
            if (this.ientSpouseAddress != null)
            {
                lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.PentSpouseAddress = this.ientSpouseAddress;
            }
            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail);
            return lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail;
        }
        public entExemptionApplicationPrimaryApplicantSpouseResidentialDetailList GetProto(List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail> lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            entExemptionApplicationPrimaryApplicantSpouseResidentialDetailList lentExemptionApplicationPrimaryApplicantSpouseResidentialDetailList = new entExemptionApplicationPrimaryApplicantSpouseResidentialDetailList();
            foreach (busExemptionApplicationPrimaryApplicantSpouseResidentialDetail lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail in lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail)
            {
                lentExemptionApplicationPrimaryApplicantSpouseResidentialDetailList.PlstentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.Add(lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.GetProto());
            }

            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantSpouseResidentialDetailList);
            return lentExemptionApplicationPrimaryApplicantSpouseResidentialDetailList;
        }
    }
}
