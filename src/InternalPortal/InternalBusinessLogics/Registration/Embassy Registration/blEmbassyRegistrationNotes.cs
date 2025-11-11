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
    public class blEmbassyRegistrationNotes : blBase
    {
        public blEmbassyRegistrationNotes(busEmbassyRegistrationNotes abusEmbassyRegistrationNotes) : base(abusEmbassyRegistrationNotes)
        {
            ibusEmbassyRegistrationNotes = abusEmbassyRegistrationNotes;
            iDLBase = new dlBase(abusEmbassyRegistrationNotes.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationNotes ibusEmbassyRegistrationNotes { get; private set; }

        public void CreateNewEmbassyRegistrationNotes(entLongStringData astrApplicationStatus)
        {
            try
            {
                ibusEmbassyRegistrationNotes.idoBase.status_value = astrApplicationStatus.Data1;
                ibusEmbassyRegistrationNotes.iDDLStatus = LoadDDLStatusBasedOnCurrentStatus(astrApplicationStatus.Data1);
                ibusEmbassyRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusEmbassyRegistrationNotes.idoBase.entered_date = DateTime.Now;
                ibusEmbassyRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmbassyRegistrationNotes.idoBase.entered_by);
                LoadEmbassyRegistrationNotesRejectionReason(astrApplicationStatus.Data);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void LoadEmbassyRegistrationNotesRejectionReason(long embassy_registration_id)
        {
            try
            {
                busEmbassyRegistrationNotes lbusEmbassyRegistrationNotes = dlBase.Select<busEmbassyRegistrationNotes>(new string[] { "EMBASSY_REGISTRATION_ID", "STATUS_VALUE" }, new string[] { "=", "=" }, new object[] { embassy_registration_id, EmbassyRegistrationConstants.ApplicationStatus.recommond_for_refusal }).FirstOrDefault();
                if (lbusEmbassyRegistrationNotes != null)
                {
                    List<busEmbassyRegistrationNotesRejectionReason> lstbusEmbassyRegistrationNotesRejectionReason = dlBase.Select<busEmbassyRegistrationNotesRejectionReason>(new string[] { "EMBASSY_REGISTRATION_NOTES_ID" }, new string[] { "=" }, new object[] { lbusEmbassyRegistrationNotes.idoBase.embassy_registration_notes_id });
                    if (lstbusEmbassyRegistrationNotesRejectionReason != null && lstbusEmbassyRegistrationNotesRejectionReason.Count > 0)
                    {
                        if (ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason == null)
                        {
                            ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason = new List<busEmbassyRegistrationNotesRejectionReason>();
                        }
                        foreach (var item in lstbusEmbassyRegistrationNotesRejectionReason)
                        {
                            busEmbassyRegistrationNotesRejectionReason lbusEmbassyRegistrationNotesRejectionReason = new busEmbassyRegistrationNotesRejectionReason();
                            lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_value = item.idoBase.reason_value;
                            lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_description = item.idoBase.reason_description;
                            lbusEmbassyRegistrationNotesRejectionReason.idoBase.is_checked = item.idoBase.is_checked;
                            lbusEmbassyRegistrationNotesRejectionReason.idoBase.other_reason = item.idoBase.other_reason;
                            ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason.Add(lbusEmbassyRegistrationNotesRejectionReason);
                        }
                    }
                }
                else
                {
                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmbassyRegistrationConstants.EmbassyRegistration.notes_rejection_reason_id);
                    if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                    {
                        if (ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason == null)
                        {
                            ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason = new List<busEmbassyRegistrationNotesRejectionReason>();
                        }
                        foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                        {
                            busEmbassyRegistrationNotesRejectionReason lbusEmbassyRegistrationNotesRejectionReason = new busEmbassyRegistrationNotesRejectionReason();
                            lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                            lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                            ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason.Add(lbusEmbassyRegistrationNotesRejectionReason);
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

        internal void SaveEmbassyRegistrationNotes()
        {
            try
            {

                ibusEmbassyRegistrationNotes.errorMsgList = new List<uMessage>();
                ibusEmbassyRegistrationNotes.infoMessge = new uMessage();

                ValidateEmbassyRegistrationNotesMandatoryFields();
                if (ibusEmbassyRegistrationNotes.errorMsgList == null ||
                ibusEmbassyRegistrationNotes.errorMsgList.Count == 0)
                {
                    Save();
                    if (ibusEmbassyRegistrationNotes.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.recommond_for_refusal || ibusEmbassyRegistrationNotes.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        SaveEmbassyRegistrationNotesRejectionReasons();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveEmbassyRegistrationNotesRejectionReasons()
        {
            try
            {
                if (ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason != null && ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason.Count > 0)
                {
                    string reason_in_json = JsonUtility.SerializeObject(ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason);
                    if (!string.IsNullOrEmpty(reason_in_json) && ibusEmbassyRegistrationNotes.idoBase.embassy_registration_notes_id > 0 && ibusEmbassyRegistrationNotes.userInfo != null)
                    {
                        DataSet lDataSet = dlBase.SelectSP(EmbassyRegistrationConstants.SP.APP_SP_SaveEmbassyRegistrationNotesRejectionReasons,
                            new string[] { "@EMBASSY_REGISTRATION_NOTES_ID", "@REASON_IN_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusEmbassyRegistrationNotes.idoBase.embassy_registration_notes_id, reason_in_json, ibusEmbassyRegistrationNotes.userInfo.userLoginID });
                        if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                        {
                            ibusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason = blBase.GetList<busEmbassyRegistrationNotesRejectionReason>(lDataSet.Tables[0]);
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

        private void ValidateEmbassyRegistrationNotesMandatoryFields()
        {
            try
            {
                if (ibusEmbassyRegistrationNotes.errorMsgList == null)
                    ibusEmbassyRegistrationNotes.errorMsgList = new List<uMessage>();

                if (ibusEmbassyRegistrationNotes.errorMsgList == null || ibusEmbassyRegistrationNotes.errorMsgList.Count == 0)
                {
                    if (string.IsNullOrEmpty(ibusEmbassyRegistrationNotes.idoBase.notes))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5742);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Notes  can not be empty";
                        ibusEmbassyRegistrationNotes.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusEmbassyRegistrationNotes.idoBase.status_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Status can not be empty";
                        ibusEmbassyRegistrationNotes.errorMsgList.Add(luMessage);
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

                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmbassyRegistrationConstants.ApplicationStatus.Status_Id);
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
                            case EmbassyRegistrationConstants.ApplicationStatus.Pending_Verification:

                                ilistDDLClass.RemoveAll(x => x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Pending_Verification &&
                               x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval &&
                               x.Constant != EmbassyRegistrationConstants.ApplicationStatus.recommond_for_refusal);

                                break;
                          
                            case EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval &&
                                x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Approved &&
                                x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Rejected);
                                break;

                            case EmbassyRegistrationConstants.ApplicationStatus.recommond_for_refusal:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmbassyRegistrationConstants.ApplicationStatus.recommond_for_refusal &&
                                x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Approved &&
                                x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Rejected);
                                break;
                            case EmbassyRegistrationConstants.ApplicationStatus.Rejected:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Rejected);
                                break;
                            case EmbassyRegistrationConstants.ApplicationStatus.Approved:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Approved);
                                break;

                        }
                    }

                    cdoConfigValue lCurrentStatus = StorageService.LocalStore.GetConfigValue(EmbassyRegistrationConstants.ApplicationStatus.Status_Id, astrApplicationStatus);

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
