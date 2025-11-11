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
    public class blInstitutionRegistrationNotes : blBase
    {
        public blInstitutionRegistrationNotes(busInstitutionRegistrationNotes abusInstitutionRegistrationNotes) : base(abusInstitutionRegistrationNotes)
        {
            ibusInstitutionRegistrationNotes = abusInstitutionRegistrationNotes;
            iDLBase = new dlBase(abusInstitutionRegistrationNotes.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationNotes ibusInstitutionRegistrationNotes { get; private set; }

        public void CreateNewInstitutionRegistrationNotes(entLongStringData astrApplicationStatus)
        {
            try
            {
                ibusInstitutionRegistrationNotes.idoBase.status_value = astrApplicationStatus.Data1;
                ibusInstitutionRegistrationNotes.iDDLStatus = LoadDDLStatusBasedOnCurrentStatus(astrApplicationStatus.Data1);
                ibusInstitutionRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusInstitutionRegistrationNotes.idoBase.entered_date = DateTime.Now;
                ibusInstitutionRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusInstitutionRegistrationNotes.idoBase.entered_by);
                LoadInstitutionRegistrationNotesRejectionReason(astrApplicationStatus.Data);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void LoadInstitutionRegistrationNotesRejectionReason(long institution_registration_id)
        {
            try
            {
                busInstitutionRegistrationNotes lbusInstitutionRegistrationNotes = dlBase.Select<busInstitutionRegistrationNotes>(new string[] { "INSTITUTION_REGISTRATION_ID", "STATUS_VALUE" }, new string[] { "=", "=" }, new object[] { institution_registration_id, InstitutionRegistrationConstants.ApplicationStatus.recommond_for_refusal }).FirstOrDefault();
                if (lbusInstitutionRegistrationNotes != null)
                {
                    List<busInstitutionRegistrationNotesRejectionReason> lstbusInstitutionRegistrationNotesRejectionReason = dlBase.Select<busInstitutionRegistrationNotesRejectionReason>(new string[] { "INSTITUTION_REGISTRATION_NOTES_ID" }, new string[] { "=" }, new object[] { lbusInstitutionRegistrationNotes.idoBase.institution_registration_notes_id });
                    if (lstbusInstitutionRegistrationNotesRejectionReason != null && lstbusInstitutionRegistrationNotesRejectionReason.Count > 0)
                    {
                        if (ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason == null)
                        {
                            ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason = new List<busInstitutionRegistrationNotesRejectionReason>();
                        }
                        foreach (var item in lstbusInstitutionRegistrationNotesRejectionReason)
                        {
                            busInstitutionRegistrationNotesRejectionReason lbusInstitutionRegistrationNotesRejectionReason = new busInstitutionRegistrationNotesRejectionReason();
                            lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_value = item.idoBase.reason_value;
                            lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_description = item.idoBase.reason_description;
                            lbusInstitutionRegistrationNotesRejectionReason.idoBase.is_checked = item.idoBase.is_checked;
                            lbusInstitutionRegistrationNotesRejectionReason.idoBase.other_reason = item.idoBase.other_reason;
                            ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason.Add(lbusInstitutionRegistrationNotesRejectionReason);
                        }
                    }
                }
                else
                {
                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(InstitutionRegistrationConstants.InstitutionRegistration.notes_rejection_reason_id);
                    if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                    {
                        if (ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason == null)
                        {
                            ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason = new List<busInstitutionRegistrationNotesRejectionReason>();
                        }
                        foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                        {
                            busInstitutionRegistrationNotesRejectionReason lbusInstitutionRegistrationNotesRejectionReason = new busInstitutionRegistrationNotesRejectionReason();
                            lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                            lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                            ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason.Add(lbusInstitutionRegistrationNotesRejectionReason);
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

        internal void SaveInstitutionRegistrationNotes()
        {
            try
            {

                ibusInstitutionRegistrationNotes.errorMsgList = new List<uMessage>();
                ibusInstitutionRegistrationNotes.infoMessge = new uMessage();

                ValidateInstitutionRegistrationNotesMandatoryFields();
                if (ibusInstitutionRegistrationNotes.errorMsgList == null ||
                ibusInstitutionRegistrationNotes.errorMsgList.Count == 0)
                {
                    Save();
                    if (ibusInstitutionRegistrationNotes.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.recommond_for_refusal || ibusInstitutionRegistrationNotes.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        SaveInstitutionRegistrationNotesRejectionReasons();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveInstitutionRegistrationNotesRejectionReasons()
        {
            try
            {
                if (ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason != null && ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason.Count > 0)
                {
                    string reason_in_json = JsonUtility.SerializeObject(ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason);
                    if (!string.IsNullOrEmpty(reason_in_json) && ibusInstitutionRegistrationNotes.idoBase.institution_registration_notes_id > 0 && ibusInstitutionRegistrationNotes.userInfo != null)
                    {
                        DataSet lDataSet = dlBase.SelectSP(InstitutionRegistrationConstants.SP.APP_SP_SaveInstitutionRegistrationNotesRejectionReasons,
                            new string[] { "@INSTITUTION_REGISTRATION_NOTES_ID", "@REASON_IN_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusInstitutionRegistrationNotes.idoBase.institution_registration_notes_id, reason_in_json, ibusInstitutionRegistrationNotes.userInfo.userLoginID });
                        if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                        {
                            ibusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason = blBase.GetList<busInstitutionRegistrationNotesRejectionReason>(lDataSet.Tables[0]);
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

        private void ValidateInstitutionRegistrationNotesMandatoryFields()
        {
            try
            {
                if (ibusInstitutionRegistrationNotes.errorMsgList == null)
                    ibusInstitutionRegistrationNotes.errorMsgList = new List<uMessage>();

                if (ibusInstitutionRegistrationNotes.errorMsgList == null || ibusInstitutionRegistrationNotes.errorMsgList.Count == 0)
                {
                    if (string.IsNullOrEmpty(ibusInstitutionRegistrationNotes.idoBase.notes))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5742);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Notes  can not be empty";
                        ibusInstitutionRegistrationNotes.errorMsgList.Add(luMessage);
                        //AddError(6001);
                    }
                    if (string.IsNullOrEmpty(ibusInstitutionRegistrationNotes.idoBase.status_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5743);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Status can not be empty";
                        ibusInstitutionRegistrationNotes.errorMsgList.Add(luMessage);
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

                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(InstitutionRegistrationConstants.ApplicationStatus.Status_Id);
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
                            case InstitutionRegistrationConstants.ApplicationStatus.Pending_Verification:

                                ilistDDLClass.RemoveAll(x => x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Pending_Verification &&
                               x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval &&
                               x.Constant != InstitutionRegistrationConstants.ApplicationStatus.recommond_for_refusal);

                                break;
                          
                            case InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval:
                                ilistDDLClass.RemoveAll(x => x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval &&
                                x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Approved &&
                                x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Rejected);
                                break;

                            case InstitutionRegistrationConstants.ApplicationStatus.recommond_for_refusal:
                                ilistDDLClass.RemoveAll(x => x.Constant != InstitutionRegistrationConstants.ApplicationStatus.recommond_for_refusal &&
                                x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Approved &&
                                x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Rejected);
                                break;
                            case InstitutionRegistrationConstants.ApplicationStatus.Rejected:
                                ilistDDLClass.RemoveAll(x => x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Rejected);
                                break;
                            case InstitutionRegistrationConstants.ApplicationStatus.Approved:
                                ilistDDLClass.RemoveAll(x => x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Approved);
                                break;

                        }
                    }

                    cdoConfigValue lCurrentStatus = StorageService.LocalStore.GetConfigValue(InstitutionRegistrationConstants.ApplicationStatus.Status_Id, astrApplicationStatus);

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
