using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using DocumentFormat.OpenXml.Spreadsheet;
using ExternalServiceLogics;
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
    public class blEmployer : blBase
    {
        public blEmployer(busEmployer abusEmployer) : base(abusEmployer)
        {
            ibusEmployer = abusEmployer;
            iDLBase = new dlBase(abusEmployer.idoBase);
        }

        [DataMember]
        public busEmployer ibusEmployer { get; private set; }

        static object _RefNoNoLock = new object();
        public string GenerateEmployerNo()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusEmployer.idoBase.employer_no))
                {
                    DataSet dt = dlBase.SelectSP(EmployerConstants.EmployerSP.APP_SP_GenerateEmployerRefNo, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { EmployerConstants.ReferenceNoConst.RefNo_Config_ID, EmployerConstants.ReferenceNoConst.RefNo_Config_Constatnt, EmployerConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusEmployer.idoBase.employer_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusEmployer.idoBase.employer_no;
            }
        }

        public void OpenEmployerWithChilds()
        {
            try
            {
                if (ibusEmployer?.idoBase?.employer_id > 0)
                {
                    Open();
                    LoadAllEmployerChilds();
                    CalculateDocumentExpiryDays();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadEmployerWithChildsByRefNo()
        {
            try
            {
                if (ibusEmployer?.idoBase?.employer_no != null)
                {

                    cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(
                               new string[] { "EMPLOYER_NO" }, new string[] { "=" },
                               new object[] { ibusEmployer.idoBase.employer_no }).FirstOrDefault();

                    if (lcdoEmployer != null)
                    {
                        ibusEmployer.idoBase = lcdoEmployer;
                        LoadAllEmployerChilds();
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
                if (ibusEmployer.ilstbusEmployerDocuments != null && ibusEmployer.ilstbusEmployerDocuments.Count > 0)
                {
                    foreach (var obj in ibusEmployer.ilstbusEmployerDocuments)
                    {
                        if (obj?.idoBase?.expiry_date != null)
                        {
                            long expiryday = ((long)(obj.idoBase.expiry_date.Value.Date - ibusEmployer.idoBase.registration_date.Date).TotalDays);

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

        public void LoadAllEmployerChilds()
        {
            try
            {
                if (ibusEmployer?.idoBase?.employer_id > 0)
                {
                    DataSet ds = dlBase.SelectSP(EmployerConstants.EmployerSP.APP_INT_SP_GetAllChildsOfEmployer, new string[] { "@EMPLOYER_ID" }, new object[] { ibusEmployer.idoBase.employer_id });
                    if (ds?.Tables?.Count > 0)
                    {
                        if (ds.Tables[0]?.Rows?.Count > 0)
                        {
                            ibusEmployer.ilstbusEmployerContacts = blBase.GetList<busEmployerContacts>(ds.Tables[0]);
                            foreach (busEmployerContacts lbusEmployerContacts in ibusEmployer.ilstbusEmployerContacts)
                            {
                                lbusEmployerContacts.ientAddress = LoadAddress(lbusEmployerContacts.idoBase.address_id);
                            }
                        }
                        if (ds.Tables[1]?.Rows?.Count > 0)
                        {
                            ibusEmployer.ilstbusEmployerDocuments = blBase.GetList<busEmployerDocuments>(ds.Tables[1]);
                            foreach (busEmployerDocuments doc in ibusEmployer.ilstbusEmployerDocuments)
                            {
                                blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(doc);
                                lblEmployerDocuments.LoadEmployerDocumentFile();
                            }
                        }
                        if (ds.Tables[2]?.Rows?.Count > 0)
                        {
                            ibusEmployer.ilstbusEmployerAgentLink = blBase.GetList<busEmployerAgentLink>(ds.Tables[2]);
                            if (ds.Tables[3]?.Rows?.Count > 0)
                            {
                                List<busAgent> lstbusAgent = blBase.GetList<busAgent>(ds.Tables[3]);
                                foreach (busEmployerAgentLink lbusEmployerAgentLink in ibusEmployer.ilstbusEmployerAgentLink)
                                {
                                    lbusEmployerAgentLink.ibusAgent = lstbusAgent.Where(x => x.idoBase.agent_id == lbusEmployerAgentLink.idoBase.agent_id).ToList().FirstOrDefault();
                                }
                            }
                        }
                        if (ds.Tables[3]?.Rows?.Count > 0)
                        {
                            ibusEmployer.ilstbusAgent = blBase.GetList<busAgent>(ds.Tables[3]);
                        }

                        if (ds.Tables[5]?.Rows?.Count > 0)
                        {
                            DataRow rw = ds.Tables[5].Rows[0];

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
                            ibusEmployer.idoBase.total_application_count = Convert.ToInt64(Total_application);
                            ibusEmployer.idoBase.total_approved_count = Convert.ToInt64(Total_approved);
                            ibusEmployer.idoBase.total_rejected_count = Convert.ToInt64(Total_rejected);
                            if (Total_application > 0 && Total_approved > 0)
                            {
                                ibusEmployer.idoBase.approved_Percentage = Convert.ToInt64((Total_approved / Total_application) * 100);

                            }
                            if (Total_application > 0 && Total_rejected > 0)
                            {
                                ibusEmployer.idoBase.reject_Percentage = Convert.ToInt64((Total_rejected / Total_application) * 100);
                            }

                            if (Total_application > 0 && Total_pending > 0)
                            {
                                ibusEmployer.idoBase.pending_Percentage = Convert.ToInt64((Total_pending / Total_application) * 100);
                            }
                        }


                    }
                    if (ibusEmployer.idoBase.address_id > 0)
                    {
                        ibusEmployer.ientAddress = LoadAddress(ibusEmployer.idoBase.address_id);
                    }
                    if (ibusEmployer.idoBase.photo_file_id > 0)
                    {
                        ibusEmployer.ientPhotoFile = LoadPhotoFile(ibusEmployer.idoBase.photo_file_id);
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

        public entPhotoFile LoadPhotoFile(long? PhotoFileID)
        {
            entPhotoFile lentPhotoFile = new entPhotoFile();
            try
            {
                if (PhotoFileID > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentPhotoFile = lPortalRegistrationLogic.OpenPortalPhotoFile(PhotoFileID);
                }
                return lentPhotoFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void EmployerResendLink()
        {
            throw new NotImplementedException();
        }

        public void SaveEmployerStatus(string status_value)
        {
            try
            {
                if (ibusEmployer != null && ibusEmployer.idoBase != null && ibusEmployer.idoBase.employer_id > 0)
                {
                    CheckIfUserCanChangeStatus();
                    if (ibusEmployer.errorMsgList == null || ibusEmployer.errorMsgList.Count == 0)
                    {
                        Open();
                        ibusEmployer.idoBase.status_value = status_value;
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
                if (ibusEmployer.errorMsgList == null)
                {
                    ibusEmployer.errorMsgList = new List<uMessage>();
                }
                if (ibusEmployer.userInfo != null && !string.IsNullOrWhiteSpace(ibusEmployer.userInfo.userLoginID))
                {
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusEmployer.userInfo.userLoginID);
                    if (lentAdmGroupList == null || lentAdmGroupList.IlstentGroup == null || !lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == MasterConstants.GroupName.senior_immigration_officer_group_name))
                    {
                        ibusEmployer.errorMsgList.Add(new uMessage { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2022) });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static cdoEmployer GetEmployerByColumnNameAndValue(string fieldName, object value)
        {
            return dlBase.Select<cdoEmployer>(new string[] { fieldName }, new string[] { "=" }, new object[] { value }).FirstOrDefault();
        }

        public static cdoEmployer GetEmployerById(long employer_id)
        {
            return GetEmployerByColumnNameAndValue("EMPLOYER_ID", employer_id);
        }
        public void SaveEmployer()
        {
            try
            {
                if (ibusEmployer != null && ibusEmployer.idoBase != null && ibusEmployer.idoBase.employer_id > 0)
                {                 
                    CheckIfUserCanChangeStatus();                 
                    if (ibusEmployer.errorMsgList == null || ibusEmployer.errorMsgList.Count == 0)
                    {
                        try
                        {                            
                            List<cdoEmployerContacts> lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(
                                new string[] { "EMPLOYER_ID" },
                                new string[] { "=" },
                                new object[] { ibusEmployer.idoBase.employer_id }
                            ).ToList();
                            if (ibusEmployer.idoBase.is_applicable_for_applying_exemption == "Y")
                            {

                                if (lcdoEmployerContacts.Any())
                                {
                                    foreach (var item in lcdoEmployerContacts.Where(c => c.contact_type_value == "ADMIN"))
                                    {
                                        busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
                                        lbusEmployerContacts.idoBase.employer_contact_id = item.employer_contact_id;
                                        blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                                        lblEmployerContacts.OpenEmployerContact();
                                        lblEmployerContacts.SaveEmployerContactPermitType();
                                    }
                                }
                            }
                            if (ibusEmployer.idoBase.is_applicable_for_applying_exemption == "N")
                            {

                                if (lcdoEmployerContacts.Any())
                                {
                                    foreach (var item in lcdoEmployerContacts)
                                    {
                                        busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
                                        lbusEmployerContacts.idoBase.employer_contact_id = item.employer_contact_id;
                                        blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                                        lblEmployerContacts.OpenEmployerContact();
                                        lblEmployerContacts.SaveEmployerContactPermitTypeForClearExemption();
                                    }
                                }
                            }
                            Save();
                        }
                        catch (Exception ex)
                        {
                            ErrorLog.Instance.WriteErrorLog(ex);
                            throw; 
                        }
                    }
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
