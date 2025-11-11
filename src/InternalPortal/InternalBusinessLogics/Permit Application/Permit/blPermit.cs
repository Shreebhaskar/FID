using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermit : blBase
    {
        public blPermit(busPermit abusPermit) : base(abusPermit)
        {
            ibusPermit = abusPermit;
        }


        [DataMember]
        public busPermit ibusPermit { get; private set; }

        public void OpenPermit()
        {
            if (CheckPrimaryKeyIsZero())
                return;

            try
            {
                Open();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public override busBase AfterOpen()
        {
            SetPermitApplicationDetail();
            return base.AfterOpen();
        }
        public void LoadPermitAndChild()
        {
            OpenPermit();
            SetNavigationType();       
            LoadPermitChangeRequest();
        }

        private void SetNavigationType()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id=ibusPermit.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                ibusPermit.idoBase.navigation_type = lbusPermitApplication.idoBase.permit_category_value;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void LoadPermitChangeRequest()
        {
            if (CheckPrimaryKeyIsZero())
                return;

            if (ibusPermit.ilstbusPermitChangeRequests == null)
                ibusPermit.ilstbusPermitChangeRequests = new List<busPermitChangeRequest>();

            ibusPermit.ilstbusPermitChangeRequests = dlBase.Select<busPermitChangeRequest>(new string[] { "permit_id" }, new string[] { "=" }, new object[] { ibusPermit.idoBase.permit_id }).ToList();

            if (ibusPermit.ilstbusPermitChangeRequests != null && ibusPermit.ilstbusPermitChangeRequests.Count > 0)
            {
                foreach (var obj in ibusPermit.ilstbusPermitChangeRequests)
                {
                    new blPermitChangeRequest(obj).SetRequestByFullName();
                }
            }
        }

        public void UpdatePermit()
        {
            try
            {
                //Update Permit Number Both Applicant and Dependent
                DataSet ldtset = dlBase.SelectSP("UpdateStatusForPermitDetails", new string[] { "@PERMIT_APPLICATION_ID", "@PERMIT_STATUS_VALUE" },
                 new object[] { ibusPermit.idoBase.permit_application_id, ibusPermit.idoBase.permit_status_value });
                if (ibusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                {
                    dlBase.SelectSP("APP_SP_UpdatePermitNoForPermitDetails", new string[] { "@PERMIT_APPLICATION_ID" },
                     new object[] { ibusPermit.idoBase.permit_application_id });
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private bool CheckNativeBusIsNull()
        {
            if (ibusPermit == null || ibusPermit.idoBase == null)
                return true;

            return false;
        }
        private bool CheckPrimaryKeyIsZero()
        {
            if (CheckNativeBusIsNull() || ibusPermit.idoBase.permit_id <= 0)
                return true;

            return false;
        }

        internal static cdoPermit GetCdoPermitById(long permit_id)
        {
            return dlBase.Select<cdoPermit>(new string[] { "PERMIT_ID" }, new string[] { "=" }, new object[] { permit_id }).FirstOrDefault();
        }

        internal void SavePermit()
        {
            if (CheckNativeBusIsNull())
                return;

            try
            {
                ValidateErrors();
                if (ibusPermit.errorMsgList != null && ibusPermit.errorMsgList.Count == 0)
                {
                    SaveInternal();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public override busBase ValidateErrors()
        {
            if (ibusPermit.errorMsgList == null)
                ibusPermit.errorMsgList = new List<uMessage>();


            return base.ValidateErrors();
        }
        private void SaveInternal()
        {
            if (CheckNativeBusIsNull())
                return;

            try
            {
                Save();
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                throw e;
            }
        }
        public override busBase AfterSave()
        {
            SetPermitApplicationDetail();
            return base.AfterSave();
        }
        private void SetPermitApplicationDetail()
        {
            if (ibusPermit.idoBase.permit_application_id <= 0)
                return;

            cdoPermitApplication lcdoPermitApplication = blPermitApplication.GetPermitApplicationById(ibusPermit.idoBase.permit_application_id);
            if(lcdoPermitApplication != null)
            {
                ibusPermit.idoBase.permit_application_no = lcdoPermitApplication.permit_application_no;
                ibusPermit.idoBase.permit_application_status = lcdoPermitApplication.status_description;
                ibusPermit.idoBase.permit_application_status_value = lcdoPermitApplication.status_value;
            }
        }

        public void UpdateVisitorsPermit()
        {
            try
            {
                DataSet ldtset = dlBase.SelectSP("UpdateStatusForVisitorsPermitDetails", new string[] { "@PERMIT_APPLICATION_ID", "@PERMIT_STATUS_VALUE" },
                 new object[] { ibusPermit.idoBase.permit_application_id, ibusPermit.idoBase.permit_status_value });
                if (ibusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                {
                    //dlBase.SelectSP("APP_SP_UpdatePermitNoForPermitDetails", new string[] { "@PERMIT_APPLICATION_ID" },
                    // new object[] { ibusPermit.idoBase.permit_application_id });
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void UpdateResidentPermit()
        {
            try
            {
                //Update Permit Number Both Applicant and Dependent
                DataSet ldtset = dlBase.SelectSP("UpdateStatusForPermitDetails", new string[] { "@PERMIT_APPLICATION_ID", "@PERMIT_STATUS_VALUE" },
                 new object[] { ibusPermit.idoBase.permit_application_id, ibusPermit.idoBase.permit_status_value });
                if (ibusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                {
                    dlBase.SelectSP("APP_SP_UpdatePermitNoForPermitDetailsForResidentPermit", new string[] { "@PERMIT_APPLICATION_ID" },
                     new object[] { ibusPermit.idoBase.permit_application_id });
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