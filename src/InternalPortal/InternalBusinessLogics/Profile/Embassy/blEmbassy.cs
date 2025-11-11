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
    public class blEmbassy : blBase
    {
        public blEmbassy(busEmbassy abusEmbassy) : base(abusEmbassy)
        {
            ibusEmbassy = abusEmbassy;
            iDLBase = new dlBase(abusEmbassy.idoBase);
        }

        [DataMember]
        public busEmbassy ibusEmbassy { get; private set; }

        static object _RefNoNoLock = new object();
        public string GenerateEmbassyNo()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusEmbassy.idoBase.embassy_no))
                {
                    DataSet dt = dlBase.SelectSP(EmbassyConstants.EmbassySP.APP_SP_GenerateEmbassyRefNo, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { EmbassyConstants.ReferenceNoConst.RefNo_Config_ID, EmbassyConstants.ReferenceNoConst.RefNo_Config_Constatnt, EmbassyConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusEmbassy.idoBase.embassy_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusEmbassy.idoBase.embassy_no;
            }
        }

        public void OpenEmbassyWithChilds()
        {
            try
            {
                if (ibusEmbassy?.idoBase?.embassy_id > 0)
                {
                    Open();
                    LoadAllEmbassyChilds();
                    CalculateDocumentExpiryDays();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadEmbassyWithChildsByRefNo()
        {
            try
            {
                if (ibusEmbassy?.idoBase?.embassy_no != null)
                {

                    cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(
                               new string[] { "EMBASSY_NO" }, new string[] { "=" },
                               new object[] { ibusEmbassy.idoBase.embassy_no }).FirstOrDefault();

                    if (lcdoEmbassy != null)
                    {
                        ibusEmbassy.idoBase = lcdoEmbassy;
                        LoadAllEmbassyChilds();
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
                if (ibusEmbassy.ilstbusEmbassyDocuments != null && ibusEmbassy.ilstbusEmbassyDocuments.Count > 0)
                {
                    foreach (var obj in ibusEmbassy.ilstbusEmbassyDocuments)
                    {
                        if (obj?.idoBase?.expiry_date != null)
                        {
                            long expiryday = ((long)(obj.idoBase.expiry_date.Value.Date - ibusEmbassy.idoBase.registration_date.Date).TotalDays);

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

        public void LoadAllEmbassyChilds()
        {
            try
            {
                if (ibusEmbassy?.idoBase?.embassy_id > 0)
                {
                    DataSet ds = dlBase.SelectSP(EmbassyConstants.EmbassySP.APP_INT_SP_GetAllChildsOfEmbassy, new string[] { "@EMBASSY_ID" }, new object[] { ibusEmbassy.idoBase.embassy_id });
                    if (ds?.Tables?.Count > 0)
                    {
                        if (ds.Tables[0]?.Rows?.Count > 0)
                        {
                            ibusEmbassy.ilstbusEmbassyContacts = blBase.GetList<busEmbassyContacts>(ds.Tables[0]);
                            foreach (busEmbassyContacts lbusEmbassyContacts in ibusEmbassy.ilstbusEmbassyContacts)
                            {
                                lbusEmbassyContacts.ientAddress = LoadAddress(lbusEmbassyContacts.idoBase.address_id);
                            }
                        }
                        if (ds.Tables[1]?.Rows?.Count > 0)
                        {
                            ibusEmbassy.ilstbusEmbassyDocuments = blBase.GetList<busEmbassyDocuments>(ds.Tables[1]);
                            foreach (busEmbassyDocuments doc in ibusEmbassy.ilstbusEmbassyDocuments)
                            {
                                blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(doc);
                                lblEmbassyDocuments.LoadEmbassyDocumentFile();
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
                            ibusEmbassy.idoBase.total_application_count = Convert.ToInt64(Total_application);
                            ibusEmbassy.idoBase.total_approved_count = Convert.ToInt64(Total_approved);
                            ibusEmbassy.idoBase.total_rejected_count = Convert.ToInt64(Total_rejected);
                            if (Total_application > 0 && Total_approved > 0)
                            {
                                ibusEmbassy.idoBase.approved_Percentage = Convert.ToInt64((Total_approved / Total_application) * 100);

                            }
                            if (Total_application > 0 && Total_rejected > 0)
                            {
                                ibusEmbassy.idoBase.reject_Percentage = Convert.ToInt64((Total_rejected / Total_application) * 100);
                            }

                            if (Total_application > 0 && Total_pending > 0)
                            {
                                ibusEmbassy.idoBase.pending_Percentage = Convert.ToInt64((Total_pending / Total_application) * 100);
                            }
                        }

                       
                    }
                    if (ibusEmbassy.idoBase.address_id > 0)
                    {
                        ibusEmbassy.ientAddress = LoadAddress(ibusEmbassy.idoBase.address_id);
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

        public void EmbassyResendLink()
        {
            throw new NotImplementedException();
        }

        public void SaveEmbassyStatus(string status_value)
        {
            try
            {
                if (ibusEmbassy != null && ibusEmbassy.idoBase != null && ibusEmbassy.idoBase.embassy_id > 0)
                {
                    CheckIfUserCanChangeStatus();
                    if(ibusEmbassy.errorMsgList == null || ibusEmbassy.errorMsgList.Count == 0)
                    {
                        Open();
                        ibusEmbassy.idoBase.status_value = status_value;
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
        public void SaveEmbassy()
        {
            try
            {
                if (ibusEmbassy != null && ibusEmbassy.idoBase != null && ibusEmbassy.idoBase.embassy_id > 0)
                {
                    CheckIfUserCanChangeStatus();
                    if (ibusEmbassy.errorMsgList == null || ibusEmbassy.errorMsgList.Count == 0)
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
                if (ibusEmbassy.errorMsgList == null)
                {
                    ibusEmbassy.errorMsgList = new List<uMessage>();
                }
                if (ibusEmbassy.userInfo != null && !string.IsNullOrWhiteSpace(ibusEmbassy.userInfo.userLoginID))
                {
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusEmbassy.userInfo.userLoginID);
                    if (lentAdmGroupList == null || lentAdmGroupList.IlstentGroup == null || !lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == MasterConstants.GroupName.senior_immigration_officer_group_name))
                    {
                        ibusEmbassy.errorMsgList.Add(new uMessage { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4522) });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static cdoEmbassy GetEmbassyByColumnNameAndValue(string fieldName, object value)
        {
            return dlBase.Select<cdoEmbassy>(new string[] { fieldName }, new string[] { "=" }, new object[] { value }).FirstOrDefault();
        }

        public static cdoEmbassy GetEmbassyById(long embassy_id)
        {
            return GetEmbassyByColumnNameAndValue("EMBASSY_ID", embassy_id);
        }
    }
}
