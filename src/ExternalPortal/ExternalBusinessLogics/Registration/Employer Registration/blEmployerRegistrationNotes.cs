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
    public class blEmployerRegistrationNotes : blBase
    {
        public blEmployerRegistrationNotes(busEmployerRegistrationNotes abusEmployerRegistrationNotes) : base(abusEmployerRegistrationNotes)
        {
            ibusEmployerRegistrationNotes = abusEmployerRegistrationNotes;
            iDLBase = new dlBase(abusEmployerRegistrationNotes.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationNotes ibusEmployerRegistrationNotes { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void CreateNewEmployerRegistrationNotes(entStringData astrApplicationStatus)
        {
            try
            {
                ibusEmployerRegistrationNotes.iDDLStatus = LoadDDLStatusBasedOnCurrentStatus(astrApplicationStatus.Data);
                ibusEmployerRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusEmployerRegistrationNotes.idoBase.entered_date = DateTime.Now.Date;
                ibusEmployerRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmployerRegistrationNotes.idoBase.entered_by);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveEmployerRegistrationNotes()
        {
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                ibusEmployerRegistrationNotes.errorMsgList = new List<uMessage>();
                ibusEmployerRegistrationNotes.infoMessge = new uMessage();

                ValidateEmployerRegistrationNotesMandatoryFields();
                if (ibusEmployerRegistrationNotes.errorMsgList == null ||
                ibusEmployerRegistrationNotes.errorMsgList.Count == 0)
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
                               x.Constant != EmployerRegistrationConstants.ApplicationStatus.Pending_Approval);

                                break;
                          
                            case EmployerRegistrationConstants.ApplicationStatus.Pending_Approval:
                                ilistDDLClass.RemoveAll(x => x.Constant != EmployerRegistrationConstants.ApplicationStatus.Pending_Approval &&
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
