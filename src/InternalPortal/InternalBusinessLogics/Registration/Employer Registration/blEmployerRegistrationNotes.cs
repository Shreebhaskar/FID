using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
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
    public class blEmployerRegistrationNotes : blBase
    {
        public blEmployerRegistrationNotes(busEmployerRegistrationNotes abusEmployerRegistrationNotes) : base(abusEmployerRegistrationNotes)
        {
            ibusEmployerRegistrationNotes = abusEmployerRegistrationNotes;
            iDLBase = new dlBase(abusEmployerRegistrationNotes.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationNotes ibusEmployerRegistrationNotes { get; private set; }

        public void CreateNewEmployerRegistrationNotes(entLongStringData astrApplicationStatus)
        {
            try
            {
                ibusEmployerRegistrationNotes.idoBase.status_value = astrApplicationStatus.Data1;
                ibusEmployerRegistrationNotes.iDDLStatus = LoadDDLStatusBasedOnCurrentStatus(astrApplicationStatus.Data1);
                ibusEmployerRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusEmployerRegistrationNotes.idoBase.entered_date = DateTime.Now;
                ibusEmployerRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmployerRegistrationNotes.idoBase.entered_by);
                LoadEmployerRegistrationNotesRejectionReason(astrApplicationStatus.Data);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void LoadEmployerRegistrationNotesRejectionReason(long employer_registration_id)
        {
            try
            {
                busEmployerRegistrationNotes lbusEmployerRegistrationNotes = dlBase.Select<busEmployerRegistrationNotes>(new string[] { "EMPLOYER_REGISTRATION_ID", "STATUS_VALUE" }, new string[] { "=", "=" }, new object[] { employer_registration_id, EmployerRegistrationConstants.ApplicationStatus.recommond_for_refusal }).FirstOrDefault();
                if (lbusEmployerRegistrationNotes != null)
                {
                    List<busEmployerRegistrationNotesRejectionReason> lstbusEmployerRegistrationNotesRejectionReason = dlBase.Select<busEmployerRegistrationNotesRejectionReason>(new string[] { "EMPLOYER_REGISTRATION_NOTES_ID" }, new string[] { "=" }, new object[] { lbusEmployerRegistrationNotes.idoBase.employer_registration_notes_id });
                    if (lstbusEmployerRegistrationNotesRejectionReason != null && lstbusEmployerRegistrationNotesRejectionReason.Count > 0)
                    {
                        if (ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason == null)
                        {
                            ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason = new List<busEmployerRegistrationNotesRejectionReason>();
                        }
                        foreach (var item in lstbusEmployerRegistrationNotesRejectionReason)
                        {
                            busEmployerRegistrationNotesRejectionReason lbusEmployerRegistrationNotesRejectionReason = new busEmployerRegistrationNotesRejectionReason();
                            lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_value = item.idoBase.reason_value;
                            lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_description = item.idoBase.reason_description;
                            lbusEmployerRegistrationNotesRejectionReason.idoBase.is_checked = item.idoBase.is_checked;
                            lbusEmployerRegistrationNotesRejectionReason.idoBase.other_reason = item.idoBase.other_reason;
                            ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason.Add(lbusEmployerRegistrationNotesRejectionReason);
                        }
                    }
                }
                else
                {
                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmployerRegistrationConstants.EmployerRegistration.notes_rejection_reason_id);
                    if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                    {
                        if (ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason == null)
                        {
                            ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason = new List<busEmployerRegistrationNotesRejectionReason>();
                        }
                        foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                        {
                            busEmployerRegistrationNotesRejectionReason lbusEmployerRegistrationNotesRejectionReason = new busEmployerRegistrationNotesRejectionReason();
                            lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                            lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                            ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason.Add(lbusEmployerRegistrationNotesRejectionReason);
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

        internal void SaveEmployerRegistrationNotes()
        {
            try
            {

                ibusEmployerRegistrationNotes.errorMsgList = new List<uMessage>();
                ibusEmployerRegistrationNotes.infoMessge = new uMessage();

                ValidateEmployerRegistrationNotesMandatoryFields();
                if (ibusEmployerRegistrationNotes.errorMsgList == null ||
                ibusEmployerRegistrationNotes.errorMsgList.Count == 0)
                {
                    Save();
                    if (ibusEmployerRegistrationNotes.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.recommond_for_refusal || ibusEmployerRegistrationNotes.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        SaveEmployerRegistrationNotesRejectionReasons();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveEmployerRegistrationNotesRejectionReasons()
        {
            try
            {
                if (ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason != null && ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason.Count > 0)
                {
                    string reason_in_json = JsonUtility.SerializeObject(ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason);
                    if (!string.IsNullOrEmpty(reason_in_json) && ibusEmployerRegistrationNotes.idoBase.employer_registration_notes_id > 0 && ibusEmployerRegistrationNotes.userInfo != null)
                    {
                        DataSet lDataSet = dlBase.SelectSP(EmployerRegistrationConstants.SP.APP_SP_SaveEmployerRegistrationNotesRejectionReasons,
                            new string[] { "@EMPLOYER_REGISTRATION_NOTES_ID", "@REASON_IN_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusEmployerRegistrationNotes.idoBase.employer_registration_notes_id, reason_in_json, ibusEmployerRegistrationNotes.userInfo.userLoginID });
                        if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                        {
                            ibusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason = blBase.GetList<busEmployerRegistrationNotesRejectionReason>(lDataSet.Tables[0]);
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

        private void ValidateEmployerRegistrationNotesMandatoryFields()
        {
            try
            {
                if (ibusEmployerRegistrationNotes.errorMsgList == null)
                    ibusEmployerRegistrationNotes.errorMsgList = new List<uMessage>();

                if (ibusEmployerRegistrationNotes.errorMsgList == null || ibusEmployerRegistrationNotes.errorMsgList.Count == 0)
                {
                    if (string.IsNullOrEmpty(ibusEmployerRegistrationNotes.idoBase.notes))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5742);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Notes  can not be empty";
                        ibusEmployerRegistrationNotes.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusEmployerRegistrationNotes.idoBase.status_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Status can not be empty";
                        ibusEmployerRegistrationNotes.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<entDDLClass> LoadDDLStatusBasedOnCurrentStatus(string astrApplicationStatus)
        {
            try
            {
                List<entDDLClass> ilistDDLClass = new List<entDDLClass>();
                if (!string.IsNullOrEmpty(astrApplicationStatus))
                {

                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmployerRegistrationConstants.ApplicationStatus.Status_Id);
                    if (lentconfigValueList.IlistConfigValue.Count > 0 && lentconfigValueList != null)
                    {
                        foreach (var obj in lentconfigValueList.IlistConfigValue)
                        {
                            entDDLClass lDDLClass = new entDDLClass();
                            lDDLClass.Id = obj.ConfigId;
                            lDDLClass.Constant = obj.ConfigConstant;
                            lDDLClass.Description = obj.ConfigConstDescription;
                            ilistDDLClass.Add(lDDLClass);
                        }
                    }

                    if (ilistDDLClass != null && ilistDDLClass.Count > 0)
                    {
                        switch (astrApplicationStatus)
                        {                            
                            case EmployerRegistrationConstants.ApplicationStatus.Pending_Verification:

                                ilistDDLClass.RemoveAll(x => x.Constant != EmployerRegistrationConstants.ApplicationStatus.Pending_Verification &&
                               x.Constant != EmployerRegistrationConstants.ApplicationStatus.Pending_Approval &&
                               x.Constant != EmployerRegistrationConstants.ApplicationStatus.recommond_for_refusal);

                                break;
                          
                            case EmployerRegistrationConstants.ApplicationStatus.Pending_Approval:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmployerRegistrationConstants.ApplicationStatus.Pending_Approval &&
                                x.Constant != EmployerRegistrationConstants.ApplicationStatus.Approved &&
                                x.Constant != EmployerRegistrationConstants.ApplicationStatus.Rejected);
                                break;

                            case EmployerRegistrationConstants.ApplicationStatus.recommond_for_refusal:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmployerRegistrationConstants.ApplicationStatus.recommond_for_refusal &&
                                x.Constant != EmployerRegistrationConstants.ApplicationStatus.Approved &&
                                x.Constant != EmployerRegistrationConstants.ApplicationStatus.Rejected);
                                break;
                            case EmployerRegistrationConstants.ApplicationStatus.Rejected:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmployerRegistrationConstants.ApplicationStatus.Rejected);
                                break;
                            case EmployerRegistrationConstants.ApplicationStatus.Approved:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmployerRegistrationConstants.ApplicationStatus.Approved);
                                break;

                        }
                    }

                    cdoConfigValue lCurrentStatus = StorageService.LocalStore.GetConfigValue(EmployerRegistrationConstants.ApplicationStatus.Status_Id, astrApplicationStatus);

                    if (lCurrentStatus != null)
                    {
                        entDDLClass lDDLClass = ilistDDLClass.Where(x => x.Constant == astrApplicationStatus).FirstOrDefault();
                        if (lDDLClass == null)
                        {
                            entDDLClass iDDLClass = new entDDLClass();
                            lDDLClass.Id = lCurrentStatus.config_id;
                            lDDLClass.Constant = lCurrentStatus.config_constant;
                            lDDLClass.Description = lCurrentStatus.config_const_description;
                            ilistDDLClass.Add(iDDLClass);
                        }
                    }

                }
                return ilistDDLClass;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
                return new List<entDDLClass>();
            }
        }
    }
}
