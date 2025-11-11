using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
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
    public class blAgentRegistrationNotes : blBase
    {
        public blAgentRegistrationNotes(busAgentRegistrationNotes abusAgentRegistrationNotes) : base(abusAgentRegistrationNotes)
        {
            ibusAgentRegistrationNotes = abusAgentRegistrationNotes;
            iDLBase = new dlBase(abusAgentRegistrationNotes.idoBase);
        }

        [DataMember]
        public busAgentRegistrationNotes ibusAgentRegistrationNotes { get; private set; }

        public void CreateNewAgentRegistrationNotes(entLongStringData aentLongStringData)
        {
            try
            {
                ibusAgentRegistrationNotes.idoBase.status_value = aentLongStringData.Data1;
                ibusAgentRegistrationNotes.iDDLStatus = LoadDDLStatusBasedOnCurrentStatus(aentLongStringData.Data1);
                ibusAgentRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusAgentRegistrationNotes.idoBase.entered_date = DateTime.Now;
                ibusAgentRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusAgentRegistrationNotes.idoBase.entered_by);
                LoadAgentRegistrationNotesRejectionReason(aentLongStringData.Data);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadAgentRegistrationNotesRejectionReason(long agent_registration_id)
        {
            try
            {
                busAgentRegistrationNotes lbusAgentRegistrationNotes = dlBase.Select<busAgentRegistrationNotes>(new string[] { "AGENT_REGISTRATION_ID", "STATUS_VALUE" }, new string[] { "=", "=" }, new object[] { agent_registration_id, AgentRegistrationConstants.ApplicationStatus.recommond_for_refusal }).FirstOrDefault();
                if (lbusAgentRegistrationNotes != null)
                {
                    List<busAgentRegistrationNotesRejectionReason> lstbusAgentRegistrationNotesRejectionReason = dlBase.Select<busAgentRegistrationNotesRejectionReason>(new string[] { "AGENT_REGISTRATION_NOTES_ID" }, new string[] { "=" }, new object[] { lbusAgentRegistrationNotes.idoBase.agent_registration_notes_id });
                    if (lstbusAgentRegistrationNotesRejectionReason != null && lstbusAgentRegistrationNotesRejectionReason.Count > 0)
                    {
                        if (ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason == null)
                        {
                            ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason = new List<busAgentRegistrationNotesRejectionReason>();
                        }
                        foreach (var item in lstbusAgentRegistrationNotesRejectionReason)
                        {
                            busAgentRegistrationNotesRejectionReason lbusAgentRegistrationNotesRejectionReason = new busAgentRegistrationNotesRejectionReason();
                            lbusAgentRegistrationNotesRejectionReason.idoBase.reason_value = item.idoBase.reason_value;
                            lbusAgentRegistrationNotesRejectionReason.idoBase.reason_description = item.idoBase.reason_description;
                            lbusAgentRegistrationNotesRejectionReason.idoBase.is_checked = item.idoBase.is_checked;
                            lbusAgentRegistrationNotesRejectionReason.idoBase.other_reason = item.idoBase.other_reason;
                            ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason.Add(lbusAgentRegistrationNotesRejectionReason);
                        }
                    }
                }
                else
                {
                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(AgentRegistrationConstants.AgentRegistration.notes_rejection_reason_id);
                    if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                    {
                        if (ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason == null)
                        {
                            ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason = new List<busAgentRegistrationNotesRejectionReason>();
                        }
                        foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                        {
                            busAgentRegistrationNotesRejectionReason lbusAgentRegistrationNotesRejectionReason = new busAgentRegistrationNotesRejectionReason();
                            lbusAgentRegistrationNotesRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                            lbusAgentRegistrationNotesRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                            ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason.Add(lbusAgentRegistrationNotesRejectionReason);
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

        internal void SaveAgentRegistrationNotes()
        {
            try
            {

                ibusAgentRegistrationNotes.errorMsgList = new List<uMessage>();
                ibusAgentRegistrationNotes.infoMessge = new uMessage();

                ValidateAgentRegistrationNotesMandatoryFields();
                if (ibusAgentRegistrationNotes.errorMsgList == null ||
                ibusAgentRegistrationNotes.errorMsgList.Count == 0)
                {
                    Save();
                    if (ibusAgentRegistrationNotes.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.recommond_for_refusal || ibusAgentRegistrationNotes.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        SaveAgentRegistrationNotesRejectionReasons();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveAgentRegistrationNotesRejectionReasons()
        {
            try
            {
                if (ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason != null && ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason.Count > 0)
                {
                    string reason_in_json = JsonUtility.SerializeObject(ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason);
                    if (!string.IsNullOrEmpty(reason_in_json) && ibusAgentRegistrationNotes.idoBase.agent_registration_notes_id > 0 && ibusAgentRegistrationNotes.userInfo != null)
                    {
                        DataSet lDataSet = dlBase.SelectSP(AgentRegistrationConstants.SP.APP_SP_SaveAgentRegistrationNotesRejectionReasons,
                            new string[] { "@AGENT_REGISTRATION_NOTES_ID", "@REASON_IN_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusAgentRegistrationNotes.idoBase.agent_registration_notes_id, reason_in_json, ibusAgentRegistrationNotes.userInfo.userLoginID });
                        if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                        {
                            ibusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason = blBase.GetList<busAgentRegistrationNotesRejectionReason>(lDataSet.Tables[0]);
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

        private void ValidateAgentRegistrationNotesMandatoryFields()
        {
            try
            {
                if (ibusAgentRegistrationNotes.errorMsgList == null)
                    ibusAgentRegistrationNotes.errorMsgList = new List<uMessage>();

                if (ibusAgentRegistrationNotes.errorMsgList == null || ibusAgentRegistrationNotes.errorMsgList.Count == 0)
                {
                    if (string.IsNullOrEmpty(ibusAgentRegistrationNotes.idoBase.notes))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5742);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Notes  can not be empty";
                        ibusAgentRegistrationNotes.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusAgentRegistrationNotes.idoBase.status_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Status can not be empty";
                        ibusAgentRegistrationNotes.errorMsgList.Add(luMessage);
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

                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(AgentRegistrationConstants.ApplicationStatus.Status_Id);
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
                            case AgentRegistrationConstants.ApplicationStatus.Pending_Verification:

                                ilistDDLClass.RemoveAll(x => x.Constant != AgentRegistrationConstants.ApplicationStatus.Pending_Verification &&
                               x.Constant != AgentRegistrationConstants.ApplicationStatus.Pending_Approval &&
                               x.Constant != AgentRegistrationConstants.ApplicationStatus.recommond_for_refusal);

                                break;

                            case AgentRegistrationConstants.ApplicationStatus.Pending_Approval:
                                ilistDDLClass.RemoveAll(x => x.Constant != AgentRegistrationConstants.ApplicationStatus.Pending_Approval &&
                                x.Constant != AgentRegistrationConstants.ApplicationStatus.Approved &&
                                x.Constant != AgentRegistrationConstants.ApplicationStatus.Rejected);
                                break;

                            case AgentRegistrationConstants.ApplicationStatus.recommond_for_refusal:
                                ilistDDLClass.RemoveAll(x => x.Constant != AgentRegistrationConstants.ApplicationStatus.recommond_for_refusal &&
                                x.Constant != AgentRegistrationConstants.ApplicationStatus.Approved &&
                                x.Constant != AgentRegistrationConstants.ApplicationStatus.Rejected);
                                break;
                            case AgentRegistrationConstants.ApplicationStatus.Rejected:
                                ilistDDLClass.RemoveAll(x => x.Constant != AgentRegistrationConstants.ApplicationStatus.Rejected);
                                break;
                            case AgentRegistrationConstants.ApplicationStatus.Approved:
                                ilistDDLClass.RemoveAll(x => x.Constant != AgentRegistrationConstants.ApplicationStatus.Approved);
                                break;

                        }
                    }

                    cdoConfigValue lCurrentStatus = StorageService.LocalStore.GetConfigValue(AgentRegistrationConstants.ApplicationStatus.Status_Id, astrApplicationStatus);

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
