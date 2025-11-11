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
    public class blWorkPermitApplicationPrimaryApplicantDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantDetail(busWorkPermitApplicationPrimaryApplicantDetail abusWorkPermitApplicationPrimaryApplicantDetail) : base(abusWorkPermitApplicationPrimaryApplicantDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantDetail = abusWorkPermitApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantDetail ibusWorkPermitApplicationPrimaryApplicantDetail { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }
        public void SaveWorkPermitApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                if(ibusWorkPermitApplicationPrimaryApplicantDetail!=null&&ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail!=null&& ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count>0)
                {
                    foreach(var obj in ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
                    {
                        busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();
                        lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = obj;
                        blWorkPermitApplicationPrimaryApplicantDependentsDetail lblWorkPermitApplicationPrimaryApplicantDependentsDetail = new blWorkPermitApplicationPrimaryApplicantDependentsDetail(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail);
                        lblWorkPermitApplicationPrimaryApplicantDependentsDetail.SaveWorkPermitApplicationPrimaryApplicantDependentsDetail();

                        ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Add(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail);
                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        //public void SaveWorkPermitApplicationPrimaryApplicantDependentsDetail()
        //{
        //    try
        //    {
        //        if (ibusWorkPermitApplicationPrimaryApplicantDetail != null && ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
        //        {
        //            foreach (var obj in ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
        //            {
        //                busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();
        //                lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = obj;
        //                blWorkPermitApplicationPrimaryApplicantDependentsDetail lblWorkPermitApplicationPrimaryApplicantDependentsDetail = new blWorkPermitApplicationPrimaryApplicantDependentsDetail(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail);
        //                lblWorkPermitApplicationPrimaryApplicantDependentsDetail.SaveWorkPermitApplicationPrimaryApplicantDependentsDetail();

        //                ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Add(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        internal void SaveWorkPermitApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDetail != null && ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase != null)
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
