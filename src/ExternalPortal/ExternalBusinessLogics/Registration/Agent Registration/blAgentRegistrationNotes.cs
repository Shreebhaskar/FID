using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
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
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void CreateNewAgentRegistrationNotes(entStringData astrApplicationStatus)
        {
            try
            {
                ibusAgentRegistrationNotes.iDDLStatus = LoadDDLStatusBasedOnCurrentStatus(astrApplicationStatus.Data);
                ibusAgentRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusAgentRegistrationNotes.idoBase.entered_date = DateTime.Now.Date;
                ibusAgentRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusAgentRegistrationNotes.idoBase.entered_by);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveAgentRegistrationNotes()
        {
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                ibusAgentRegistrationNotes.errorMsgList = new List<uMessage>();
                ibusAgentRegistrationNotes.infoMessge = new uMessage();

                ValidateAgentRegistrationNotesMandatoryFields();
                if (ibusAgentRegistrationNotes.errorMsgList == null ||
                ibusAgentRegistrationNotes.errorMsgList.Count == 0)
                {
                    Save();
                }
                DBInfo.iDBInfo.EndTransaction();

            }
            catch (Exception ex)
            {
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
                               x.Constant != AgentRegistrationConstants.ApplicationStatus.Pending_Approval);

                                break;

                            case AgentRegistrationConstants.ApplicationStatus.Pending_Approval:
                                ilistDDLClass.RemoveAll(x => x.Constant != AgentRegistrationConstants.ApplicationStatus.Pending_Approval &&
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
