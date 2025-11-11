using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail aentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail lentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail = new entCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail);

            return lentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail;
        }
    }
}
