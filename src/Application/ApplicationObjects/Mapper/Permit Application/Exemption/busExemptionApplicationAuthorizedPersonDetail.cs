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
    public partial class busExemptionApplicationAuthorizedPersonDetail
    {
        public void GetBus(entExemptionApplicationAuthorizedPersonDetail aentExemptionApplicationAuthorizedPersonDetail)
        {
            Mapper.GetBus(aentExemptionApplicationAuthorizedPersonDetail, this.idoBase);
            this.ientBusinessorResidentialAddress = new entAddress();
            if (aentExemptionApplicationAuthorizedPersonDetail.IentBusinessorResidentialAddress != null)
            {
                this.ientBusinessorResidentialAddress = aentExemptionApplicationAuthorizedPersonDetail.IentBusinessorResidentialAddress;
            }  this.ientCorrespondenceAddress = new entAddress();
            if (aentExemptionApplicationAuthorizedPersonDetail.IentCorrespondenceAddress != null)
            {
                this.ientCorrespondenceAddress = aentExemptionApplicationAuthorizedPersonDetail.IentCorrespondenceAddress;
            }
        }
        public entExemptionApplicationAuthorizedPersonDetail GetProto()
        {
            entExemptionApplicationAuthorizedPersonDetail lentExemptionApplicationAuthorizedPersonDetail = new entExemptionApplicationAuthorizedPersonDetail();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationAuthorizedPersonDetail);

            lentExemptionApplicationAuthorizedPersonDetail.IentBusinessorResidentialAddress = new entAddress();
            if (this.ientBusinessorResidentialAddress != null)
            {
                lentExemptionApplicationAuthorizedPersonDetail.IentBusinessorResidentialAddress = this.ientBusinessorResidentialAddress;
            } 

            lentExemptionApplicationAuthorizedPersonDetail.IentCorrespondenceAddress = new entAddress();
            if (this.ientCorrespondenceAddress != null)
            {
                lentExemptionApplicationAuthorizedPersonDetail.IentCorrespondenceAddress = this.ientCorrespondenceAddress;
            }
            CommonMapper.SetMessages(this, lentExemptionApplicationAuthorizedPersonDetail);
            return lentExemptionApplicationAuthorizedPersonDetail;
        }
    }
}
