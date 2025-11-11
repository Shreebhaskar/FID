using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using DocumentFormat.OpenXml.Spreadsheet;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInstitution : blBase
    {
        public blInstitution(busInstitution abusInstitution) : base(abusInstitution)
        {
            ibusInstitution = abusInstitution;
            iDLBase = new dlBase(abusInstitution.idoBase);
        }

        [DataMember]
        public busInstitution ibusInstitution { get; private set; }

        static object _RefNoNoLock = new object();
        public string GenerateInstitutionNo()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusInstitution.idoBase.institution_no))
                {
                    DataSet dt = dlBase.SelectSP(InstitutionConstants.InstitutionSP.APP_SP_GenerateInstitutionRefNo, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { InstitutionConstants.ReferenceNoConst.RefNo_Config_ID, InstitutionConstants.ReferenceNoConst.RefNo_Config_Constatnt, InstitutionConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusInstitution.idoBase.institution_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusInstitution.idoBase.institution_no;
            }
        }

        public void OpenInstitutionWithChilds()
        {
            try
            {
                if (ibusInstitution?.idoBase?.institution_id > 0)
                {
                    Open();
                    LoadAllInstitutionChilds();
                    CalculateDocumentExpiryDays();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadInstitutionWithChildsByRefNo()
        {
            try
            {
                if (ibusInstitution?.idoBase?.institution_no != null)
                {

                    cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(
                               new string[] { "INSTITUTION_NO" }, new string[] { "=" },
                               new object[] { ibusInstitution.idoBase.institution_no }).FirstOrDefault();

                    if (lcdoInstitution != null)
                    {
                        ibusInstitution.idoBase = lcdoInstitution;
                        LoadAllInstitutionChilds();
                        CalculateDocumentExpiryDays();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CalculateDocumentExpiryDays()
        {
            try
            {
                if (ibusInstitution.ilstbusInstitutionDocuments != null && ibusInstitution.ilstbusInstitutionDocuments.Count > 0)
                {
                    foreach (var obj in ibusInstitution.ilstbusInstitutionDocuments)
                    {
                        if (obj?.idoBase?.expiry_date != null)
                        {
                            long expiryday = ((long)(obj.idoBase.expiry_date.Value.Date - ibusInstitution.idoBase.registration_date.Date).TotalDays);

                            if (expiryday > 0)
                            {
                                obj.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", expiryday);
                            }
                            else
                            {
                                obj.idoBase.str_expiry_comment = string.Format("Expired");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void LoadAllInstitutionChilds()
        {
            try
            {
                if (ibusInstitution?.idoBase?.institution_id > 0)
                {
                    DataSet ds = dlBase.SelectSP(InstitutionConstants.InstitutionSP.APP_INT_SP_GetAllChildsOfInstitution, new string[] { "@INSTITUTION_ID" }, new object[] { ibusInstitution.idoBase.institution_id });
                    if (ds?.Tables?.Count > 0)
                    {
                        if (ds.Tables[0]?.Rows?.Count > 0)
                        {
                            ibusInstitution.ilstbusInstitutionContacts = blBase.GetList<busInstitutionContacts>(ds.Tables[0]);
                            foreach (busInstitutionContacts lbusInstitutionContacts in ibusInstitution.ilstbusInstitutionContacts)
                            {
                                lbusInstitutionContacts.ientAddress = LoadAddress(lbusInstitutionContacts.idoBase.address_id);
                            }
                        }
                        if (ds.Tables[1]?.Rows?.Count > 0)
                        {
                            ibusInstitution.ilstbusInstitutionDocuments = blBase.GetList<busInstitutionDocuments>(ds.Tables[1]);
                            foreach (busInstitutionDocuments doc in ibusInstitution.ilstbusInstitutionDocuments)
                            {
                                blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(doc);
                                lblInstitutionDocuments.LoadInstitutionDocumentFile();
                            }
                        }

                        if (ds.Tables[3]?.Rows?.Count > 0)
                        {
                            DataRow rw = ds.Tables[3].Rows[0];

                            double Total_application = 0;
                            double Total_approved = 0;
                            double Total_rejected = 0;
                            double Total_pending = 0;

                            if (rw["TOTAL_APPLIED"] != DBNull.Value)
                            {
                                double.TryParse(Convert.ToString(rw["TOTAL_APPLIED"]), out Total_application);

                            }

                            if (rw["TOTAL_PENDING"] != DBNull.Value)
                            {
                                double.TryParse(Convert.ToString(rw["TOTAL_PENDING"]), out Total_pending);

                            }

                            if (rw["TOTAL_REJECTED"] != DBNull.Value)
                            {
                                double.TryParse(Convert.ToString(rw["TOTAL_REJECTED"]), out Total_rejected);

                            }

                            if (rw["TOTAL_APPROVED"] != DBNull.Value)
                            {
                                double.TryParse(Convert.ToString(rw["TOTAL_APPROVED"]), out Total_approved);

                            }
                            ibusInstitution.idoBase.total_application_count = Convert.ToInt64(Total_application);
                            ibusInstitution.idoBase.total_approved_count = Convert.ToInt64(Total_approved);
                            ibusInstitution.idoBase.total_rejected_count = Convert.ToInt64(Total_rejected);
                            if (Total_application > 0 && Total_approved > 0)
                            {
                                ibusInstitution.idoBase.approved_Percentage = Convert.ToInt64((Total_approved / Total_application) * 100);

                            }
                            if (Total_application > 0 && Total_rejected > 0)
                            {
                                ibusInstitution.idoBase.reject_Percentage = Convert.ToInt64((Total_rejected / Total_application) * 100);
                            }

                            if (Total_application > 0 && Total_pending > 0)
                            {
                                ibusInstitution.idoBase.pending_Percentage = Convert.ToInt64((Total_pending / Total_application) * 100);
                            }
                        }

                       
                    }
                    if (ibusInstitution.idoBase.address_id > 0)
                    {
                        ibusInstitution.ientAddress = LoadAddress(ibusInstitution.idoBase.address_id);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entAddress LoadAddress(long addressid)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (addressid > 0)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentAddress = lInternalServiceLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void InstitutionResendLink()
        {
            throw new NotImplementedException();
        }

        public void SaveInstitutionStatus(string status_value)
        {
            try
            {
                if (ibusInstitution != null && ibusInstitution.idoBase != null && ibusInstitution.idoBase.institution_id > 0)
                {
                    CheckIfUserCanChangeStatus();
                    if(ibusInstitution.errorMsgList == null || ibusInstitution.errorMsgList.Count == 0)
                    {
                        Open();
                        ibusInstitution.idoBase.status_value = status_value;
                        Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveInstitution( )
        {
            try
            {
                if (ibusInstitution != null && ibusInstitution.idoBase != null && ibusInstitution.idoBase.institution_id > 0)
                {
                    CheckIfUserCanChangeStatus();
                    if (ibusInstitution.errorMsgList == null || ibusInstitution.errorMsgList.Count == 0)
                    {
                        Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfUserCanChangeStatus()
        {
            try
            {
                if (ibusInstitution.errorMsgList == null)
                {
                    ibusInstitution.errorMsgList = new List<uMessage>();
                }
                if (ibusInstitution.userInfo != null && !string.IsNullOrWhiteSpace(ibusInstitution.userInfo.userLoginID))
                {
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusInstitution.userInfo.userLoginID);
                    if (lentAdmGroupList == null || lentAdmGroupList.IlstentGroup == null || !lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == MasterConstants.GroupName.senior_immigration_officer_group_name))
                    {
                        ibusInstitution.errorMsgList.Add(new uMessage { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5022) });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static cdoInstitution GetInstitutionByColumnNameAndValue(string fieldName, object value)
        {
            return dlBase.Select<cdoInstitution>(new string[] { fieldName }, new string[] { "=" }, new object[] { value }).FirstOrDefault();
        }

        public static cdoInstitution GetInstitutionById(long institution_id)
        {
            return GetInstitutionByColumnNameAndValue("INSTITUTION_ID", institution_id);
        }
    }
}
