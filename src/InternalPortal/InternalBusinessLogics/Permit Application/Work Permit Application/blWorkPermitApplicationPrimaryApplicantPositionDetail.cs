using AdminUtility;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPrimaryApplicantPositionDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantPositionDetail(busWorkPermitApplicationPrimaryApplicantPositionDetail abusWorkPermitApplicationPrimaryApplicantPositionDetail) : base(abusWorkPermitApplicationPrimaryApplicantPositionDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantPositionDetail = abusWorkPermitApplicationPrimaryApplicantPositionDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantPositionDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantPositionDetail ibusWorkPermitApplicationPrimaryApplicantPositionDetail { get; private set; }

        public void SaveEmployementPositionDetail(busWorkPermitApplicationPrimaryApplicantPositionDetail lbusWorkPermitApplicationPrimaryApplicantPositionDetail)
        {
            try
            {
                Save();
                ibusWorkPermitApplicationPrimaryApplicantPositionDetail.idoBase.last_edited_by_full_name =
                       AdminWrapper.GetUserFullNameByUserLoginId(ibusWorkPermitApplicationPrimaryApplicantPositionDetail.idoBase.modified_by);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
