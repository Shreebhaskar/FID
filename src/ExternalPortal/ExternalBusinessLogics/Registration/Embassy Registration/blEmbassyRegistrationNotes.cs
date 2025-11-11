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
    public class blEmbassyRegistrationNotes : blBase
    {
        public blEmbassyRegistrationNotes(busEmbassyRegistrationNotes abusEmbassyRegistrationNotes) : base(abusEmbassyRegistrationNotes)
        {
            ibusEmbassyRegistrationNotes = abusEmbassyRegistrationNotes;
            iDLBase = new dlBase(abusEmbassyRegistrationNotes.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationNotes ibusEmbassyRegistrationNotes { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void CreateNewEmbassyRegistrationNotes(entStringData astrApplicationStatus)
        {
            try
            {
                ibusEmbassyRegistrationNotes.iDDLStatus = LoadDDLStatusBasedOnCurrentStatus(astrApplicationStatus.Data);
                ibusEmbassyRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusEmbassyRegistrationNotes.idoBase.entered_date = DateTime.Now.Date;
                ibusEmbassyRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmbassyRegistrationNotes.idoBase.entered_by);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveEmbassyRegistrationNotes()
        {
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                ibusEmbassyRegistrationNotes.errorMsgList = new List<uMessage>();
                ibusEmbassyRegistrationNotes.infoMessge = new uMessage();

                ValidateEmbassyRegistrationNotesMandatoryFields();
                if (ibusEmbassyRegistrationNotes.errorMsgList == null ||
                ibusEmbassyRegistrationNotes.errorMsgList.Count == 0)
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
                               x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval);

                                break;

                            case EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval &&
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
