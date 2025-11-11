using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DMSRestAPIIntegration;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.BusinessLogic;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInstitutionRegistration : blBase
    {
        public blInstitutionRegistration(busInstitutionRegistration abusInstitutionRegistration) : base(abusInstitutionRegistration)
        {
            ibusInstitutionRegistration = abusInstitutionRegistration;
            iDLBase = new dlBase(abusInstitutionRegistration.idoBase);
        }

        public string iPreviousStatusValue = string.Empty;

        [DataMember]
        public busInstitutionRegistration ibusInstitutionRegistration { get; private set; }

        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusInstitutionRegistration.idoBase.iOldColumnValues != null && ibusInstitutionRegistration.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousStatusValue = ibusInstitutionRegistration.idoBase.iOldColumnValues["STATUS_VALUE"].ToString();
            }
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return ibusInstitutionRegistration;
        }


        public override busBase AfterSave()
        {
            try
            {
                if (ibusInstitutionRegistration.idoBase.work_flow_id > 0)
                {
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                    lbusWorkflowParams.workflow_id = ibusInstitutionRegistration.idoBase.work_flow_id;
                    blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                    if (ibusInstitutionRegistration.ibusWorkflow == null)
                        ibusInstitutionRegistration.ibusWorkflow = new busWorkflow();

                    if (ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                        ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                    ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
                }

                IsAssigedToCurrentOfficer();
                if (DBInfo.iDBInfo.iUserInfo == null)
                    DBInfo.iDBInfo.iUserInfo = ibusInstitutionRegistration.userInfo;
                ibusInstitutionRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (iPreviousStatusValue != ibusInstitutionRegistration.idoBase.status_value)
                {
                    UpdateStatusHistory();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return base.AfterSave();
        }

        private void IsAssigedToCurrentOfficer()
        {
            try
            {
                if (ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = new busInstitutionRegistrationAssignedOfficerHistory();
                    if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory == null || ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Count == 0)
                    {
                        lbusInstitutionRegistrationAssignedOfficerHistory =
                         dlBase.Select<busInstitutionRegistrationAssignedOfficerHistory>(new string[] { "INSTITUTION_REGISTRATION_ID" },
                         new string[] { "=" },
                         new object[] { ibusInstitutionRegistration.idoBase.institution_registration_id }).OrderByDescending(x => x.idoBase.institution_registration_assigned_officer_history_id).FirstOrDefault();
                    }
                    else if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Count > 0)
                    {
                        lbusInstitutionRegistrationAssignedOfficerHistory = ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.institution_registration_assigned_officer_history_id).FirstOrDefault();
                    }


                    //if (ibusInstitutionRegistration.userInfo == null)
                    //{
                    //    ibusInstitutionRegistration.userInfo = new Galaxy.Common.UserInfo();
                    //    ApplicationWrapper.SetUserInfo();
                    //}

                    //ShowSelfAssingedAndReAssinged(lbusInstitutionRegistrationAssignedOfficerHistory);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void UpdateStatusHistory()
        {
            try
            {
                busInstitutionRegistrationStatusHistory lbusInstitutionRegistrationStatusHistory = new busInstitutionRegistrationStatusHistory();
                lbusInstitutionRegistrationStatusHistory.userInfo = ibusInstitutionRegistration.userInfo;
                lbusInstitutionRegistrationStatusHistory.idoBase.institution_registration_id = ibusInstitutionRegistration.idoBase.institution_registration_id;
                lbusInstitutionRegistrationStatusHistory.idoBase.status_id = ibusInstitutionRegistration.idoBase.status_id;
                lbusInstitutionRegistrationStatusHistory.idoBase.status_value = ibusInstitutionRegistration.idoBase.status_value;
                lbusInstitutionRegistrationStatusHistory.idoBase.changed_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                lbusInstitutionRegistrationStatusHistory.idoBase.changed_date = ibusInstitutionRegistration.idoBase.modified_date;
                lbusInstitutionRegistrationStatusHistory.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);
                blInstitutionRegistrationStatusHistory lblInstitutionRegistrationStatusHistory = new blInstitutionRegistrationStatusHistory(lbusInstitutionRegistrationStatusHistory);
                lblInstitutionRegistrationStatusHistory.SaveStatusHistory();

                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory == null)
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory = new List<busInstitutionRegistrationStatusHistory>();

                ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.Add(lbusInstitutionRegistrationStatusHistory);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void UpdateStatusHistoryIfRecordModified()
        {
            try
            {
                bool iblnPreviouslyEditedUser = false;

                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.idoBase != null &&
                    ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory != null &&
                        ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.Count > 0)
                    {
                        busInstitutionRegistrationStatusHistory lbusInstitutionRegistrationStatusHistory =
                           ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.OrderByDescending(date => date.idoBase.created_date).FirstOrDefault();
                        if (lbusInstitutionRegistrationStatusHistory != null && lbusInstitutionRegistrationStatusHistory.idoBase != null)
                        {
                            if (lbusInstitutionRegistrationStatusHistory.idoBase.created_by ==
                                DBInfo.iDBInfo.iUserInfo.userLoginID)
                            {
                                iblnPreviouslyEditedUser = true;
                            }
                        }
                    }

                    if (!iblnPreviouslyEditedUser)
                    {
                        UpdateStatusHistory();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void LoadInstitutionRegistrationWithAllChilds()
        {
            try
            {

                if (ibusInstitutionRegistration.errorMsgList == null)
                    ibusInstitutionRegistration.errorMsgList = new List<uMessage>();

                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.idoBase != null &&
                    ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    Open();
                    LoadInstitutionRegistrationChildDetails();
                    LoadWorkflowandStep();
                    CalculateApplicationElapsedDays();

                }
                else
                {
                    uMessage luMessage = new uMessage();
                    //luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5701);
                    luMessage.errorMsgType = messageType.Error;
                    luMessage.errorMsg = "Institution Registration Id can not be empty";
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void CalculateApplicationElapsedDays()
        {
            try
            {
                if (ibusInstitutionRegistration.idoBase.status_value != InstitutionRegistrationConstants.ApplicationStatus.Approved)
                {
                    long obj = ((long)(DateTime.Now - ibusInstitutionRegistration.idoBase.created_date).TotalDays);
                    //8 Elappsed day configured
                    long ElapsedDay = 8 - obj;
                    ibusInstitutionRegistration.idoBase.str_expiry_comment = string.Format("{0} Days Elapsed", ElapsedDay);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void LoadWorkflowandStep()
        {
            try
            {
                busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                lbusWorkflowParams.workflow_id = ibusInstitutionRegistration.idoBase.work_flow_id;
                blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                if (ibusInstitutionRegistration.ibusWorkflow == null)
                    ibusInstitutionRegistration.ibusWorkflow = new busWorkflow();

                if (ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                    ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        internal void LoadInstitutionRegistrationChildDetails()
        {
            try
            {
                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.idoBase != null && ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_GetAllInstitutionRegistrationApplicationChild", new string[] { "@Institution_Registration_Id" },
                        new object[] { ibusInstitutionRegistration.idoBase.institution_registration_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory = blBase.GetList<busInstitutionRegistrationStatusHistory>(ldtset.Tables[0]).ToList();
                            if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.Count > 0)
                            {
                                for (int i = 0; i < ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.Count; i++)
                                {
                                    DataRow row = ldtset.Tables[0].Rows[i];
                                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory[i].idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory[i].idoBase.changed_by);
                                }
                            }
                        }

                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts = blBase.GetList<busInstitutionRegistrationContacts>(ldtset.Tables[1]).ToList();

                            foreach (busInstitutionRegistrationContacts lbusInstitutionRegistrationContacts in ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts)
                            {
                                lbusInstitutionRegistrationContacts.ientAddress = LoadAddress(lbusInstitutionRegistrationContacts.idoBase.contact_address_id);
                            }

                            if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts.Count == 1)
                            {
                                ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact = ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts[0];
                            }
                        }

                        if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                        {
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes = blBase.GetList<busInstitutionRegistrationNotes>(ldtset.Tables[2]).ToList();
                            if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.Count > 0)
                            {
                                for (int i = 0; i < ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.Count; i++)
                                {
                                    DataRow row = ldtset.Tables[2].Rows[i];
                                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes[i].idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes[i].idoBase.entered_by);
                                }
                            }
                        }

                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory = blBase.GetList<busInstitutionRegistrationAssignedOfficerHistory>(ldtset.Tables[3]).ToList();
                            foreach (busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory in ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory)
                            {
                                lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by);
                                lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                            }
                        }
                        if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                        {
                            List<busInstitutionRegistrationDocument> lstbusInstitutionRegistrationDocument = new List<busInstitutionRegistrationDocument>();
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument = new List<busInstitutionRegistrationDocument>();

                            lstbusInstitutionRegistrationDocument = blBase.GetList<busInstitutionRegistrationDocument>(ldtset.Tables[4]).ToList();

                            if (lstbusInstitutionRegistrationDocument != null && lstbusInstitutionRegistrationDocument.Count > 0)
                            {

                                foreach (busInstitutionRegistrationDocument doc in lstbusInstitutionRegistrationDocument)
                                {
                                    blInstitutionRegistrationDocument lblInstitutionRegistrationDocument = new blInstitutionRegistrationDocument(doc);
                                    lblInstitutionRegistrationDocument.LoadInstitutionRegDocumentFile();
                                    CalculateDocumentExpiryDays(doc);
                                }



                                ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument.AddRange(lstbusInstitutionRegistrationDocument);
                            }
                        }
                        if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        {
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory = blBase.GetList<busInstitutionRegistrationEmailHistory>(ldtset.Tables[5]).ToList();
                        }

                        if (ibusInstitutionRegistration.idoBase.address_id > 0)
                        {
                            ibusInstitutionRegistration.ientAddress = LoadAddress(ibusInstitutionRegistration.idoBase.address_id);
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


        private void CalculateDocumentExpiryDays(busInstitutionRegistrationDocument abusInstitutionRegistrationDocument)
        {
            try
            {
                if (abusInstitutionRegistrationDocument?.idoBase?.expiry_date != null)
                {
                    long obj = ((long)(abusInstitutionRegistrationDocument.idoBase.expiry_date.Value - ibusInstitutionRegistration.idoBase.created_date).TotalDays);
                    long expired = ((long)(abusInstitutionRegistrationDocument.idoBase.expiry_date.Value - DateTime.Now.Date).TotalDays);

                    if (obj != null && obj > 0)
                    {
                        abusInstitutionRegistrationDocument.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", obj);
                    }
                    if (expired != null && expired < 0)
                    {
                        abusInstitutionRegistrationDocument.idoBase.str_expiry_comment = string.Format("Expired");
                    }
                }

            }
            catch (Exception ex)
            {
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
                    PortalRegistrationLogic lInstitutionRegistrationLogic = new PortalRegistrationLogic();
                    lentAddress = lInstitutionRegistrationLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveInstitutionRegistration()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveInstitutionRegistrationAssignedOfficerManualAssign(busInstitutionRegistrationAssignedOfficerHistory abusInstitutionRegistrationAssignedOfficerHistory)
        {
            try
            {
                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.idoBase != null &&
              abusInstitutionRegistrationAssignedOfficerHistory != null &&
              abusInstitutionRegistrationAssignedOfficerHistory.idoBase != null &&
              !string.IsNullOrEmpty(abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to))
                {
                    ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
                    ibusInstitutionRegistration.infoMessge = new uMessage();
                    try
                    {
                        bool iblnIsSameAssignedOfficer = IsCurrentlyAssignedUser(abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                        if (!iblnIsSameAssignedOfficer)
                        {
                            busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                            busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                            blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);
                            lbusWorkflowParams.assign_to_user_login_id = abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to;
                            lbusWorkflowParams.workflow_id = ibusInstitutionRegistration.idoBase.work_flow_id;
                            lbusWorkflowParams.workflow_step_id = ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                            lbusWorkflowElementStep = lblWorkflowElementStep.AssignWorkflowstepToUser(lbusWorkflowParams);

                            //lbusWorkflowElementStep = new srvMasterServiceUtility().AssignWorkflowstepToUser(lbusWorkflowParams);
                            InsertInstitutionRegistrationAssignOfficer(lbusWorkflowElementStep);

                            //busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                            //entUser lbusUser = AdminWrapper.GetUserByUserLoginId(abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                            ////SendMailNotification(lbusUser);
                            //ibusInstitutionRegistration.infoMessge = abusInstitutionRegistrationAssignedOfficerHistory.infoMessge;
                            IsAssigedToCurrentOfficer();

                        }
                        else
                        {
                            // "The Institution Registration was Already assigned to the selected user."
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                            luMessage.errorMsgType = messageType.Error;
                            luMessage.errorMsg = "The Institution Registration was Already assigned to the selected user.";
                            ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                            // Error
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveInstitutionRegistrationAssignedOfficerSelfAssign(busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory)
        {
            ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
            ibusInstitutionRegistration.infoMessge = new uMessage();
            try
            {
                entUser lentUser = AdminWrapper.GetUserByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);
                if (lentUser != null && lentUser.UserSerialId > 0)
                {
                    bool IsSameUser = IsCurrentlyAssignedUser(DBInfo.iDBInfo.iUserInfo.userLoginID);
                    if (!IsSameUser)
                    {
                        busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                        busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                        blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);
                        lbusWorkflowParams.workflow_id = ibusInstitutionRegistration.idoBase.work_flow_id;
                        lbusWorkflowParams.workflow_step_id = ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                        lbusWorkflowElementStep = lblWorkflowElementStep.SelfAssignWorkflowStep(lbusWorkflowParams);
                        InsertInstitutionRegistrationAssignOfficer(lbusWorkflowElementStep);
                        IsAssigedToCurrentOfficer();
                        //if (IsValidAssignedUser(lentUser.UserSerialId))
                        //{
                        //    validationplanstatusflowwithloggeduserforselfassign(ibusInstitutionRegistration.idoBase.status_value);

                        //    if (ibusInstitutionRegistration.errorMsgList == null || ibusInstitutionRegistration.errorMsgList.Count == 0)
                        //    {
                        //        InsertInstitutionRegistrationAssignOfficer(lentUser.UserLoginId);
                        //        entUser lbusUser = AdminWrapper.GetUserByUserLoginId(lentUser.UserLoginId);
                        //        SendMailNotification(lbusUser);

                        //    }
                        //}
                    }
                    else
                    {
                        // "The Institution Registration was Already assigned to the selected user."
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "The Institution Registration was Already assigned to the selected user.";
                        ibusInstitutionRegistration.errorMsgList.Add(luMessage);

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private bool IsCurrentlyAssignedUser(string aCurrentUser)
        {
            bool IsSameUser = false;
            try
            {
                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory != null &&
                                     ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Count > 0)
                {
                    busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                    if (lbusInstitutionRegistrationAssignedOfficerHistory != null &&
                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase != null && lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to != null)
                    {
                        entUser lcdoLastAsgndUser = AdminWrapper.GetUserByUserLoginId(lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                        if (lcdoLastAsgndUser != null && !string.IsNullOrEmpty(lcdoLastAsgndUser.UserLoginId))
                        {
                            if (string.Equals(lcdoLastAsgndUser.UserLoginId, aCurrentUser))
                            {
                                IsSameUser = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                IsSameUser = false;
            }
            return IsSameUser;
        }

        private busInstitutionRegistrationAssignedOfficerHistory GetCurrentAssignedOfficer()
        {
            try
            {
                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Count > 0)
                {
                    return ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.created_date).FirstOrDefault();
                }
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region Internal
        public void SaveInstitutionRegistrationNotes(busInstitutionRegistrationNotes abusInstitutionRegistrationNotes)
        {
            bool IsValid = true;
            ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
            abusInstitutionRegistrationNotes.errorMsgList = new List<uMessage>();
            ibusInstitutionRegistration.infoMessge = new uMessage();
            try
            {
                abusInstitutionRegistrationNotes.idoBase.institution_registration_id = ibusInstitutionRegistration.idoBase.institution_registration_id;
                abusInstitutionRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                abusInstitutionRegistrationNotes.idoBase.entered_date = DateTime.Now;

                if (abusInstitutionRegistrationNotes.idoBase.status_value != ibusInstitutionRegistration.idoBase.status_value)
                {
                    validationInstitutionRegistrationstatusflow(abusInstitutionRegistrationNotes.idoBase.status_value);
                    validationInstitutionRegistrationstatusflowwithloggeduser(abusInstitutionRegistrationNotes.idoBase.status_value);
                    UpdateInstitutionRegistrationApplicationStatus(abusInstitutionRegistrationNotes);
                    if (ibusInstitutionRegistration.errorMsgList == null || ibusInstitutionRegistration.errorMsgList.Count == 0)
                    {
                        ibusInstitutionRegistration.idoBase.status_value = abusInstitutionRegistrationNotes.idoBase.status_value;
                        blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(ibusInstitutionRegistration);
                        lblInstitutionRegistration.SaveInstitutionRegistration();
                        //AssignAndSendMailNotification();
                        //IsAssigedToCurrentOfficer();
                        busWorkflowElementStepInformation lbusWorkflowElementStepInformation = CompleteWorkflowElementStep();
                        InsertInstitutionRegistrationAssignOfficer(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep);
                        InsertInstitutionRegistrationEmailHistory(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep.ilstbusWorkflowElementStepEmailHistory.LastOrDefault());
                    }
                }
                blInstitutionRegistrationNotes lblInstitutionRegistrationNotes = new blInstitutionRegistrationNotes(abusInstitutionRegistrationNotes);
                lblInstitutionRegistrationNotes.SaveInstitutionRegistrationNotes();

                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes == null)
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes = new List<busInstitutionRegistrationNotes>();
                ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.Add(abusInstitutionRegistrationNotes);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void validationInstitutionRegistrationstatusflow(string movestatus)
        {
            try
            {
                if (movestatus != null)
                {
                    //“InstitutionRegistration Status can only be moved to "Pending Approval" or cancelled from "Pending Verification.”
                    if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Pending_Verification
                      && (movestatus != InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5741);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "InstitutionRegistration Status can only be moved to Pending Approval or cancelled from Pending Verification.";
                        ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                    }

                    //“InstitutionRegistration Status can only be moved to "Approved " or Rejected from "Pending Approval.”
                    else if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval
                      && (movestatus != InstitutionRegistrationConstants.ApplicationStatus.Approved
                            && movestatus != InstitutionRegistrationConstants.ApplicationStatus.Rejected
                            ))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "InstitutionRegistration Status can only be moved to Approved  or Rejected from Pending Approval.";
                        ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                    }
                    //“InstitutionRegistration Status cannot be changed from Approved.”
                    else if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Approved
                      && movestatus != InstitutionRegistrationConstants.ApplicationStatus.Approved)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "InstitutionRegistration Status can only be moved to Approved  or Rejected from Pending Approval.";

                        ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                    }

                    //“InstitutionRegistration Status cannot be changed from Rejected.”
                    else if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Rejected
                      && movestatus != InstitutionRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "InstitutionRegistration Status cannot be changed from Rejected.";

                        ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void validationInstitutionRegistrationstatusflowwithloggeduser(string movestatus)
        {
            try
            {
                entUser lentUser = new entUser();
                lentUser = AdminWrapper.GetUserByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);

                lentUser = AdminWrapper.GetUserByUserSerialId(lentUser.UserSerialId);

                if (lentUser != null)
                {
                    if (ibusInstitutionRegistration.idoBase.iOldColumnValues != null &&
               ibusInstitutionRegistration.idoBase.iOldColumnValues.Count > 0)
                    {
                        iPreviousStatusValue = Convert.ToString(ApplicationWrapper.GetOldColumnValue(ibusInstitutionRegistration.idoBase.iOldColumnValues["STATUS_VALUE"]));

                        if (iPreviousStatusValue != null && ibusInstitutionRegistration.userInfo != null)
                        {
                            entUserGroup lentUserGroup = new entUserGroup();

                            if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Pending_Verification)
                            {
                                lentUserGroup = GetUsergroupfromGroupList(lentUser, InstitutionRegistrationConstants.ApplicationGroups.InstitutionRegistrationVerificationGrp);

                                if (lentUserGroup != null)
                                {
                                    //“A logged-in user is not allowed to change the status as the user is not in a configured group.”
                                    if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Pending_Verification
                                      && (movestatus == InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval)
                                      && lentUserGroup.StrGroupName != InstitutionRegistrationConstants.ApplicationGroups.InstitutionRegistrationVerificationGrp)
                                    {
                                        uMessage luMessage = new uMessage();
                                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5746);
                                        luMessage.errorMsgType = messageType.Error;
                                        ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                                    }

                                }
                            }

                            if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval)
                            {
                                lentUserGroup = GetUsergroupfromGroupList(lentUser, InstitutionRegistrationConstants.ApplicationGroups.InstitutionRegistrationApprovalGrp);

                                if (lentUserGroup != null)
                                {
                                    //“A logged-in user is not allowed to change the status as the user is not in a configured group.”
                                    if ((ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval)
                                      && (movestatus == InstitutionRegistrationConstants.ApplicationStatus.Approved
                                            && movestatus == InstitutionRegistrationConstants.ApplicationStatus.Rejected
                                            )
                                      && lentUserGroup.StrGroupName != InstitutionRegistrationConstants.ApplicationGroups.InstitutionRegistrationApprovalGrp)
                                    {
                                        uMessage luMessage = new uMessage();
                                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5746);
                                        luMessage.errorMsgType = messageType.Error;
                                        ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                                    }

                                }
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

        private entUserGroup GetUsergroupfromGroupList(entUser aentuser, string agroupname)
        {
            entUserGroup lentUserGroup = new entUserGroup();
            try
            {
                lentUserGroup = aentuser.UserGroup.Where(group => group.StrGroupName == agroupname).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentUserGroup;
        }

        private void InsertInstitutionRegistrationEmailHistory(busWorkflowElementStepEmailHistory lbusWorkflowElementStepEmailHistory)
        {
            try
            {
                if (lbusWorkflowElementStepEmailHistory != null)
                {
                    busInstitutionRegistrationEmailHistory lbusInstitutionRegistrationEmailHistory = new busInstitutionRegistrationEmailHistory();
                    lbusInstitutionRegistrationEmailHistory.idoBase.institution_registration_id = ibusInstitutionRegistration.idoBase.institution_registration_id;
                    lbusInstitutionRegistrationEmailHistory.idoBase.email_tracking_id = lbusWorkflowElementStepEmailHistory.idoBase.communication_tracking_id;
                    lbusInstitutionRegistrationEmailHistory.idoBase.status_value = ibusInstitutionRegistration.idoBase.status_value;
                    lbusInstitutionRegistrationEmailHistory.idoBase.sent_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                    lbusInstitutionRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                    lbusInstitutionRegistrationEmailHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                    blInstitutionRegistrationEmailHistory lblInstitutionRegistrationEmailHistory = new blInstitutionRegistrationEmailHistory(lbusInstitutionRegistrationEmailHistory);
                    lblInstitutionRegistrationEmailHistory.SaveInstitutionRegistrationEmailHistory();

                    if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory == null)
                    {
                        ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory = new List<busInstitutionRegistrationEmailHistory>();
                    }
                    if (lbusInstitutionRegistrationEmailHistory.idoBase.institution_registration_email_history_id > 0)
                    {
                        ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory.Add(lbusInstitutionRegistrationEmailHistory);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void InsertInstitutionRegistrationAssignOfficer(busWorkflowElementStep abusWorkflowElementStep)
        {
            try
            {
                if (ibusInstitutionRegistration.ibusWorkflow != null && ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep != null)
                {
                    if (abusWorkflowElementStep.idoBase.element_type_value == "STEP")
                    {
                        busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = new busInstitutionRegistrationAssignedOfficerHistory();
                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to = abusWorkflowElementStep.idoBase.assigned_to;
                        lbusInstitutionRegistrationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.institution_registration_id = ibusInstitutionRegistration.idoBase.institution_registration_id;
                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.status_value = ibusInstitutionRegistration.idoBase.status_value;
                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_date = abusWorkflowElementStep.idoBase.assigned_date_time;

                        blInstitutionRegistrationAssignedOfficerHistory lblInstitutionRegistrationAssignedOfficerHistory = new blInstitutionRegistrationAssignedOfficerHistory(lbusInstitutionRegistrationAssignedOfficerHistory);
                        lblInstitutionRegistrationAssignedOfficerHistory.SaveAssignedOfficerHistory();

                        UpdateAssignOfficerInList(lbusInstitutionRegistrationAssignedOfficerHistory);
                        // AssignAndSendMailNotification();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void UpdateAssignOfficerInList(busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory)
        {
            try
            {
                lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by);

                lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory == null)
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory = new List<busInstitutionRegistrationAssignedOfficerHistory>();

                ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Add(lbusInstitutionRegistrationAssignedOfficerHistory);
                ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory = ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.institution_registration_assigned_officer_history_id).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private busWorkflowElementStepInformation CompleteWorkflowElementStep()
        {
            busWorkflowElementStepInformation lbusWorkflowElementStepInformation = new busWorkflowElementStepInformation();
            try
            {
                busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                blWorkflow lblWorkflow = new blWorkflow(new busWorkflow());
                lbusWorkflowParams.workflow_id = ibusInstitutionRegistration.idoBase.work_flow_id;
                lbusWorkflowParams.workflow_step_id = ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                lbusWorkflowParams.ibusBaseApplication = ibusInstitutionRegistration;
                lbusWorkflowElementStepInformation = lblWorkflow.CompleteWorkflowElementStep(lbusWorkflowParams);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusWorkflowElementStepInformation;
        }

        private void UpdateInstitutionRegistrationApplicationStatus(busInstitutionRegistrationNotes abusInstitutionRegistrationNotes)
        {
            ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
            ibusInstitutionRegistration.infoMessge = new uMessage();
            try
            {
                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.idoBase != null &&
                    ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    switch (abusInstitutionRegistrationNotes.idoBase.status_value)
                    {
                        case InstitutionRegistrationConstants.ApplicationStatus.Pending_Approval:
                            SubmitInstitutionRegistrationForApproval();
                            break;
                        case InstitutionRegistrationConstants.ApplicationStatus.Approved:
                            ApproveInstitutionRegistration();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ApproveInstitutionRegistration()
        {
            try
            {
                if (ibusInstitutionRegistration.errorMsgList == null ||
                       ibusInstitutionRegistration.errorMsgList.Count == 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage = ibusInstitutionRegistration.infoMessge;
                    GenerateInstitution();
                    ibusInstitutionRegistration.infoMessge = luMessage;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void GenerateInstitution()
        {
            try
            {
                busInstitution lbusInstitution = SaveInstitution();
                SaveInstitutionContact(lbusInstitution);
                SaveInstitutionDocument(lbusInstitution);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveInstitutionDocument(busInstitution lbusInstitution)
        {
            try
            {
                busInstitutionDocuments lbusInstitutionDocuments = null;
                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument.Count > 0)
                {
                    foreach (busInstitutionRegistrationDocument lbusInstitutionRegistrationDocument in ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument)
                    {
                        if (lbusInstitutionRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            cdoInstitutionDocuments lcdoInstitutionDocuments = dlBase.Select<cdoInstitutionDocuments>(
                                new string[] { "DOCUMENT_TYPE_VALUE", "INSTITUTION_ID" }, new string[] { "=", "=" },
                                new object[] { lbusInstitutionRegistrationDocument.idoBase.document_type_value, lbusInstitution.idoBase.institution_id }).FirstOrDefault();
                            if (lcdoInstitutionDocuments == null)
                            {
                                lbusInstitutionDocuments = new busInstitutionDocuments();
                            }
                            else
                            {
                                lbusInstitutionDocuments = new busInstitutionDocuments();
                                lbusInstitutionDocuments.idoBase = lcdoInstitutionDocuments;
                            }
                            if (lbusInstitutionDocuments.idoBase != null && lbusInstitution.idoBase != null)
                            {
                                lbusInstitutionDocuments.idoBase.institution_id = lbusInstitution.idoBase.institution_id;
                                lbusInstitutionDocuments.idoBase.dms_ref_no = lbusInstitutionRegistrationDocument.idoBase.dms_ref_no;
                                lbusInstitutionDocuments.idoBase.document_file_id = lbusInstitutionRegistrationDocument.idoBase.document_file_id;
                                lbusInstitutionDocuments.idoBase.document_type_value = lbusInstitutionRegistrationDocument.idoBase.document_type_value;
                                lbusInstitutionDocuments.idoBase.is_mandatory = lbusInstitutionRegistrationDocument.idoBase.is_mandatory;
                                lbusInstitutionDocuments.userInfo = DBInfo.iDBInfo.iUserInfo;
                                lbusInstitutionDocuments.idoBase.uploaded_date = lbusInstitutionRegistrationDocument.idoBase.uploaded_date;

                                blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(lbusInstitutionDocuments);
                                lblInstitutionDocuments.SaveInstitutionDocument();

                                //      blInstitutionRegistrationDocumentFile lblInstitutionRegistrationDocumentFile
                                //= new blInstitutionRegistrationDocumentFile(lbusInstitutionRegistrationDocuments.ientMemberDocumentFile);
                                //      lbusInstitutionRegistrationDocuments.ientMemberDocumentFile = lblInstitutionRegistrationDocumentFile.SaveAndWriteDocumentFile(
                                //          ibusInstitutionRegistration.ibusMember.idoBase.member_id);
                                //      lbusMemberDocuments.idoBase.document_file_id = lbusMemberDocuments.ientDocumentFile.DocumentFileId;
                                //      lblMemberDocument = new blMemberDocuments(lbusMemberDocuments);
                                //      lblMemberDocument.SaveMemberDocuments();
                            }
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

        private void SaveInstitutionContact(busInstitution lbusInstitution)
        {
            try
            {
                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts.Count > 0)
                {
                    List<busInstitutionContacts> lstbusInstitutionContacts = new List<busInstitutionContacts>();

                    foreach (var obj in ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts)
                    {
                        busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                        lbusInstitutionContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusInstitutionContacts.idoBase.institution_id = lbusInstitution.idoBase.institution_id;
                        lbusInstitutionContacts.idoBase.contact_first_name = obj.idoBase.contact_first_name;
                        lbusInstitutionContacts.idoBase.contact_sur_name = obj.idoBase.contact_sur_name;
                        lbusInstitutionContacts.idoBase.contact_mail_id = obj.idoBase.contact_mail_id;
                        lbusInstitutionContacts.idoBase.contact_phone_number = obj.idoBase.contact_phone_number;
                        lbusInstitutionContacts.idoBase.status_value = MasterConstants.common.ActiveStatus;
                        lbusInstitutionContacts.idoBase.status_value = MasterConstants.common.ActiveStatus;
                        lbusInstitutionContacts.idoBase.contact_type_value = MasterConstants.common.Contact_Type_Admin;
                        lbusInstitutionContacts.idoBase.effective_date = DateTime.Now;

                        blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);

                        if (obj.ientAddress != null)
                        {
                            lbusInstitutionContacts.ientAddress = obj.ientAddress;
                            new srvMasterServiceUtility().SaveAddress(lbusInstitutionContacts.ientAddress);
                            lbusInstitutionContacts.idoBase.address_id = lbusInstitutionContacts.ientAddress.AddressId;
                        }
                        lblInstitutionContacts.Save();

                        if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase.institution_contact_id > 0)
                        {
                            lstbusInstitutionContacts.Add(lbusInstitutionContacts);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private busInstitution SaveInstitution()
        {
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                if (ibusInstitutionRegistration.idoBase != null && ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    blInstitution lblInstitution = new blInstitution(lbusInstitution);
                    lbusInstitution.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusInstitution.idoBase.reference_id = ibusInstitutionRegistration.idoBase.institution_registration_id;
                    lbusInstitution.idoBase.organization_name = ibusInstitutionRegistration.idoBase.organization_name;
                    lbusInstitution.idoBase.organization_type_value = ibusInstitutionRegistration.idoBase.organization_type_value;
                    lbusInstitution.idoBase.industry_type_value = ibusInstitutionRegistration.idoBase.industry_type_value;
                    lbusInstitution.idoBase.email_id = ibusInstitutionRegistration.idoBase.email_id;
                    lbusInstitution.idoBase.contact_number = ibusInstitutionRegistration.idoBase.contact_number;
                    lbusInstitution.idoBase.registration_date = ibusInstitutionRegistration.idoBase.registration_date;
                    lbusInstitution.idoBase.institution_no = lblInstitution.GenerateInstitutionNo();

                    if (lbusInstitution?.idoBase?.institution_no != null)
                        ibusInstitutionRegistration.idoBase.institution_no = lbusInstitution.idoBase.institution_no;

                    if (ibusInstitutionRegistration?.ientAddress != null)
                    {
                        lbusInstitution.ientAddress = ibusInstitutionRegistration.ientAddress;
                        new srvMasterServiceUtility().SaveAddress(lbusInstitution.ientAddress);
                        lbusInstitution.idoBase.address_id = lbusInstitution.ientAddress.AddressId;
                    }
                    lblInstitution.Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusInstitution;
        }

        private void SubmitInstitutionRegistrationForApproval()
        {
            try
            {
                if (ibusInstitutionRegistration.errorMsgList == null)
                    ibusInstitutionRegistration.errorMsgList = new List<uMessage>();

                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.idoBase != null)
                {
                    if (ibusInstitutionRegistration.errorMsgList == null || ibusInstitutionRegistration.errorMsgList.Count == 0)
                    {
                        //AutoAssignedOfficerBasedOnApplicationStatus(MoveStatus);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        public void CheckIfInstitutionEmailAlreadyExists()
        {
            try
            {
                string quert = @"select * from APP_INSTITUTION_REGISTRATION with(nolock) where EMAIL_ID = @EMAIL_ID and INSTITUTION_REGISTRATION_ID != @INSTITUTION_REGISTRATION_ID
                                and STATUS_VALUE not in ('REJEC')";

                busInstitutionRegistration lbusInstitutionRegistration = dlBase.Select<busInstitutionRegistration>(
                    quert,
                   new string[] { "@EMAIL_ID", "@INSTITUTION_REGISTRATION_ID" },
                    new object[] { ibusInstitutionRegistration.idoBase.email_id, ibusInstitutionRegistration.idoBase.institution_registration_id }
                   ).FirstOrDefault();

                if (lbusInstitutionRegistration != null && lbusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistration.errorMsgList == null)
                        ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5026);// Entered Email already used by another Institution.
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckIfInstitutionMobileAlreadyExists()
        {
            try
            {
                //cdoInstitutionRegistration lcdoInstitutionRegistration = dlBase.Select<cdoInstitutionRegistration>(
                //        new string[] { "CONTACT_NUMBER", "INSTITUTION_REGISTRATION_ID" },
                //        new string[] { "=", "!=" },
                //        new object[] { ibusInstitutionRegistration.idoBase.contact_number, ibusInstitutionRegistration.idoBase.institution_registration_id }
                //        ).FirstOrDefault();

                string quert = @"select * from APP_INSTITUTION_REGISTRATION with(nolock) where CONTACT_NUMBER = @CONTACT_NUMBER and INSTITUTION_REGISTRATION_ID != @INSTITUTION_REGISTRATION_ID
                                and STATUS_VALUE not in ('REJEC')";

                busInstitutionRegistration lcdoInstitutionRegistration = dlBase.Select<busInstitutionRegistration>(
                    quert,
                   new string[] { "@CONTACT_NUMBER", "@INSTITUTION_REGISTRATION_ID" },
                    new object[] { ibusInstitutionRegistration.idoBase.contact_number, ibusInstitutionRegistration.idoBase.institution_registration_id }
                   ).FirstOrDefault();

                if (lcdoInstitutionRegistration != null && lcdoInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistration.errorMsgList == null)
                        ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2501);// Entered Contact Number already used by another Institution.
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfOrganizationNameAlreadyExists()
        {
            try
            {
                //cdoInstitutionRegistration cdoInstitutionRegistration = dlBase.Select<cdoInstitutionRegistration>(
                //    new string[] { "ORGANIZATION_NAME", "INSTITUTION_REGISTRATION_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusInstitutionRegistration.idoBase.organization_name, ibusInstitutionRegistration.idoBase.Institution_registration_id }
                //    ).FirstOrDefault() ;

                string Qruery = @"select * from APP_INSTITUTION_REGISTRATION with(nolock) where LOWER(TRIM(ORGANIZATION_NAME)) = @ORGANIZATION_NAME 
                                    and INSTITUTION_REGISTRATION_ID != @INSTITUTION_REGISTRATION_ID
                                             and STATUS_VALUE not in ('REJEC')";

                cdoInstitutionRegistration lcdoInstitutionRegistration = dlBase.Select<cdoInstitutionRegistration>(
                    Qruery, new string[] { "@ORGANIZATION_NAME", "@INSTITUTION_REGISTRATION_ID" },
                    new object[] { ibusInstitutionRegistration.idoBase.organization_name.ToLower().Trim(), ibusInstitutionRegistration.idoBase.institution_registration_id }
                    ).FirstOrDefault();

                if (lcdoInstitutionRegistration != null && lcdoInstitutionRegistration.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistration.errorMsgList == null)
                        ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2503);//Oragnization Name already Exists
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateMandatoryFields()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.organization_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2504);//Organization Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2505);//Organization Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2506);//Industry Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }
                else if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.other_industry_type) &&
                    ibusInstitutionRegistration.idoBase.organization_type_value == InstitutionRegistrationConstants.IndustryTypeConstatnt.Other_Industry)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2507);//Other Type Description can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.email_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2508);// Email can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.contact_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2509);// Contact Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
        }

        public entAddress SetDefaultValuesBasedOnAddressType()
        {
            try
            {
                //entAddress lentAddress = new entAddress();

                ibusInstitutionRegistration.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusInstitutionRegistration.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusInstitutionRegistration.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusInstitutionRegistration.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusInstitutionRegistration.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusInstitutionRegistration.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
                //ientAddress.AddressTypeId = MasterConstants.Address.Type.Address_Type_Id;
                //ientAddress.CountryId = MasterConstants.Address.Country_Id;
                //ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                //ientAddress.IslandId = MasterConstants.Address.Island_Id;
                //ientAddress.LocationId = MasterConstants.Address.Location_Id;
                //ientAddress.MunicipalityId = MasterConstants.Address.Municipality_Id;
                //ientAddress.AddressType = MasterConstants.Address.Is_Local_Address;


                //if (string.Equals(ientAddress.IsForeigner,CommonConstants.Common.Is_Foreigner))
                //{
                //    ientAddress.MunicipalityValue = string.Empty;
                //    ientAddress.LocationValue = string.Empty;
                //    ientAddress.IslandValue = string.Empty;
                //    ientAddress.ProvinceValue = string.Empty;
                //}
                //else if (string.Equals(ientAddress.IsForeigner, CommonConstants.Common.Is_Local))
                //{
                //    ientAddress.MunicipalityCity = string.Empty;
                //    ientAddress.LocationCountry = string.Empty;
                //    ientAddress.IslandDistrict = string.Empty;
                //    ientAddress.ProvinceState = string.Empty;
                //    ientAddress.Country = string.Empty;
                //}

                return ibusInstitutionRegistration.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public long SumbitandInstitutionRegistration()
        {
            try
            {
                string DMSFOlderId = "";

                /////Validationg Doc before submitting
                ValidateDocumentsBeforeSubmitting();

                ///1. Save Institutionbasinc infor
                ///
                if (ibusInstitutionRegistration.errorMsgList != null && ibusInstitutionRegistration.errorMsgList.Count > 0)
                return 0;

                ibusInstitutionRegistration.idoBase.status_value = InstitutionRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusInstitutionRegistration.idoBase.registration_date = DateTime.Now;
                SaveInstitutionRegistrationBasicInfo();

                if (ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact != null && ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact.idoBase != null)
                    {
                        ///1. Save Contact Info
                        ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact.idoBase.institution_registration_id = ibusInstitutionRegistration.idoBase.institution_registration_id;
                        SaveInstitutionRegistrationPrimaryContact(ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact);

                        if (ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact.errorMsgList != null &&
                            ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact.errorMsgList.Count > 0)
                        {
                            if (ibusInstitutionRegistration.errorMsgList == null)
                                ibusInstitutionRegistration.errorMsgList = new List<uMessage>();

                            //ibusInstitutionRegistration.errorMsgList.AddRange(ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact.errorMsgList);
                            return 0;
                        }

                       // ibusInstitutionRegistration.idoBase.Folder_Id = CreateDMSFolderforInstitutionRegistration();

                        //Save();

                    }
                }
                return ibusInstitutionRegistration.idoBase.Folder_Id;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateDocumentsBeforeSubmitting()
        {
            try
            {
                if (ibusInstitutionRegistration.errorMsgList == null)
                    ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument.Count > 0)
                {
                    DataSet ldtset = MasterUtility.LoadConfigsandMetadataListfromConfigId(InstitutionRegistrationConstants.InstitutionRegistration.document_type_id);

                    List<cdoConfigValue> lcdolist = GetList<cdoConfigValue>(ldtset.Tables[0]).ToList();
                    List<cdoConfigMetaData> lcdoMeta = GetList<cdoConfigMetaData>(ldtset.Tables[1]).ToList();

                    foreach (busInstitutionRegistrationDocument lbudoc in ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument)
                    {
                        if (lbudoc != null && lbudoc.idoBase.expiry_date != null && lbudoc.idoBase.expiry_date != DateTime.MinValue)
                        {
                            cdoConfigValue lcdo = lcdolist.Where(x => x.config_constant == lbudoc.idoBase.document_type_value).FirstOrDefault();
                            if (lcdo != null && lcdo.config_value_serial_id > 0)
                            {
                                cdoConfigMetaData lcdodata = lcdoMeta.Where(x => x.config_value_serial_id == lcdo.config_value_serial_id &&
                                x.meta_data_name == MasterConstants.Document.DocumentExpiryMetatdataNmae).FirstOrDefault();

                                if (lcdodata != null && lcdodata.config_meta_data_id > 0)
                                {
                                    bool IsExpriewithinConfigureDays = MasterUtility.ValidateDocumentExpiryDate(lbudoc.idoBase.expiry_date.Value, lcdodata.meta_data_value);
                                    if (IsExpriewithinConfigureDays)
                                    {
                                        int expiryDays = 0;
                                        int.TryParse(lcdodata.meta_data_value, out expiryDays);
                                        uMessage msg = new uMessage();
                                        msg.errorMsgType = messageType.Error;
                                        msg.errorMsg = lbudoc.idoBase.document_type_description + " is going to expire within " + expiryDays + " days. Please upload latest document.";
                                        ibusInstitutionRegistration.errorMsgList.Add(msg);
                                    }
                                }
                            }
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


        public void SaveInstitutionRegistrationBasicInfo()
        {
            try
            {
                ValidateMandatoryFields();
                CheckEnderedInstitutiondetailAlreadyinSystem();

                if (ibusInstitutionRegistration.errorMsgList == null || ibusInstitutionRegistration.errorMsgList.Count == 0)
                {
                    ibusInstitutionRegistration.idoBase.registration_ref_no = GenerateInstitutionRegistrationReferenceNO();

                    Save();

                    if (ibusInstitutionRegistration.ientAddress != null)
                    {
                        SaveInstitutionRegistrationAddress();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
        }

        private void CheckEnderedInstitutiondetailAlreadyinSystem()
        {
            try
            {
                if (ibusInstitutionRegistration.errorMsgList == null || ibusInstitutionRegistration.errorMsgList.Count == 0)
                {
                    CheckIfOrganizationNameAlreadyExists();

                    CheckIfInstitutionEmailAlreadyExists();

                   // CheckIfInstitutionMobileAlreadyExists();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        static object _RefNoNoLock = new object();
        private string GenerateInstitutionRegistrationReferenceNO()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusInstitutionRegistration.idoBase.registration_ref_no))
                {
                    DataSet dt = dlBase.SelectSP(InstitutionRegistrationConstants.SP.RefNo_SP, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { InstitutionRegistrationConstants.ReferenceNoConst.RefNo_Config_ID, InstitutionRegistrationConstants.ReferenceNoConst.RefNo_Config_Constatnt, InstitutionRegistrationConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusInstitutionRegistration.idoBase.registration_ref_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusInstitutionRegistration.idoBase.registration_ref_no;
            }
        }

        private void SaveInstitutionRegistrationAddress()
        {
            try
            {
                if (ibusInstitutionRegistration.idoBase != null && ibusInstitutionRegistration.idoBase.institution_registration_id > 0 &&
                    ibusInstitutionRegistration.ientAddress != null)
                {
                    ibusInstitutionRegistration.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusInstitutionRegistration.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Institution_Registration;
                    ibusInstitutionRegistration.ientAddress = SaveAddress();

                    if (ibusInstitutionRegistration.ientAddress != null && ibusInstitutionRegistration.ientAddress.AddressId > 0 &&
                        ibusInstitutionRegistration.ientAddress.UpdateSeq == 0)
                    {
                        ibusInstitutionRegistration.idoBase.address_id = ibusInstitutionRegistration.ientAddress.AddressId;
                        Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
        }

        private entAddress SaveAddress()
        {
            try
            {
                if (ibusInstitutionRegistration.ientAddress != null)
                {
                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusInstitutionRegistration.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusInstitutionRegistration.ientAddress);

                }

                return ibusInstitutionRegistration.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveInstitutionRegistrationPrimaryContact(busInstitutionRegistrationContacts lbusInstitutionRegistrationContacts)
        {
            try
            {
                if (lbusInstitutionRegistrationContacts != null && lbusInstitutionRegistrationContacts.idoBase != null &&
                    lbusInstitutionRegistrationContacts.idoBase.institution_registration_id > 0)
                {

                    blInstitutionRegistrationContact lblInstitutionRegistrationContacts = new blInstitutionRegistrationContact(lbusInstitutionRegistrationContacts);
                    lblInstitutionRegistrationContacts.SaveInstitutionRegistrationPrimaryContact();
                    if (lbusInstitutionRegistrationContacts.errorMsgList != null && lbusInstitutionRegistrationContacts.errorMsgList.Count > 0)
                    {
                        ibusInstitutionRegistration.errorMsgList.AddRange(lbusInstitutionRegistrationContacts.errorMsgList);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private long CreateDMSFolderforInstitutionRegistration()
        {
            try
            {
                long FolderId = blDMS.CreateDMSFolderforRegistration(MasterConstants.ReferenceType.Institution_Registration, ibusInstitutionRegistration.idoBase.registration_ref_no);

                return FolderId;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void UpdateRegistrationtoVerificationAndWorkflow()
        {
            try
            {
                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.idoBase != null && ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    Open();
                    ibusInstitutionRegistration.idoBase.status_value = InstitutionRegistrationConstants.ApplicationStatus.Pending_Verification;
                    Save();
                    InitiateWorkflow();
                    SendEmailToInstitutionInThread();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void SendEmailToInstitutionInThread()
        {
            try
            {
                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => blInstitutionRegistrationEmail.SendEmailToinstitutionContactforSubmmission(ibusInstitutionRegistration.userInfo, ibusInstitutionRegistration)));
                SecondThread.IsBackground = true;
                SecondThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToInstitution(UserInfo aUserInfo, busInstitutionRegistration abusInstitutionRegistration)
        {
            try
            {
                List<string> paramerters = GetParametersForEmail(abusInstitutionRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusInstitutionRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.InstitutionApplicationSubmittedMail, aUserInfo);
                InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusInstitutionRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmail(busInstitutionRegistration abusInstitutionRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusInstitutionRegistration.idoBase.organization_name);
                lstparamerters.Add(abusInstitutionRegistration.idoBase.registration_ref_no);
                string url = ConfigurationManager.AppSettings["ImmiHubURL"];
                if (!string.IsNullOrEmpty(url))
                {
                    lstparamerters.Add(url.ToString());
                }
                else
                {
                    lstparamerters.Add(" ");
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal void InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(cdoCommunicationTracking acdoCommunicationTracking, UserInfo aUserInfo, busInstitutionRegistration abusInstitutionRegistration)
        {
            try
            {
                if (acdoCommunicationTracking != null)
                {
                    busInstitutionRegistrationEmailHistory lbusInstitutionRegistrationEmailHistory = new busInstitutionRegistrationEmailHistory();
                    if (aUserInfo == null)
                    {
                        aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    }
                    lbusInstitutionRegistrationEmailHistory.userInfo = aUserInfo;
                    lbusInstitutionRegistrationEmailHistory.idoBase.institution_registration_id = abusInstitutionRegistration.idoBase.institution_registration_id;
                    lbusInstitutionRegistrationEmailHistory.idoBase.email_tracking_id = acdoCommunicationTracking.communication_tracking_id;
                    lbusInstitutionRegistrationEmailHistory.idoBase.sent_by = aUserInfo.userLoginID;
                    lbusInstitutionRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                    lbusInstitutionRegistrationEmailHistory.idoBase.status_value = abusInstitutionRegistration.idoBase.status_value;
                    blInstitutionRegistrationEmailHistory lblInstitutionRegistrationEmailHistory = new blInstitutionRegistrationEmailHistory(lbusInstitutionRegistrationEmailHistory);
                    lblInstitutionRegistrationEmailHistory.SaveInstitutionRegistrationEmailHistory();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void InitiateWorkflow()
        {
            try
            {
                if (ibusInstitutionRegistration.idoBase.work_flow_id == 0)
                {
                    busWorkflow lbusWorkflow = new busWorkflow();
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    blWorkflow lblWorkflow = new blWorkflow(lbusWorkflow);
                    lbusWorkflowParams.workflow_template_guid = AdminWrapper.GetMetadataValueBasedOnMetadataName(InstitutionRegistrationConstants.Workflow_Configuration.Config_Id, InstitutionRegistrationConstants.Workflow_Configuration.Constant, InstitutionRegistrationConstants.Workflow_Configuration.Workflow_Template_MetadataName);
                    //lbusWorkflowParams.workflow_template_guid = "8559ca84-ed2d-4155-8027-24f1b833d0b6";
                    lbusWorkflowParams.source_ref_value = InstitutionRegistrationConstants.Workflow_Configuration.Constant;
                    lbusWorkflowParams.source_ref_id = InstitutionRegistrationConstants.Workflow_Configuration.Config_Id;
                    lbusWorkflowParams.source_primary_key = ibusInstitutionRegistration.idoBase.institution_registration_id;
                    lbusWorkflowParams.source_ref_no = ibusInstitutionRegistration.idoBase.registration_ref_no;
                    lbusWorkflowParams.assignToInitiator = false;
                    lbusWorkflowParams.assignByWorkLoad = true;
                    lbusWorkflowParams.userInfo = ibusInstitutionRegistration.userInfo;
                    ibusInstitutionRegistration.ibusWorkflow = lblWorkflow.InitiateWorkflow(lbusWorkflowParams);
                    ibusInstitutionRegistration.idoBase.work_flow_id = lbusWorkflow.idoBase.workflow_id;
                    new blBase(ibusInstitutionRegistration).Save();

                    InsertInstitutionRegistrationAssignOfficer(ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep);

                    InsertInstitutionRegistrationEmailHistory(ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.ibusWorkflowElementStepEmailHistory);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public entStringData3 CheckInstitutionRegistrationStatusCheck(string data)
        {
            try
            {
                entStringData3 lentStringData3 = new entStringData3();
                if (!string.IsNullOrWhiteSpace(data))
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_GenerateInstitutionRegistrationStatusInfo",
                        new string[] { "@Registration_Ref_No" }, new object[] { data });

                    if (ldtset != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[0].Rows.Count > 0)
                        {
                            if (ldtset.Tables[0].Rows[0]["Status"] != DBNull.Value)
                            {
                                lentStringData3.Data1 = ldtset.Tables[0].Rows[0]["Status"].ToString();
                            }

                            if (ldtset.Tables[0].Rows[0]["Information"] != DBNull.Value)
                            {
                                lentStringData3.Data2 = ldtset.Tables[0].Rows[0]["Information"].ToString();
                            }
                        }
                    }
                }

                return lentStringData3;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void CreateNewInstitutionRegistration()
        {
            if (ibusInstitutionRegistration != null)
            {
                ibusInstitutionRegistration.idoBase.status_value = InstitutionRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusInstitutionRegistration.idoBase.registration_printed = MasterConstants.NoConst;
                iDLBase.UpdateConfigValueDescription();
            }
        }

        public byte[] PrintSumbittedInstitutionRegistrationApplication()
        {
            byte[] byteResult = null;
            try
            {
                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    Open();
                    LoadInstitutionRegistrationChildDetails();
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory = new List<busInstitutionRegistrationAssignedOfficerHistory>();
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory = new List<busInstitutionRegistrationStatusHistory>();
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes = new List<busInstitutionRegistrationNotes>();
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory = new List<busInstitutionRegistrationEmailHistory>();
                    using (ExternalTemplateService lExternalTemplateService = new ExternalTemplateService())
                    {
                       byteResult = lExternalTemplateService.PrintAppliedInstitutionRegisteredApplication(ibusInstitutionRegistration);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return byteResult;
        }


    }
}
