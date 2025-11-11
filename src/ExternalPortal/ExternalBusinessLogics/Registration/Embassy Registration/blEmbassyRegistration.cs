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
    public class blEmbassyRegistration : blBase
    {
        public blEmbassyRegistration(busEmbassyRegistration abusEmbassyRegistration) : base(abusEmbassyRegistration)
        {
            ibusEmbassyRegistration = abusEmbassyRegistration;
            iDLBase = new dlBase(abusEmbassyRegistration.idoBase);
        }

        public string iPreviousStatusValue = string.Empty;

        [DataMember]
        public busEmbassyRegistration ibusEmbassyRegistration { get; private set; }

        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusEmbassyRegistration.idoBase.iOldColumnValues != null && ibusEmbassyRegistration.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousStatusValue = ibusEmbassyRegistration.idoBase.iOldColumnValues["STATUS_VALUE"].ToString();
            }
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return ibusEmbassyRegistration;
        }


        public override busBase AfterSave()
        {
            try
            {
                if (ibusEmbassyRegistration.idoBase.work_flow_id > 0)
                {
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                    lbusWorkflowParams.workflow_id = ibusEmbassyRegistration.idoBase.work_flow_id;
                    blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                    if (ibusEmbassyRegistration.ibusWorkflow == null)
                        ibusEmbassyRegistration.ibusWorkflow = new busWorkflow();

                    if (ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                        ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                    ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
                }

                IsAssigedToCurrentOfficer();
                if (DBInfo.iDBInfo.iUserInfo == null)
                    DBInfo.iDBInfo.iUserInfo = ibusEmbassyRegistration.userInfo;
                ibusEmbassyRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (iPreviousStatusValue != ibusEmbassyRegistration.idoBase.status_value)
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
                if (ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = new busEmbassyRegistrationAssignedOfficerHistory();
                    if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory == null || ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Count == 0)
                    {
                        lbusEmbassyRegistrationAssignedOfficerHistory =
                         dlBase.Select<busEmbassyRegistrationAssignedOfficerHistory>(new string[] { "EMBASSY_REGISTRATION_ID" },
                         new string[] { "=" },
                         new object[] { ibusEmbassyRegistration.idoBase.embassy_registration_id }).OrderByDescending(x => x.idoBase.embassy_registration_assigned_officer_history_id).FirstOrDefault();
                    }
                    else if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Count > 0)
                    {
                        lbusEmbassyRegistrationAssignedOfficerHistory = ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.embassy_registration_assigned_officer_history_id).FirstOrDefault();
                    }


                    //if (ibusEmbassyRegistration.userInfo == null)
                    //{
                    //    ibusEmbassyRegistration.userInfo = new Galaxy.Common.UserInfo();
                    //    ApplicationWrapper.SetUserInfo();
                    //}

                    //ShowSelfAssingedAndReAssinged(lbusEmbassyRegistrationAssignedOfficerHistory);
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
                busEmbassyRegistrationStatusHistory lbusEmbassyRegistrationStatusHistory = new busEmbassyRegistrationStatusHistory();
                lbusEmbassyRegistrationStatusHistory.userInfo = ibusEmbassyRegistration.userInfo;
                lbusEmbassyRegistrationStatusHistory.idoBase.embassy_registration_id = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                lbusEmbassyRegistrationStatusHistory.idoBase.status_id = ibusEmbassyRegistration.idoBase.status_id;
                lbusEmbassyRegistrationStatusHistory.idoBase.status_value = ibusEmbassyRegistration.idoBase.status_value;
                lbusEmbassyRegistrationStatusHistory.idoBase.changed_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                lbusEmbassyRegistrationStatusHistory.idoBase.changed_date = ibusEmbassyRegistration.idoBase.modified_date;
                lbusEmbassyRegistrationStatusHistory.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);
                blEmbassyRegistrationStatusHistory lblEmbassyRegistrationStatusHistory = new blEmbassyRegistrationStatusHistory(lbusEmbassyRegistrationStatusHistory);
                lblEmbassyRegistrationStatusHistory.SaveStatusHistory();

                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory == null)
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory = new List<busEmbassyRegistrationStatusHistory>();

                ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.Add(lbusEmbassyRegistrationStatusHistory);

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

                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase != null &&
                    ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory != null &&
                        ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.Count > 0)
                    {
                        busEmbassyRegistrationStatusHistory lbusEmbassyRegistrationStatusHistory =
                           ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.OrderByDescending(date => date.idoBase.created_date).FirstOrDefault();
                        if (lbusEmbassyRegistrationStatusHistory != null && lbusEmbassyRegistrationStatusHistory.idoBase != null)
                        {
                            if (lbusEmbassyRegistrationStatusHistory.idoBase.created_by ==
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


        public void LoadEmbassyRegistrationWithAllChilds()
        {
            try
            {

                if (ibusEmbassyRegistration.errorMsgList == null)
                    ibusEmbassyRegistration.errorMsgList = new List<uMessage>();

                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase != null &&
                    ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    Open();
                    LoadEmbassyRegistrationChildDetails();
                    LoadWorkflowandStep();
                    CalculateApplicationElapsedDays();

                }
                else
                {
                    uMessage luMessage = new uMessage();
                    //luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5701);
                    luMessage.errorMsgType = messageType.Error;
                    luMessage.errorMsg = "Embassy Registration Id can not be empty";
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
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
                if (ibusEmbassyRegistration.idoBase.status_value != EmbassyRegistrationConstants.ApplicationStatus.Approved)
                {
                    long obj = ((long)(DateTime.Now - ibusEmbassyRegistration.idoBase.created_date).TotalDays);
                    //8 Elappsed day configured
                    long ElapsedDay = 8 - obj;
                    ibusEmbassyRegistration.idoBase.str_expiry_comment = string.Format("{0} Days Elapsed", ElapsedDay);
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
                lbusWorkflowParams.workflow_id = ibusEmbassyRegistration.idoBase.work_flow_id;
                blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                if (ibusEmbassyRegistration.ibusWorkflow == null)
                    ibusEmbassyRegistration.ibusWorkflow = new busWorkflow();

                if (ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                    ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        internal void LoadEmbassyRegistrationChildDetails()
        {
            try
            {
                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase != null && ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_GetAllEmbassyRegistrationApplicationChild", new string[] { "@Embassy_Registration_Id" },
                        new object[] { ibusEmbassyRegistration.idoBase.embassy_registration_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory = blBase.GetList<busEmbassyRegistrationStatusHistory>(ldtset.Tables[0]).ToList();
                            if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.Count > 0)
                            {
                                for (int i = 0; i < ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.Count; i++)
                                {
                                    DataRow row = ldtset.Tables[0].Rows[i];
                                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory[i].idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory[i].idoBase.changed_by);
                                }
                            }
                        }

                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts = blBase.GetList<busEmbassyRegistrationContacts>(ldtset.Tables[1]).ToList();

                            foreach (busEmbassyRegistrationContacts lbusEmbassyRegistrationContacts in ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts)
                            {
                                lbusEmbassyRegistrationContacts.ientAddress = LoadAddress(lbusEmbassyRegistrationContacts.idoBase.contact_address_id);
                            }

                            if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts.Count == 1)
                            {
                                ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact = ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts[0];
                            }
                        }

                        if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                        {
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes = blBase.GetList<busEmbassyRegistrationNotes>(ldtset.Tables[2]).ToList();
                            if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.Count > 0)
                            {
                                for (int i = 0; i < ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.Count; i++)
                                {
                                    DataRow row = ldtset.Tables[2].Rows[i];
                                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes[i].idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes[i].idoBase.entered_by);
                                }
                            }
                        }

                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory = blBase.GetList<busEmbassyRegistrationAssignedOfficerHistory>(ldtset.Tables[3]).ToList();
                            foreach (busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory in ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory)
                            {
                                lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by);
                                lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                            }
                        }
                        if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                        {
                            List<busEmbassyRegistrationDocument> lstbusEmbassyRegistrationDocument = new List<busEmbassyRegistrationDocument>();
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument = new List<busEmbassyRegistrationDocument>();

                            lstbusEmbassyRegistrationDocument = blBase.GetList<busEmbassyRegistrationDocument>(ldtset.Tables[4]).ToList();

                            if (lstbusEmbassyRegistrationDocument != null && lstbusEmbassyRegistrationDocument.Count > 0)
                            {

                                foreach (busEmbassyRegistrationDocument doc in lstbusEmbassyRegistrationDocument)
                                {
                                    blEmbassyRegistrationDocument lblEmbassyRegistrationDocument = new blEmbassyRegistrationDocument(doc);
                                    lblEmbassyRegistrationDocument.LoadEmbassyRegDocumentFile();
                                    CalculateDocumentExpiryDays(doc);
                                }



                                ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument.AddRange(lstbusEmbassyRegistrationDocument);
                            }
                        }
                        if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        {
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory = blBase.GetList<busEmbassyRegistrationEmailHistory>(ldtset.Tables[5]).ToList();
                        }

                        if (ibusEmbassyRegistration.idoBase.address_id > 0)
                        {
                            ibusEmbassyRegistration.ientAddress = LoadAddress(ibusEmbassyRegistration.idoBase.address_id);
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


        private void CalculateDocumentExpiryDays(busEmbassyRegistrationDocument abusEmbassyRegistrationDocument)
        {
            try
            {
                if (abusEmbassyRegistrationDocument?.idoBase?.expiry_date != null)
                {
                    long obj = ((long)(abusEmbassyRegistrationDocument.idoBase.expiry_date.Value - ibusEmbassyRegistration.idoBase.created_date).TotalDays);
                    long expired = ((long)(abusEmbassyRegistrationDocument.idoBase.expiry_date.Value - DateTime.Now.Date).TotalDays);

                    if (obj != null && obj > 0)
                    {
                        abusEmbassyRegistrationDocument.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", obj);
                    }
                    if (expired != null && expired < 0)
                    {
                        abusEmbassyRegistrationDocument.idoBase.str_expiry_comment = string.Format("Expired");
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
                    PortalRegistrationLogic lEmbassyRegistrationLogic = new PortalRegistrationLogic();
                    lentAddress = lEmbassyRegistrationLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveEmbassyRegistration()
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

        public void SaveEmbassyRegistrationAssignedOfficerManualAssign(busEmbassyRegistrationAssignedOfficerHistory abusEmbassyRegistrationAssignedOfficerHistory)
        {
            try
            {
                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase != null &&
              abusEmbassyRegistrationAssignedOfficerHistory != null &&
              abusEmbassyRegistrationAssignedOfficerHistory.idoBase != null &&
              !string.IsNullOrEmpty(abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to))
                {
                    ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
                    ibusEmbassyRegistration.infoMessge = new uMessage();
                    try
                    {
                        bool iblnIsSameAssignedOfficer = IsCurrentlyAssignedUser(abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                        if (!iblnIsSameAssignedOfficer)
                        {
                            busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                            busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                            blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);
                            lbusWorkflowParams.assign_to_user_login_id = abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to;
                            lbusWorkflowParams.workflow_id = ibusEmbassyRegistration.idoBase.work_flow_id;
                            lbusWorkflowParams.workflow_step_id = ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                            lbusWorkflowElementStep = lblWorkflowElementStep.AssignWorkflowstepToUser(lbusWorkflowParams);

                            //lbusWorkflowElementStep = new srvMasterServiceUtility().AssignWorkflowstepToUser(lbusWorkflowParams);
                            InsertEmbassyRegistrationAssignOfficer(lbusWorkflowElementStep);

                            //busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                            //entUser lbusUser = AdminWrapper.GetUserByUserLoginId(abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                            ////SendMailNotification(lbusUser);
                            //ibusEmbassyRegistration.infoMessge = abusEmbassyRegistrationAssignedOfficerHistory.infoMessge;
                            IsAssigedToCurrentOfficer();

                        }
                        else
                        {
                            // "The Embassy Registration was Already assigned to the selected user."
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                            luMessage.errorMsgType = messageType.Error;
                            luMessage.errorMsg = "The Embassy Registration was Already assigned to the selected user.";
                            ibusEmbassyRegistration.errorMsgList.Add(luMessage);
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

        public void SaveEmbassyRegistrationAssignedOfficerSelfAssign(busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory)
        {
            ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
            ibusEmbassyRegistration.infoMessge = new uMessage();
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
                        lbusWorkflowParams.workflow_id = ibusEmbassyRegistration.idoBase.work_flow_id;
                        lbusWorkflowParams.workflow_step_id = ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                        lbusWorkflowElementStep = lblWorkflowElementStep.SelfAssignWorkflowStep(lbusWorkflowParams);
                        InsertEmbassyRegistrationAssignOfficer(lbusWorkflowElementStep);
                        IsAssigedToCurrentOfficer();
                        //if (IsValidAssignedUser(lentUser.UserSerialId))
                        //{
                        //    validationplanstatusflowwithloggeduserforselfassign(ibusEmbassyRegistration.idoBase.status_value);

                        //    if (ibusEmbassyRegistration.errorMsgList == null || ibusEmbassyRegistration.errorMsgList.Count == 0)
                        //    {
                        //        InsertEmbassyRegistrationAssignOfficer(lentUser.UserLoginId);
                        //        entUser lbusUser = AdminWrapper.GetUserByUserLoginId(lentUser.UserLoginId);
                        //        SendMailNotification(lbusUser);

                        //    }
                        //}
                    }
                    else
                    {
                        // "The Embassy Registration was Already assigned to the selected user."
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "The Embassy Registration was Already assigned to the selected user.";
                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);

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
                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory != null &&
                                     ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Count > 0)
                {
                    busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                    if (lbusEmbassyRegistrationAssignedOfficerHistory != null &&
                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase != null && lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to != null)
                    {
                        entUser lcdoLastAsgndUser = AdminWrapper.GetUserByUserLoginId(lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to);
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

        private busEmbassyRegistrationAssignedOfficerHistory GetCurrentAssignedOfficer()
        {
            try
            {
                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Count > 0)
                {
                    return ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.created_date).FirstOrDefault();
                }
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #region Internal
        public void SaveEmbassyRegistrationNotes(busEmbassyRegistrationNotes abusEmbassyRegistrationNotes)
        {
            bool IsValid = true;
            ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
            abusEmbassyRegistrationNotes.errorMsgList = new List<uMessage>();
            ibusEmbassyRegistration.infoMessge = new uMessage();
            try
            {
                abusEmbassyRegistrationNotes.idoBase.embassy_registration_id = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                abusEmbassyRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                abusEmbassyRegistrationNotes.idoBase.entered_date = DateTime.Now;

                if (abusEmbassyRegistrationNotes.idoBase.status_value != ibusEmbassyRegistration.idoBase.status_value)
                {
                    validationEmbassyRegistrationstatusflow(abusEmbassyRegistrationNotes.idoBase.status_value);
                    validationEmbassyRegistrationstatusflowwithloggeduser(abusEmbassyRegistrationNotes.idoBase.status_value);
                    UpdateEmbassyRegistrationApplicationStatus(abusEmbassyRegistrationNotes);
                    if (ibusEmbassyRegistration.errorMsgList == null || ibusEmbassyRegistration.errorMsgList.Count == 0)
                    {
                        ibusEmbassyRegistration.idoBase.status_value = abusEmbassyRegistrationNotes.idoBase.status_value;
                        blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(ibusEmbassyRegistration);
                        lblEmbassyRegistration.SaveEmbassyRegistration();
                        //AssignAndSendMailNotification();
                        //IsAssigedToCurrentOfficer();
                        busWorkflowElementStepInformation lbusWorkflowElementStepInformation = CompleteWorkflowElementStep();
                        InsertEmbassyRegistrationAssignOfficer(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep);
                        InsertEmbassyRegistrationEmailHistory(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep.ilstbusWorkflowElementStepEmailHistory.LastOrDefault());
                    }
                }
                blEmbassyRegistrationNotes lblEmbassyRegistrationNotes = new blEmbassyRegistrationNotes(abusEmbassyRegistrationNotes);
                lblEmbassyRegistrationNotes.SaveEmbassyRegistrationNotes();

                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes == null)
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes = new List<busEmbassyRegistrationNotes>();
                ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.Add(abusEmbassyRegistrationNotes);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void validationEmbassyRegistrationstatusflow(string movestatus)
        {
            try
            {
                if (movestatus != null)
                {
                    //“EmbassyRegistration Status can only be moved to "Pending Approval" or cancelled from "Pending Verification.”
                    if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Pending_Verification
                      && (movestatus != EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5741);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "EmbassyRegistration Status can only be moved to Pending Approval or cancelled from Pending Verification.";
                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                    }

                    //“EmbassyRegistration Status can only be moved to "Approved " or Rejected from "Pending Approval.”
                    else if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval
                      && (movestatus != EmbassyRegistrationConstants.ApplicationStatus.Approved
                            && movestatus != EmbassyRegistrationConstants.ApplicationStatus.Rejected
                            ))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "EmbassyRegistration Status can only be moved to Approved  or Rejected from Pending Approval.";
                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                    }
                    //“EmbassyRegistration Status cannot be changed from Approved.”
                    else if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Approved
                      && movestatus != EmbassyRegistrationConstants.ApplicationStatus.Approved)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "EmbassyRegistration Status can only be moved to Approved  or Rejected from Pending Approval.";

                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                    }

                    //“EmbassyRegistration Status cannot be changed from Rejected.”
                    else if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Rejected
                      && movestatus != EmbassyRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "EmbassyRegistration Status cannot be changed from Rejected.";

                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void validationEmbassyRegistrationstatusflowwithloggeduser(string movestatus)
        {
            try
            {
                entUser lentUser = new entUser();
                lentUser = AdminWrapper.GetUserByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);

                lentUser = AdminWrapper.GetUserByUserSerialId(lentUser.UserSerialId);

                if (lentUser != null)
                {
                    if (ibusEmbassyRegistration.idoBase.iOldColumnValues != null &&
               ibusEmbassyRegistration.idoBase.iOldColumnValues.Count > 0)
                    {
                        iPreviousStatusValue = Convert.ToString(ApplicationWrapper.GetOldColumnValue(ibusEmbassyRegistration.idoBase.iOldColumnValues["STATUS_VALUE"]));

                        if (iPreviousStatusValue != null && ibusEmbassyRegistration.userInfo != null)
                        {
                            entUserGroup lentUserGroup = new entUserGroup();

                            if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Pending_Verification)
                            {
                                lentUserGroup = GetUsergroupfromGroupList(lentUser, EmbassyRegistrationConstants.ApplicationGroups.EmbassyRegistrationVerificationGrp);

                                if (lentUserGroup != null)
                                {
                                    //“A logged-in user is not allowed to change the status as the user is not in a configured group.”
                                    if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Pending_Verification
                                      && (movestatus == EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval)
                                      && lentUserGroup.StrGroupName != EmbassyRegistrationConstants.ApplicationGroups.EmbassyRegistrationVerificationGrp)
                                    {
                                        uMessage luMessage = new uMessage();
                                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5746);
                                        luMessage.errorMsgType = messageType.Error;
                                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                                    }

                                }
                            }

                            if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval)
                            {
                                lentUserGroup = GetUsergroupfromGroupList(lentUser, EmbassyRegistrationConstants.ApplicationGroups.EmbassyRegistrationApprovalGrp);

                                if (lentUserGroup != null)
                                {
                                    //“A logged-in user is not allowed to change the status as the user is not in a configured group.”
                                    if ((ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval)
                                      && (movestatus == EmbassyRegistrationConstants.ApplicationStatus.Approved
                                            && movestatus == EmbassyRegistrationConstants.ApplicationStatus.Rejected
                                            )
                                      && lentUserGroup.StrGroupName != EmbassyRegistrationConstants.ApplicationGroups.EmbassyRegistrationApprovalGrp)
                                    {
                                        uMessage luMessage = new uMessage();
                                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5746);
                                        luMessage.errorMsgType = messageType.Error;
                                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);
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

        private void InsertEmbassyRegistrationEmailHistory(busWorkflowElementStepEmailHistory lbusWorkflowElementStepEmailHistory)
        {
            try
            {
                if (lbusWorkflowElementStepEmailHistory != null)
                {
                    busEmbassyRegistrationEmailHistory lbusEmbassyRegistrationEmailHistory = new busEmbassyRegistrationEmailHistory();
                    lbusEmbassyRegistrationEmailHistory.idoBase.embassy_registration_id = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                    lbusEmbassyRegistrationEmailHistory.idoBase.email_tracking_id = lbusWorkflowElementStepEmailHistory.idoBase.communication_tracking_id;
                    lbusEmbassyRegistrationEmailHistory.idoBase.status_value = ibusEmbassyRegistration.idoBase.status_value;
                    lbusEmbassyRegistrationEmailHistory.idoBase.sent_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                    lbusEmbassyRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                    lbusEmbassyRegistrationEmailHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                    blEmbassyRegistrationEmailHistory lblEmbassyRegistrationEmailHistory = new blEmbassyRegistrationEmailHistory(lbusEmbassyRegistrationEmailHistory);
                    lblEmbassyRegistrationEmailHistory.SaveEmbassyRegistrationEmailHistory();

                    if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory == null)
                    {
                        ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory = new List<busEmbassyRegistrationEmailHistory>();
                    }
                    if (lbusEmbassyRegistrationEmailHistory.idoBase.embassy_registration_email_history_id > 0)
                    {
                        ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory.Add(lbusEmbassyRegistrationEmailHistory);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void InsertEmbassyRegistrationAssignOfficer(busWorkflowElementStep abusWorkflowElementStep)
        {
            try
            {
                if (ibusEmbassyRegistration.ibusWorkflow != null && ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep != null)
                {
                    if (abusWorkflowElementStep.idoBase.element_type_value == "STEP")
                    {
                        busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = new busEmbassyRegistrationAssignedOfficerHistory();
                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to = abusWorkflowElementStep.idoBase.assigned_to;
                        lbusEmbassyRegistrationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.embassy_registration_id = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.status_value = ibusEmbassyRegistration.idoBase.status_value;
                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_date = abusWorkflowElementStep.idoBase.assigned_date_time;

                        blEmbassyRegistrationAssignedOfficerHistory lblEmbassyRegistrationAssignedOfficerHistory = new blEmbassyRegistrationAssignedOfficerHistory(lbusEmbassyRegistrationAssignedOfficerHistory);
                        lblEmbassyRegistrationAssignedOfficerHistory.SaveAssignedOfficerHistory();

                        UpdateAssignOfficerInList(lbusEmbassyRegistrationAssignedOfficerHistory);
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

        private void UpdateAssignOfficerInList(busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory)
        {
            try
            {
                lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by);

                lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory == null)
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory = new List<busEmbassyRegistrationAssignedOfficerHistory>();

                ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Add(lbusEmbassyRegistrationAssignedOfficerHistory);
                ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory = ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.embassy_registration_assigned_officer_history_id).ToList();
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
                lbusWorkflowParams.workflow_id = ibusEmbassyRegistration.idoBase.work_flow_id;
                lbusWorkflowParams.workflow_step_id = ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                lbusWorkflowParams.ibusBaseApplication = ibusEmbassyRegistration;
                lbusWorkflowElementStepInformation = lblWorkflow.CompleteWorkflowElementStep(lbusWorkflowParams);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusWorkflowElementStepInformation;
        }

        private void UpdateEmbassyRegistrationApplicationStatus(busEmbassyRegistrationNotes abusEmbassyRegistrationNotes)
        {
            ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
            ibusEmbassyRegistration.infoMessge = new uMessage();
            try
            {
                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase != null &&
                    ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    switch (abusEmbassyRegistrationNotes.idoBase.status_value)
                    {
                        case EmbassyRegistrationConstants.ApplicationStatus.Pending_Approval:
                            SubmitEmbassyRegistrationForApproval();
                            break;
                        case EmbassyRegistrationConstants.ApplicationStatus.Approved:
                            ApproveEmbassyRegistration();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ApproveEmbassyRegistration()
        {
            try
            {
                if (ibusEmbassyRegistration.errorMsgList == null ||
                       ibusEmbassyRegistration.errorMsgList.Count == 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage = ibusEmbassyRegistration.infoMessge;
                    GenerateEmbassy();
                    ibusEmbassyRegistration.infoMessge = luMessage;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void GenerateEmbassy()
        {
            try
            {
                busEmbassy lbusEmbassy = SaveEmbassy();
                SaveEmbassyContact(lbusEmbassy);
                SaveEmbassyDocument(lbusEmbassy);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveEmbassyDocument(busEmbassy lbusEmbassy)
        {
            try
            {
                busEmbassyDocuments lbusEmbassyDocuments = null;
                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument.Count > 0)
                {
                    foreach (busEmbassyRegistrationDocument lbusEmbassyRegistrationDocument in ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument)
                    {
                        if (lbusEmbassyRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            cdoEmbassyDocuments lcdoEmbassyDocuments = dlBase.Select<cdoEmbassyDocuments>(
                                new string[] { "DOCUMENT_TYPE_VALUE", "AGENT_ID" }, new string[] { "=", "=" },
                                new object[] { lbusEmbassyRegistrationDocument.idoBase.document_type_value, lbusEmbassy.idoBase.embassy_id }).FirstOrDefault();
                            if (lcdoEmbassyDocuments == null)
                            {
                                lbusEmbassyDocuments = new busEmbassyDocuments();
                            }
                            else
                            {
                                lbusEmbassyDocuments = new busEmbassyDocuments();
                                lbusEmbassyDocuments.idoBase = lcdoEmbassyDocuments;
                            }
                            if (lbusEmbassyDocuments.idoBase != null && lbusEmbassy.idoBase != null)
                            {
                                lbusEmbassyDocuments.idoBase.embassy_id = lbusEmbassy.idoBase.embassy_id;
                                lbusEmbassyDocuments.idoBase.dms_ref_no = lbusEmbassyRegistrationDocument.idoBase.dms_ref_no;
                                lbusEmbassyDocuments.idoBase.document_file_id = lbusEmbassyRegistrationDocument.idoBase.document_file_id;
                                lbusEmbassyDocuments.idoBase.document_type_value = lbusEmbassyRegistrationDocument.idoBase.document_type_value;
                                lbusEmbassyDocuments.idoBase.is_mandatory = lbusEmbassyRegistrationDocument.idoBase.is_mandatory;
                                lbusEmbassyDocuments.userInfo = DBInfo.iDBInfo.iUserInfo;
                                lbusEmbassyDocuments.idoBase.uploaded_date = lbusEmbassyRegistrationDocument.idoBase.uploaded_date;

                                blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(lbusEmbassyDocuments);
                                lblEmbassyDocuments.SaveEmbassyDocument();

                                //      blEmbassyRegistrationDocumentFile lblEmbassyRegistrationDocumentFile
                                //= new blEmbassyRegistrationDocumentFile(lbusEmbassyRegistrationDocuments.ientMemberDocumentFile);
                                //      lbusEmbassyRegistrationDocuments.ientMemberDocumentFile = lblEmbassyRegistrationDocumentFile.SaveAndWriteDocumentFile(
                                //          ibusEmbassyRegistration.ibusMember.idoBase.member_id);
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

        private void SaveEmbassyContact(busEmbassy lbusEmbassy)
        {
            try
            {
                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts.Count > 0)
                {
                    List<busEmbassyContacts> lstbusEmbassyContacts = new List<busEmbassyContacts>();

                    foreach (var obj in ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts)
                    {
                        busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
                        lbusEmbassyContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusEmbassyContacts.idoBase.embassy_id = lbusEmbassy.idoBase.embassy_id;
                        lbusEmbassyContacts.idoBase.contact_first_name = obj.idoBase.contact_first_name;
                        lbusEmbassyContacts.idoBase.contact_sur_name = obj.idoBase.contact_sur_name;
                        lbusEmbassyContacts.idoBase.contact_mail_id = obj.idoBase.contact_mail_id;
                        lbusEmbassyContacts.idoBase.contact_phone_number = obj.idoBase.contact_phone_number;
                        lbusEmbassyContacts.idoBase.status_value = MasterConstants.common.ActiveStatus;
                        lbusEmbassyContacts.idoBase.status_value = MasterConstants.common.ActiveStatus;
                        lbusEmbassyContacts.idoBase.contact_type_value = MasterConstants.common.Contact_Type_Admin;
                        lbusEmbassyContacts.idoBase.effective_date = DateTime.Now;

                        blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);

                        if (obj.ientAddress != null)
                        {
                            lbusEmbassyContacts.ientAddress = obj.ientAddress;
                            new srvMasterServiceUtility().SaveAddress(lbusEmbassyContacts.ientAddress);
                            lbusEmbassyContacts.idoBase.address_id = lbusEmbassyContacts.ientAddress.AddressId;
                        }
                        lblEmbassyContacts.Save();

                        if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase.embassy_contact_id > 0)
                        {
                            lstbusEmbassyContacts.Add(lbusEmbassyContacts);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private busEmbassy SaveEmbassy()
        {
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                if (ibusEmbassyRegistration.idoBase != null && ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                    lbusEmbassy.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusEmbassy.idoBase.reference_id = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                    lbusEmbassy.idoBase.organization_name = ibusEmbassyRegistration.idoBase.organization_name;
                    lbusEmbassy.idoBase.organization_type_value = ibusEmbassyRegistration.idoBase.organization_type_value;
                    lbusEmbassy.idoBase.industry_type_value = ibusEmbassyRegistration.idoBase.industry_type_value;
                    lbusEmbassy.idoBase.email_id = ibusEmbassyRegistration.idoBase.email_id;
                    lbusEmbassy.idoBase.contact_number = ibusEmbassyRegistration.idoBase.contact_number;
                    lbusEmbassy.idoBase.registration_date = ibusEmbassyRegistration.idoBase.registration_date;
                    lbusEmbassy.idoBase.embassy_no = lblEmbassy.GenerateEmbassyNo();

                    if (lbusEmbassy?.idoBase?.embassy_no != null)
                        ibusEmbassyRegistration.idoBase.embassy_no = lbusEmbassy.idoBase.embassy_no;

                    if (ibusEmbassyRegistration?.ientAddress != null)
                    {
                        lbusEmbassy.ientAddress = ibusEmbassyRegistration.ientAddress;
                        new srvMasterServiceUtility().SaveAddress(lbusEmbassy.ientAddress);
                        lbusEmbassy.idoBase.address_id = lbusEmbassy.ientAddress.AddressId;
                    }
                    lblEmbassy.Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusEmbassy;
        }

        private void SubmitEmbassyRegistrationForApproval()
        {
            try
            {
                if (ibusEmbassyRegistration.errorMsgList == null)
                    ibusEmbassyRegistration.errorMsgList = new List<uMessage>();

                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase != null)
                {
                    if (ibusEmbassyRegistration.errorMsgList == null || ibusEmbassyRegistration.errorMsgList.Count == 0)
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

        public void CheckIfEmbassyEmailAlreadyExists()
        {
            try
            {           
                string quert = @"select * from APP_EMBASSY_REGISTRATION with(nolock) where EMAIL_ID = @EMAIL_ID and EMBASSY_REGISTRATION_ID != @EMBASSY_REGISTRATION_ID
                                and STATUS_VALUE not in ('REJEC')";

                busEmbassyRegistration lbusEmbassyRegistration = dlBase.Select<busEmbassyRegistration>(
                    quert,
                   new string[] { "@EMAIL_ID", "@EMBASSY_REGISTRATION_ID" },
                    new object[] { ibusEmbassyRegistration.idoBase.email_id, ibusEmbassyRegistration.idoBase.embassy_registration_id }
                   ).FirstOrDefault();

                if (lbusEmbassyRegistration != null && lbusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistration.errorMsgList == null)
                        ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4502);// Entered Email already used by another Embassy.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckIfEmbassyMobileAlreadyExists()
        {
            try
            {
                //cdoEmbassyRegistration lcdoEmbassyRegistration = dlBase.Select<cdoEmbassyRegistration>(
                //        new string[] { "CONTACT_NUMBER", "AGENT_REGISTRATION_ID" },
                //        new string[] { "=", "!=" },
                //        new object[] { ibusEmbassyRegistration.idoBase.contact_number, ibusEmbassyRegistration.idoBase.embassy_registration_id }
                //        ).FirstOrDefault();

                string quert = @"select * from APP_AGENT_REGISTRATION with(nolock) where CONTACT_NUMBER = @CONTACT_NUMBER and AGENT_REGISTRATION_ID != @AGENT_REGISTRATION_ID
                                and STATUS_VALUE not in ('REJEC')";

                busEmbassyRegistration lcdoEmbassyRegistration = dlBase.Select<busEmbassyRegistration>(
                    quert,
                   new string[] { "@CONTACT_NUMBER", "@AGENT_REGISTRATION_ID" },
                    new object[] { ibusEmbassyRegistration.idoBase.contact_number, ibusEmbassyRegistration.idoBase.embassy_registration_id }
                   ).FirstOrDefault();

                if (lcdoEmbassyRegistration != null && lcdoEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistration.errorMsgList == null)
                        ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2501);// Entered Contact Number already used by another Embassy.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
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
                //cdoEmbassyRegistration cdoEmbassyRegistration = dlBase.Select<cdoEmbassyRegistration>(
                //    new string[] { "ORGANIZATION_NAME", "AGENT_REGISTRATION_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmbassyRegistration.idoBase.organization_name, ibusEmbassyRegistration.idoBase.Embassy_registration_id }
                //    ).FirstOrDefault() ;

                string Qruery = @"select * from APP_EMBASSY_REGISTRATION with(nolock) where LOWER(TRIM(ORGANIZATION_NAME)) = @ORGANIZATION_NAME 
                                    and EMBASSY_REGISTRATION_ID != @EMBASSY_REGISTRATION_ID
                                             and STATUS_VALUE not in ('REJEC')";

                cdoEmbassyRegistration lcdoEmbassyRegistration = dlBase.Select<cdoEmbassyRegistration>(
                    Qruery, new string[] { "@ORGANIZATION_NAME", "@EMBASSY_REGISTRATION_ID" },
                    new object[] { ibusEmbassyRegistration.idoBase.organization_name.ToLower().Trim(), ibusEmbassyRegistration.idoBase.embassy_registration_id }
                    ).FirstOrDefault();

                if (lcdoEmbassyRegistration != null && lcdoEmbassyRegistration.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistration.errorMsgList == null)
                        ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2503);//Oragnization Name already Exists
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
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
                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.organization_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2504);//Organization Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2505);//Organization Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2506);//Industry Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }
                else if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.other_industry_type) &&
                    ibusEmbassyRegistration.idoBase.organization_type_value == EmbassyRegistrationConstants.IndustryTypeConstatnt.Other_Industry)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2507);//Other Type Description can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.email_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2508);// Email can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.contact_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2509);// Contact Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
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

                ibusEmbassyRegistration.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusEmbassyRegistration.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusEmbassyRegistration.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusEmbassyRegistration.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusEmbassyRegistration.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusEmbassyRegistration.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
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

                return ibusEmbassyRegistration.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public long SumbitandEmbassyRegistration()
        {
            try
            {
                string DMSFOlderId = "";

                /////Validationg Doc before submitting
                ValidateDocumentsBeforeSubmitting();
                ValidateNationalityIsexsisting();

                ///1. Save Embassybasinc infor
                ///
                if (ibusEmbassyRegistration.errorMsgList != null && ibusEmbassyRegistration.errorMsgList.Count > 0)
                    return 0;

                ibusEmbassyRegistration.idoBase.status_value = EmbassyRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusEmbassyRegistration.idoBase.registration_date = DateTime.Now;
                SaveEmbassyRegistrationBasicInfo();

                if (ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact != null && ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact.idoBase != null)
                    {
                        ///1. Save Contact Info
                        ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact.idoBase.embassy_registration_id = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                        SaveEmbassyRegistrationPrimaryContact(ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact);

                        if (ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact.errorMsgList != null &&
                            ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact.errorMsgList.Count > 0)
                        {
                            if (ibusEmbassyRegistration.errorMsgList == null)
                                ibusEmbassyRegistration.errorMsgList = new List<uMessage>();

                            //ibusEmbassyRegistration.errorMsgList.AddRange(ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact.errorMsgList);
                            return 0;
                        }

                        // ibusEmbassyRegistration.idoBase.Folder_Id = CreateDMSFolderforEmbassyRegistration();

                        //Save();

                    }
                }
                return ibusEmbassyRegistration.idoBase.Folder_Id;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateNationalityIsexsisting()
        {
            try
            {
                if (ibusEmbassyRegistration.idoBase.nationality_value != null)
                {
                    cdoEmbassyRegistration lcdoEmbassyRegistration = dlBase.Select<cdoEmbassyRegistration>(
                                 new string[] { "NATIONALITY_VALUE", "STATUS_VALUE" }, new string[] { "=", "!=" },
                                 new object[] { ibusEmbassyRegistration.idoBase.nationality_value,EmbassyRegistrationConstants.ApplicationStatus.Rejected }).FirstOrDefault();
                    if(lcdoEmbassyRegistration!= null)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4523);//Other Type Description can not be empty
                        luMessage.errorMsg = "The selected country is already registered. Please choose a different country.";
                        luMessage.errorMsgType = messageType.Error;
                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                    }

                    
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ValidateDocumentsBeforeSubmitting()
        {
            try
            {
                if (ibusEmbassyRegistration.errorMsgList == null)
                    ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument.Count > 0)
                {
                    DataSet ldtset = MasterUtility.LoadConfigsandMetadataListfromConfigId(EmbassyRegistrationConstants.EmbassyRegistration.document_type_id);

                    List<cdoConfigValue> lcdolist = GetList<cdoConfigValue>(ldtset.Tables[0]).ToList();
                    List<cdoConfigMetaData> lcdoMeta = GetList<cdoConfigMetaData>(ldtset.Tables[1]).ToList();

                    foreach (busEmbassyRegistrationDocument lbudoc in ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument)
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
                                        ibusEmbassyRegistration.errorMsgList.Add(msg);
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


        public void SaveEmbassyRegistrationBasicInfo()
        {
            try
            {
                ValidateMandatoryFields();
                CheckEnderedEmbassydetailAlreadyinSystem();

                if (ibusEmbassyRegistration.errorMsgList == null || ibusEmbassyRegistration.errorMsgList.Count == 0)
                {
                    ibusEmbassyRegistration.idoBase.registration_ref_no = GenerateEmbassyRegistrationReferenceNO();

                    Save();

                    if (ibusEmbassyRegistration.ientAddress != null)
                    {
                        SaveEmbassyRegistrationAddress();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
        }

        private void CheckEnderedEmbassydetailAlreadyinSystem()
        {
            try
            {
                if (ibusEmbassyRegistration.errorMsgList == null || ibusEmbassyRegistration.errorMsgList.Count == 0)
                {
                    CheckIfOrganizationNameAlreadyExists();

                    CheckIfEmbassyEmailAlreadyExists();

                    // CheckIfEmbassyMobileAlreadyExists();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        static object _RefNoNoLock = new object();
        private string GenerateEmbassyRegistrationReferenceNO()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusEmbassyRegistration.idoBase.registration_ref_no))
                {
                    DataSet dt = dlBase.SelectSP(EmbassyRegistrationConstants.SP.RefNo_SP, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { EmbassyRegistrationConstants.ReferenceNoConst.RefNo_Config_ID, EmbassyRegistrationConstants.ReferenceNoConst.RefNo_Config_Constatnt, EmbassyRegistrationConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusEmbassyRegistration.idoBase.registration_ref_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusEmbassyRegistration.idoBase.registration_ref_no;
            }
        }

        private void SaveEmbassyRegistrationAddress()
        {
            try
            {
                if (ibusEmbassyRegistration.idoBase != null && ibusEmbassyRegistration.idoBase.embassy_registration_id > 0 &&
                    ibusEmbassyRegistration.ientAddress != null)
                {
                    ibusEmbassyRegistration.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusEmbassyRegistration.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Embassy_Registration;
                    ibusEmbassyRegistration.ientAddress = SaveAddress();

                    if (ibusEmbassyRegistration.ientAddress != null && ibusEmbassyRegistration.ientAddress.AddressId > 0 &&
                        ibusEmbassyRegistration.ientAddress.UpdateSeq == 0)
                    {
                        ibusEmbassyRegistration.idoBase.address_id = ibusEmbassyRegistration.ientAddress.AddressId;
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
                if (ibusEmbassyRegistration.ientAddress != null)
                {
                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusEmbassyRegistration.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusEmbassyRegistration.ientAddress);

                }

                return ibusEmbassyRegistration.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveEmbassyRegistrationPrimaryContact(busEmbassyRegistrationContacts lbusEmbassyRegistrationContacts)
        {
            try
            {
                if (lbusEmbassyRegistrationContacts != null && lbusEmbassyRegistrationContacts.idoBase != null &&
                    lbusEmbassyRegistrationContacts.idoBase.embassy_registration_id > 0)
                {

                    blEmbassyRegistrationContact lblEmbassyRegistrationContacts = new blEmbassyRegistrationContact(lbusEmbassyRegistrationContacts);
                    lblEmbassyRegistrationContacts.SaveEmbassyRegistrationPrimaryContact();
                    if (lbusEmbassyRegistrationContacts.errorMsgList != null && lbusEmbassyRegistrationContacts.errorMsgList.Count > 0)
                    {
                        ibusEmbassyRegistration.errorMsgList.AddRange(lbusEmbassyRegistrationContacts.errorMsgList);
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



        public void UpdateRegistrationtoVerificationAndWorkflow()
        {
            try
            {
                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase != null && ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    Open();
                    ibusEmbassyRegistration.idoBase.status_value = EmbassyRegistrationConstants.ApplicationStatus.Pending_Verification;
                    Save();
                    InitiateWorkflow();
                    SendEmailToEmbassyInThread();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void SendEmailToEmbassyInThread()
        {
            try
            {
                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => blEmbassyRegistrationEmail.SendEmailToembassyContactforSubmmission(ibusEmbassyRegistration.userInfo, ibusEmbassyRegistration)));
                SecondThread.IsBackground = true;
                SecondThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToEmbassy(UserInfo aUserInfo, busEmbassyRegistration abusEmbassyRegistration)
        {
            try
            {
                List<string> paramerters = GetParametersForEmail(abusEmbassyRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusEmbassyRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.EmbassyApplicationSubmittedMail, aUserInfo);
                InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmbassyRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmail(busEmbassyRegistration abusEmbassyRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusEmbassyRegistration.idoBase.organization_name);
                lstparamerters.Add(abusEmbassyRegistration.idoBase.registration_ref_no);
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

        internal void InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(cdoCommunicationTracking acdoCommunicationTracking, UserInfo aUserInfo, busEmbassyRegistration abusEmbassyRegistration)
        {
            try
            {
                if (acdoCommunicationTracking != null)
                {
                    busEmbassyRegistrationEmailHistory lbusEmbassyRegistrationEmailHistory = new busEmbassyRegistrationEmailHistory();
                    if (aUserInfo == null)
                    {
                        aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    }
                    lbusEmbassyRegistrationEmailHistory.userInfo = aUserInfo;
                    lbusEmbassyRegistrationEmailHistory.idoBase.embassy_registration_id = abusEmbassyRegistration.idoBase.embassy_registration_id;
                    lbusEmbassyRegistrationEmailHistory.idoBase.email_tracking_id = acdoCommunicationTracking.communication_tracking_id;
                    lbusEmbassyRegistrationEmailHistory.idoBase.sent_by = aUserInfo.userLoginID;
                    lbusEmbassyRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                    lbusEmbassyRegistrationEmailHistory.idoBase.status_value = abusEmbassyRegistration.idoBase.status_value;
                    blEmbassyRegistrationEmailHistory lblEmbassyRegistrationEmailHistory = new blEmbassyRegistrationEmailHistory(lbusEmbassyRegistrationEmailHistory);
                    lblEmbassyRegistrationEmailHistory.SaveEmbassyRegistrationEmailHistory();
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
                if (ibusEmbassyRegistration.idoBase.work_flow_id == 0)
                {
                    busWorkflow lbusWorkflow = new busWorkflow();
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    blWorkflow lblWorkflow = new blWorkflow(lbusWorkflow);
                    lbusWorkflowParams.workflow_template_guid = AdminWrapper.GetMetadataValueBasedOnMetadataName(EmbassyRegistrationConstants.Workflow_Configuration.Config_Id, EmbassyRegistrationConstants.Workflow_Configuration.Constant, EmbassyRegistrationConstants.Workflow_Configuration.Workflow_Template_MetadataName);
                    //lbusWorkflowParams.workflow_template_guid = "8559ca84-ed2d-4155-8027-24f1b833d0b6";
                    lbusWorkflowParams.source_ref_value = EmbassyRegistrationConstants.Workflow_Configuration.Constant;
                    lbusWorkflowParams.source_ref_id = EmbassyRegistrationConstants.Workflow_Configuration.Config_Id;
                    lbusWorkflowParams.source_primary_key = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                    lbusWorkflowParams.source_ref_no = ibusEmbassyRegistration.idoBase.registration_ref_no;
                    lbusWorkflowParams.assignToInitiator = false;
                    lbusWorkflowParams.assignByWorkLoad = true;
                    lbusWorkflowParams.userInfo = ibusEmbassyRegistration.userInfo;
                    ibusEmbassyRegistration.ibusWorkflow = lblWorkflow.InitiateWorkflow(lbusWorkflowParams);
                    ibusEmbassyRegistration.idoBase.work_flow_id = lbusWorkflow.idoBase.workflow_id;
                    new blBase(ibusEmbassyRegistration).Save();

                    InsertEmbassyRegistrationAssignOfficer(ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep);

                    InsertEmbassyRegistrationEmailHistory(ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.ibusWorkflowElementStepEmailHistory);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public entStringData3 CheckEmbassyRegistrationStatusCheck(string data)
        {
            try
            {
                entStringData3 lentStringData3 = new entStringData3();
                if (!string.IsNullOrWhiteSpace(data))
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_GenerateEmbassyRegistrationStatusInfo",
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
        public void CreateNewEmbassyRegistration()
        {
            if (ibusEmbassyRegistration != null)
            {
                ibusEmbassyRegistration.idoBase.status_value = EmbassyRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusEmbassyRegistration.idoBase.registration_printed = MasterConstants.NoConst;
                iDLBase.UpdateConfigValueDescription();
            }
        }

        public byte[] PrintSumbittedEmbassyRegistrationApplication()
        {
            byte[] byteResult = null;
            try
            {
                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    Open();
                    LoadEmbassyRegistrationChildDetails();
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory = new List<busEmbassyRegistrationAssignedOfficerHistory>();
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory = new List<busEmbassyRegistrationStatusHistory>();
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes = new List<busEmbassyRegistrationNotes>();
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory = new List<busEmbassyRegistrationEmailHistory>();
                    using (ExternalTemplateService lExternalTemplateService = new ExternalTemplateService())
                    {
                        byteResult = lExternalTemplateService.PrintAppliedEmbassyRegisteredApplication(ibusEmbassyRegistration);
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
