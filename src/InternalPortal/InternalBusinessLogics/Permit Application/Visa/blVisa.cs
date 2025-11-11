using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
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
    public class blVisa : blBase
    {
        public blVisa(busVisa abusVisa) : base(abusVisa)
        {
            ibusVisa = abusVisa;
            iDLBase = new dlBase(abusVisa.idoBase);
        }

        [DataMember]
        public busVisa ibusVisa { get; private set; }

        public override busBase BeforeSave()
        {
            ibusVisa.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void LoadPermitAndChild()
        {
            if (ibusVisa.ilstbusVisaChangeRequest == null)
                ibusVisa.ilstbusVisaChangeRequest = new List<busVisaChangeRequest>();
            cdoPermitApplication lcdoPermitApplication = new cdoPermitApplication();
            try
            {
                if (ibusVisa.idoBase != null && ibusVisa.idoBase.visa_id > 0)
                {
                    Open();

                    ibusVisa.ilstbusVisaChangeRequest = dlBase.Select<busVisaChangeRequest>(new string[] { "VISA_ID" }, new string[] { "=" }, new object[] { ibusVisa.idoBase.visa_id }).ToList();

                    if (ibusVisa.ilstbusVisaChangeRequest != null && ibusVisa.ilstbusVisaChangeRequest.Count > 0)
                    {
                        foreach (var obj in ibusVisa.ilstbusVisaChangeRequest)
                        {
                            new blVisaChangeRequest(obj).SetRequestByFullName();
                        }
                    }

                    lcdoPermitApplication = dlBase.Select<cdoPermitApplication>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { ibusVisa.idoBase.permit_application_id }).FirstOrDefault();
                    if(lcdoPermitApplication != null)
                    {
                        ibusVisa.idoBase.permit_application_status = lcdoPermitApplication.status_description;
                        ibusVisa.idoBase.permit_application_no = lcdoPermitApplication.permit_application_no;
                        //ibusVisa.idoBase.permit_number = lcdoPermitApplication.permit_number;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

        }

        public void UpdateVisitorVisa()
        {
            try
            {
                DataSet ldtset = dlBase.SelectSP("UpdateStatusForVisitorVisaPermitDetails", new string[] { "@PERMIT_APPLICATION_ID", "@PERMIT_STATUS_VALUE" },
                 new object[] { ibusVisa.idoBase.permit_application_id, ibusVisa.idoBase.permit_status_value });
                if (ibusVisa.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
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

        public void SaveVisa()
        {
            try
            {
                if(ibusVisa != null && ibusVisa.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal static cdoVisa GetCdoVisaById(long visa_id)
        {
            return dlBase.Select<cdoVisa>(new string[] { "VISA_ID" }, new string[] { "=" }, new object[] { visa_id }).FirstOrDefault();
        }

        internal static cdoPermitApplication GetPermitapplicationDetails(long permit_application_id)
        {
            return dlBase.Select<cdoPermitApplication>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permit_application_id }).FirstOrDefault();
        }
    }
}