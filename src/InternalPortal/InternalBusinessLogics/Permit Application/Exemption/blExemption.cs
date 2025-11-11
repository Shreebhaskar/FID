using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace InternalBusinessLogics
{
    public class blExemption : blBase
    {
        public busExemption ibusExemption { get; set; }
        public blExemption(busExemption abusExemption) : base(abusExemption)
        {
            ibusExemption = abusExemption;
            iDLBase = new dlBase(ibusExemption.idoBase);
        }
        public void UpdateExemption()
        {
            try
            {
                //Update Permit Number Both Applicant and Dependent
                DataSet ldtset = dlBase.SelectSP("UpdateStatusForExemptionDetails", new string[] { "@PERMIT_APPLICATION_ID", "@EXEMPTION_STATUS_VALUE" },
                 new object[] { ibusExemption.idoBase.permit_application_id, ibusExemption.idoBase.exemption_status_value });
                if (ibusExemption.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                {
                    dlBase.SelectSP("APP_SP_UpdateExemptionNoForExemptionDetails", new string[] { "@PERMIT_APPLICATION_ID" },
                     new object[] { ibusExemption.idoBase.permit_application_id });
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void UpdateExemptionForSomeTypes()
        {
            try
            {
                //Update Permit Number Both Applicant and Dependent
                DataSet ldtset = dlBase.SelectSP("UpdateStatusForExemptionDetailsForSomeTypes", new string[] { "@PERMIT_APPLICATION_ID", "@EXEMPTION_STATUS_VALUE" },
                 new object[] { ibusExemption.idoBase.permit_application_id, ibusExemption.idoBase.exemption_status_value });
                if (ibusExemption.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                {
                    dlBase.SelectSP("APP_SP_UpdateExemptionNoForExemptionDetails", new string[] { "@PERMIT_APPLICATION_ID" },
                     new object[] { ibusExemption.idoBase.permit_application_id });
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal static cdoExemption GetCdoExemptionById(long exemption_id)
        {
            return dlBase.Select<cdoExemption>(new string[] { "EXEMPTION_ID" }, new string[] { "=" }, new object[] { exemption_id }).FirstOrDefault();
        }
        internal void SaveExemption()
        {
            if (CheckNativeBusIsNull())
                return;

            try
            {
                ValidateErrors();
                if (ibusExemption.errorMsgList != null && ibusExemption.errorMsgList.Count == 0)
                {
                    SaveInternal();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private bool CheckNativeBusIsNull()
        {
            if (ibusExemption == null || ibusExemption.idoBase == null)
                return true;

            return false;
        }
        private bool CheckPrimaryKeyIsZero()
        {
            if (CheckNativeBusIsNull() || ibusExemption.idoBase.exemption_id <= 0)
                return true;

            return false;
        }

        public override busBase ValidateErrors()
        {
            if (ibusExemption.errorMsgList == null)
                ibusExemption.errorMsgList = new List<uMessage>();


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
            if (ibusExemption.idoBase.permit_application_id <= 0)
                return;

            cdoPermitApplication lcdoPermitApplication = blPermitApplication.GetPermitApplicationById(ibusExemption.idoBase.permit_application_id);
            if (lcdoPermitApplication != null)
            {
                ibusExemption.idoBase.permit_application_no = lcdoPermitApplication.permit_application_no;
                ibusExemption.idoBase.permit_application_status = lcdoPermitApplication.status_description;
            }
        }

        public void LoadExemptionAndChild()
        {
            OpenExemption();
            SetNavigationType();
            LoadPermitChangeRequest();
        }
        public void OpenExemption()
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

        private void SetNavigationType()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusExemption.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                ibusExemption.idoBase.navigation_type = lbusPermitApplication.idoBase.permit_category_value;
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

            if (ibusExemption.ilstbusExemptionChangeRequests == null)
                ibusExemption.ilstbusExemptionChangeRequests = new List<busExemptionChangeRequest>();

            ibusExemption.ilstbusExemptionChangeRequests = dlBase.Select<busExemptionChangeRequest>(new string[] { "exemption_id" }, new string[] { "=" }, new object[] { ibusExemption.idoBase.exemption_id }).ToList();

            if (ibusExemption.ilstbusExemptionChangeRequests != null && ibusExemption.ilstbusExemptionChangeRequests.Count > 0)
            {
                foreach (var obj in ibusExemption.ilstbusExemptionChangeRequests)
                {
                    new blExemptionChangeRequest(obj).SetRequestByFullName();
                }
            }
        }
    }
}
