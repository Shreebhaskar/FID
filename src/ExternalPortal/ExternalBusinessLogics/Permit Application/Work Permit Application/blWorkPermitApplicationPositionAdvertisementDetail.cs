using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPositionAdvertisementDetail : blBase
    {
        public blWorkPermitApplicationPositionAdvertisementDetail(busWorkPermitApplicationPositionAdvertisementDetail abusWorkPermitApplicationPositionAdvertisementDetail) : base(abusWorkPermitApplicationPositionAdvertisementDetail)
        {
            ibusWorkPermitApplicationPositionAdvertisementDetail = abusWorkPermitApplicationPositionAdvertisementDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPositionAdvertisementDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPositionAdvertisementDetail ibusWorkPermitApplicationPositionAdvertisementDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public List<busWorkPermitApplicationPositionAdvertisementDetail> DeleteWorkPermitApplicationPositionAdvertisementDetail()
        {
            List<busWorkPermitApplicationPositionAdvertisementDetail> lstbusWorkPermitApplicationPositionAdvertisementDetail = new List<busWorkPermitApplicationPositionAdvertisementDetail>();
            try
            {
                if (ibusWorkPermitApplicationPositionAdvertisementDetail != null && ibusWorkPermitApplicationPositionAdvertisementDetail.idoBase != null && ibusWorkPermitApplicationPositionAdvertisementDetail.idoBase.work_permit_application_position_advertisement_detail_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPositionAdvertisementDetail = dlBase.Select<busWorkPermitApplicationPositionAdvertisementDetail>(new string[] { "WORK_PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPositionAdvertisementDetail.idoBase.work_permit_application_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPositionAdvertisementDetail;
        }

        internal void SaveWorkPermitApplicationPositionAdvertisementDetail()
        {
            try
            {
                if(ibusWorkPermitApplicationPositionAdvertisementDetail != null && ibusWorkPermitApplicationPositionAdvertisementDetail.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
