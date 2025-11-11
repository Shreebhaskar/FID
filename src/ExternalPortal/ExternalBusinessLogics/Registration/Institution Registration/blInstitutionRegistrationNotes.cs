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
    public class blInstitutionRegistrationNotes : blBase
    {
        public blInstitutionRegistrationNotes(busInstitutionRegistrationNotes abusInstitutionRegistrationNotes) : base(abusInstitutionRegistrationNotes)
        {
            ibusInstitutionRegistrationNotes = abusInstitutionRegistrationNotes;
            iDLBase = new dlBase(abusInstitutionRegistrationNotes.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationNotes ibusInstitutionRegistrationNotes { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void CreateNewInstitutionRegistrationNotes(entStringData astrApplicationStatus)
        {
            try
            {
                ibusInstitutionRegistrationNotes.iDDLStatus = LoadDDLStatusBasedOnCurrentStatus(astrApplicationStatus.Data);
                ibusInstitutionRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusInstitutionRegistrationNotes.idoBase.entered_date = DateTime.Now.Date;
                ibusInstitutionRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusInstitutionRegistrationNotes.idoBase.entered_by);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveInstitutionRegistrationNotes()
        {
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                ibusInstitutionRegistrationNotes.errorMsgList = new List<uMessage>();
                ibusInstitutionRegistrationNotes.infoMessge = new uMessage();

                ValidateInstitutionRegistrationNotesMandatoryFields();
                if (ibusInstitutionRegistrationNotes.errorMsgList == null ||
                ibusInstitutionRegistrationNotes.errorMsgList.Count == 0)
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
                               x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval);

                                break;

                            case InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval:
                                ilistDDLClass.RemoveAll(x => x.Constant != InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval &&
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
