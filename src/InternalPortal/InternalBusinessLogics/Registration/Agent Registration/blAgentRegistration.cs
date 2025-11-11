using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DMSRestAPIIntegration;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Galaxy.Workflow.Runtime;
using InternalBusinessLogics;
using InternalServiceLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentRegistration : blBase
    {
        public blAgentRegistration(busAgentRegistration abusAgentRegistration) : base(abusAgentRegistration)
        {
            ibusAgentRegistration = abusAgentRegistration;
            iDLBase = new dlBase(abusAgentRegistration.idoBase);
        }

        public string iPreviousStatusValue = string.Empty;

        [DataMember]
        public busAgentRegistration ibusAgentRegistration { get; private set; }
        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusAgentRegistration.idoBase.iOldColumnValues != null && ibusAgentRegistration.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousStatusValue = ibusAgentRegistration.idoBase.iOldColumnValues["STATUS_VALUE"].ToString();
            }
            ApplicationWrapper.SetUserInfo();
            return ibusAgentRegistration;
        }

        public override busBase AfterSave()
        {
            try
            {
                if (ibusAgentRegistration.idoBase.work_flow_id > 0)
                {
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                    lbusWorkflowParams.workflow_id = ibusAgentRegistration.idoBase.work_flow_id;
                    blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                    if (ibusAgentRegistration.ibusWorkflow == null)
                        ibusAgentRegistration.ibusWorkflow = new busWorkflow();

                    if (ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                        ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                    ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
                }

                IsAssigedToCurrentOfficer();
                if (DBInfo.iDBInfo.iUserInfo == null)
                    DBInfo.iDBInfo.iUserInfo = ibusAgentRegistration.userInfo;
                ibusAgentRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (iPreviousStatusValue != ibusAgentRegistration.idoBase.status_value)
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
                if (ibusAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory = new busAgentRegistrationAssignedOfficerHistory();
                    if (ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory == null || ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Count == 0)
                    {
                        lbusAgentRegistrationAssignedOfficerHistory =
                         dlBase.Select<busAgentRegistrationAssignedOfficerHistory>(new string[] { "AGENT_REGISTRATION_ID" },
                         new string[] { "=" },
                         new object[] { ibusAgentRegistration.idoBase.agent_registration_id }).OrderByDescending(x => x.idoBase.agent_registration_assigned_officer_history_id).FirstOrDefault();
                    }
                    else if (ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Count > 0)
                    {
                        lbusAgentRegistrationAssignedOfficerHistory = ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.agent_registration_assigned_officer_history_id).FirstOrDefault();
                    }
                    ShowSelfAssingedAndReAssinged(lbusAgentRegistrationAssignedOfficerHistory);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ShowSelfAssingedAndReAssinged(busAgentRegistrationAssignedOfficerHistory? lbusAgentRegistrationAssignedOfficerHistory)
        {
            try
            {
                ibusAgentRegistration.idoBase.bln_show_self_assign_btn = false;
                ibusAgentRegistration.idoBase.bln_show_re_assign_btn = false;
                ibusAgentRegistration.idoBase.bln_is_assigned_officer = false;

                if (ibusAgentRegistration.userInfo == null)
                {
                    ibusAgentRegistration.userInfo = new Galaxy.Common.UserInfo();
                    ApplicationWrapper.SetUserInfo();
                }
                entUserList lentUserList = new entUserList();
                if (lbusAgentRegistrationAssignedOfficerHistory != null && lbusAgentRegistrationAssignedOfficerHistory.idoBase != null && lbusAgentRegistrationAssignedOfficerHistory.idoBase.agent_registration_assigned_officer_history_id > 0)
                {
                    lentUserList = AdminWrapper.GetUsersByConfiguredGroup(
                        AgentRegistrationConstants.ApplicationStatus.Status_Id,
                        ibusAgentRegistration.idoBase.status_value,
                        AgentRegistrationConstants.ApplicationGroups.AgentRegistrationGroup);

                    if (lentUserList.IlstUser != null && lentUserList.IlstUser.Count > 0)
                    {
                        if (lentUserList.IlstUser.Any(x => x.UserLoginId == DBInfo.iDBInfo.iUserInfo.userLoginID))
                        {
                            entUser lbusUser = lentUserList.IlstUser.Where(x => x.UserLoginId == DBInfo.iDBInfo.iUserInfo.userLoginID).FirstOrDefault();
                            if (lbusUser != null)
                            {
                                // ReAssign
                                if (lbusUser.UserLoginId == lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to)
                                {
                                    ibusAgentRegistration.idoBase.full_access = true;
                                    ibusAgentRegistration.idoBase.bln_show_re_assign_btn = true;
                                    ibusAgentRegistration.idoBase.bln_is_assigned_officer = true;
                                }

                                // Self Assign
                                else
                                {
                                    ibusAgentRegistration.idoBase.full_access = false;
                                    ibusAgentRegistration.idoBase.bln_show_self_assign_btn = true;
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


        private void UpdateStatusHistory()
        {
            try
            {
                if (ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory != null && ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.Count > 0)
                {
                    busAgentRegistrationStatusHistory llbusAgentRegistrationStatusHistory = ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.OrderByDescending(x => x.idoBase.agent_registration_status_history_id).FirstOrDefault();
                    int index = ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.IndexOf(llbusAgentRegistrationStatusHistory);
                    if (ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory != null && ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Count > 0)
                    {
                        busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory = ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Where(x => x.idoBase.status_value == llbusAgentRegistrationStatusHistory.idoBase.status_value).OrderByDescending(x => x.idoBase.agent_registration_assigned_officer_history_id).FirstOrDefault();
                        if (lbusAgentRegistrationAssignedOfficerHistory != null && lbusAgentRegistrationAssignedOfficerHistory.idoBase != null)
                        {
                            llbusAgentRegistrationStatusHistory.idoBase.tat_in_hours = Convert.ToDecimal(lbusAgentRegistrationAssignedOfficerHistory.idoBase.tat);
                            llbusAgentRegistrationStatusHistory.idoBase.worked_tat_in_days = lbusAgentRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_days;
                            llbusAgentRegistrationStatusHistory.idoBase.worked_tat_in_hours = lbusAgentRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_hours;
                            llbusAgentRegistrationStatusHistory.idoBase.worked_tat_in_minutes = lbusAgentRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_minutes;
                            blAgentRegistrationStatusHistory llblAgentRegistrationStatusHistory = new blAgentRegistrationStatusHistory(llbusAgentRegistrationStatusHistory);
                            llblAgentRegistrationStatusHistory.Save();
                            ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory[index] = llbusAgentRegistrationStatusHistory;
                        }
                    }
                }
                busAgentRegistrationStatusHistory lbusAgentRegistrationStatusHistory = new busAgentRegistrationStatusHistory();
                lbusAgentRegistrationStatusHistory.userInfo = ibusAgentRegistration.userInfo;
                lbusAgentRegistrationStatusHistory.idoBase.agent_registration_id = ibusAgentRegistration.idoBase.agent_registration_id;
                lbusAgentRegistrationStatusHistory.idoBase.status_id = ibusAgentRegistration.idoBase.status_id;
                lbusAgentRegistrationStatusHistory.idoBase.status_value = ibusAgentRegistration.idoBase.status_value;
                lbusAgentRegistrationStatusHistory.idoBase.changed_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                lbusAgentRegistrationStatusHistory.idoBase.changed_date = ibusAgentRegistration.idoBase.modified_date;
                lbusAgentRegistrationStatusHistory.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);
                blAgentRegistrationStatusHistory lblAgentRegistrationStatusHistory = new blAgentRegistrationStatusHistory(lbusAgentRegistrationStatusHistory);
                lblAgentRegistrationStatusHistory.SaveStatusHistory();

                if (ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory == null)
                    ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory = new List<busAgentRegistrationStatusHistory>();

                ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.Add(lbusAgentRegistrationStatusHistory);


                ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.Reverse();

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

                if (ibusAgentRegistration != null && ibusAgentRegistration.idoBase != null &&
                    ibusAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    if (ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory != null &&
                        ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.Count > 0)
                    {
                        busAgentRegistrationStatusHistory lbusAgentRegistrationStatusHistory =
                           ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.OrderByDescending(date => date.idoBase.created_date).FirstOrDefault();
                        if (lbusAgentRegistrationStatusHistory != null && lbusAgentRegistrationStatusHistory.idoBase != null)
                        {
                            if (lbusAgentRegistrationStatusHistory.idoBase.created_by ==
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


        public void LoadAgentRegistrationWithAllChilds()
        {
            try
            {

                if (ibusAgentRegistration.errorMsgList == null)
                    ibusAgentRegistration.errorMsgList = new List<uMessage>();

                if (ibusAgentRegistration != null && ibusAgentRegistration.idoBase != null &&
                    ibusAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    Open();
                    LoadAgentRegistrationChildDetails();
                    LoadWorkflowandStep();
                    CalculateApplicationElapsedDays();
                    IsAssigedToCurrentOfficer();

                }
                else
                {
                    uMessage luMessage = new uMessage();
                    //luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5701);
                    luMessage.errorMsgType = messageType.Error;
                    luMessage.errorMsg = "Agent Registration Id can not be empty";
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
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
                if (ibusAgentRegistration.idoBase.status_value != AgentRegistrationConstants.ApplicationStatus.Approved)
                {
                    if (ibusAgentRegistration.idoBase.registration_date != null)
                    {
                        long obj = ((long)(DateTime.Now - ibusAgentRegistration.idoBase.registration_date).TotalDays);
                        //8 Elappsed day configured
                        long ElapsedDay = 8 - obj;
                        ibusAgentRegistration.idoBase.str_expiry_comment = string.Format("{0} Days More", ElapsedDay);
                    }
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
                lbusWorkflowParams.workflow_id = ibusAgentRegistration.idoBase.work_flow_id;
                blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                if (ibusAgentRegistration.ibusWorkflow == null)
                    ibusAgentRegistration.ibusWorkflow = new busWorkflow();

                if (ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                    ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void LoadAgentRegistrationChildDetails()
        {
            try
            {
                if (ibusAgentRegistration != null && ibusAgentRegistration.idoBase != null && ibusAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_GetAllAgentRegistrationApplicationChild", new string[] { "@Agent_Registration_Id" },
                        new object[] { ibusAgentRegistration.idoBase.agent_registration_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory = blBase.GetList<busAgentRegistrationStatusHistory>(ldtset.Tables[0]).ToList();
                            if (ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory != null && ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.Count > 0)
                            {
                                for (int i = 0; i < ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.Count; i++)
                                {
                                    DataRow row = ldtset.Tables[0].Rows[i];
                                    ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory[i].idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory[i].idoBase.changed_by);

                                    if (string.IsNullOrWhiteSpace(ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory[i].idoBase.changed_by_full_name))
                                    {
                                        ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory[i].idoBase.changed_by_full_name = ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory[i].idoBase.changed_by;
                                    }
                                }
                                ibusAgentRegistration.ilstbusAgentRegistrationStatusHistory.Reverse();
                            }
                        }

                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            ibusAgentRegistration.ilstbusAgentRegistrationContact = blBase.GetList<busAgentRegistrationContact>(ldtset.Tables[1]).ToList();

                            foreach (busAgentRegistrationContact lbusAgentRegistrationContacts in ibusAgentRegistration.ilstbusAgentRegistrationContact)
                            {
                                lbusAgentRegistrationContacts.ientAddress = LoadAddress(lbusAgentRegistrationContacts.idoBase.address_id);
                            }

                            if (ibusAgentRegistration.ilstbusAgentRegistrationContact != null && ibusAgentRegistration.ilstbusAgentRegistrationContact.Count == 1)
                            {
                                ibusAgentRegistration.ibusAgentRegistrationPrimaryContact = ibusAgentRegistration.ilstbusAgentRegistrationContact[0];
                            }
                        }
                        List<busAgentRegistrationDocumentRejectionReason> lstbusAgentRegistrationDocumentRejectionReason = new List<busAgentRegistrationDocumentRejectionReason>();
                        if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                        {
                            lstbusAgentRegistrationDocumentRejectionReason = blBase.GetList<busAgentRegistrationDocumentRejectionReason>(ldtset.Tables[6]);
                        }

                        List<busAgentRegistrationNotesRejectionReason> lstbusAgentRegistrationNotesRejectionReason = new List<busAgentRegistrationNotesRejectionReason>();
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            lstbusAgentRegistrationNotesRejectionReason = blBase.GetList<busAgentRegistrationNotesRejectionReason>(ldtset.Tables[7]);
                        }
                        if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                        {
                            ibusAgentRegistration.ilstbusAgentRegistrationNotes = blBase.GetList<busAgentRegistrationNotes>(ldtset.Tables[2]).ToList();
                            if (ibusAgentRegistration.ilstbusAgentRegistrationNotes != null && ibusAgentRegistration.ilstbusAgentRegistrationNotes.Count > 0)
                            {
                                foreach (busAgentRegistrationNotes lbusAgentRegistrationNotes in ibusAgentRegistration.ilstbusAgentRegistrationNotes)
                                {
                                    lbusAgentRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusAgentRegistrationNotes.idoBase.entered_by);
                                    if (lstbusAgentRegistrationNotesRejectionReason != null && lstbusAgentRegistrationNotesRejectionReason.Count > 0)
                                    {
                                        lbusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason = lstbusAgentRegistrationNotesRejectionReason.Where(x => x.idoBase.agent_registration_notes_id == lbusAgentRegistrationNotes.idoBase.agent_registration_notes_id).ToList();
                                    }
                                }
                                ibusAgentRegistration.ilstbusAgentRegistrationNotes.Reverse();

                            }
                        }

                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory = blBase.GetList<busAgentRegistrationAssignedOfficerHistory>(ldtset.Tables[3]).ToList();

                            if (ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory != null && ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Count > 0)
                            {
                                foreach (busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory in ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory)
                                {
                                    lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_by);
                                    lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                                    if (string.IsNullOrWhiteSpace(lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name))
                                    {
                                        lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_by;
                                    }
                                }
                                ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Reverse();

                            }

                        }
                        if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                        {
                            List<busAgentRegistrationDocument> lstbusAgentRegistrationDocument = new List<busAgentRegistrationDocument>();
                            ibusAgentRegistration.ilstbusAgentRegistrationDocument = new List<busAgentRegistrationDocument>();

                            lstbusAgentRegistrationDocument = blBase.GetList<busAgentRegistrationDocument>(ldtset.Tables[4]).ToList();

                            if (lstbusAgentRegistrationDocument != null && lstbusAgentRegistrationDocument.Count > 0)
                            {

                                foreach (busAgentRegistrationDocument doc in lstbusAgentRegistrationDocument)
                                {
                                    blAgentRegistrationDocument lblAgentRegistrationDocument = new blAgentRegistrationDocument(doc);
                                    lblAgentRegistrationDocument.LoadAgentRegDocumentFile();
                                    CalculateDocumentExpiryDays(doc);
                                    if (lstbusAgentRegistrationDocumentRejectionReason != null && lstbusAgentRegistrationDocumentRejectionReason.Count > 0)
                                    {
                                        doc.ilstbusAgentRegistrationDocumentRejectionReason = lstbusAgentRegistrationDocumentRejectionReason.Where(x => x.idoBase.agent_registration_document_id == doc.idoBase.agent_registration_document_id).ToList();
                                    }
                                }



                                ibusAgentRegistration.ilstbusAgentRegistrationDocument.AddRange(lstbusAgentRegistrationDocument);
                            }
                        }
                        if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        {
                            ibusAgentRegistration.ilstbusAgentRegistrationEmailHistory = blBase.GetList<busAgentRegistrationEmailHistory>(ldtset.Tables[5]).ToList();
                            if (ibusAgentRegistration.ilstbusAgentRegistrationEmailHistory != null && ibusAgentRegistration.ilstbusAgentRegistrationEmailHistory.Count > 0)
                            {
                                foreach (busAgentRegistrationEmailHistory lbusAgentRegistrationEmailHistory in ibusAgentRegistration.ilstbusAgentRegistrationEmailHistory)
                                {
                                    lbusAgentRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.GetCommunicationTrackingInformationbyCommunicationTrackingId(lbusAgentRegistrationEmailHistory.idoBase.email_tracking_id);
                                }
                            }
                        }

                        if (ibusAgentRegistration.idoBase.address_id > 0)
                        {
                            ibusAgentRegistration.ientAddress = LoadAddress(ibusAgentRegistration.idoBase.address_id);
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


        private void CalculateDocumentExpiryDays(busAgentRegistrationDocument abusAgentRegistrationDocument)
        {
            try
            {
                if (abusAgentRegistrationDocument?.idoBase?.expiry_date != null && ibusAgentRegistration?.idoBase?.registration_date != null)
                {
                    long obj = ((long)(abusAgentRegistrationDocument.idoBase.expiry_date.Value.Date - ibusAgentRegistration.idoBase.registration_date.Date).TotalDays);
                    long Expired = ((long)(abusAgentRegistrationDocument.idoBase.expiry_date.Value.Date - DateTime.Now.Date).TotalDays);

                    if (obj != null && obj > 0)
                    {
                        abusAgentRegistrationDocument.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", obj);
                    }
                    if(Expired<0)
                    {
                        abusAgentRegistrationDocument.idoBase.str_expiry_comment = string.Format("Expired");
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
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentAddress = lInternalServiceLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveAgentRegistration()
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

        public void SaveAgentRegistrationAssignedOfficerManualAssign(busAgentRegistrationAssignedOfficerHistory abusAgentRegistrationAssignedOfficerHistory)
        {
            try
            {
                if (ibusAgentRegistration != null && ibusAgentRegistration.idoBase != null &&
              abusAgentRegistrationAssignedOfficerHistory != null &&
              abusAgentRegistrationAssignedOfficerHistory.idoBase != null &&
              !string.IsNullOrEmpty(abusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to))
                {
                    ibusAgentRegistration.errorMsgList = new List<uMessage>();
                    ibusAgentRegistration.infoMessge = new uMessage();
                    try
                    {
                        bool iblnIsSameAssignedOfficer = IsCurrentlyAssignedUser(abusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                        if (!iblnIsSameAssignedOfficer)
                        {
                            busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                            busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                            blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);
                            lbusWorkflowParams.assign_to_user_login_id = abusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to;
                            lbusWorkflowParams.workflow_id = ibusAgentRegistration.idoBase.work_flow_id;
                            lbusWorkflowParams.workflow_step_id = ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                            lbusWorkflowElementStep = lblWorkflowElementStep.AssignWorkflowstepToUser(lbusWorkflowParams);
                            InsertAgentRegistrationAssignOfficer(lbusWorkflowElementStep, lbusWorkflowElementStep.idoBase.actual_tat_in_minutes);
                            IsAssigedToCurrentOfficer();
                        }
                        else
                        {
                            // "The Agent Registration was Already assigned to the selected user."
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                            luMessage.errorMsgType = messageType.Error;
                            luMessage.errorMsg = "The Agent Registration was Already assigned to the selected user.";
                            ibusAgentRegistration.errorMsgList.Add(luMessage);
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

        public void SaveAgentRegistrationAssignedOfficerSelfAssign(busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory)
        {
            ibusAgentRegistration.errorMsgList = new List<uMessage>();
            ibusAgentRegistration.infoMessge = new uMessage();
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
                        lbusWorkflowParams.workflow_id = ibusAgentRegistration.idoBase.work_flow_id;
                        lbusWorkflowParams.workflow_step_id = ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                        lbusWorkflowElementStep = lblWorkflowElementStep.SelfAssignWorkflowStep(lbusWorkflowParams);
                        InsertAgentRegistrationAssignOfficer(lbusWorkflowElementStep, lbusWorkflowElementStep.idoBase.actual_tat_in_minutes);
                        IsAssigedToCurrentOfficer();
                        //if (IsValidAssignedUser(lentUser.UserSerialId))
                        //{
                        //    validationplanstatusflowwithloggeduserforselfassign(ibusAgentRegistration.idoBase.status_value);

                        //    if (ibusAgentRegistration.errorMsgList == null || ibusAgentRegistration.errorMsgList.Count == 0)
                        //    {
                        //        InsertAgentRegistrationAssignOfficer(lentUser.UserLoginId);
                        //        entUser lbusUser = AdminWrapper.GetUserByUserLoginId(lentUser.UserLoginId);
                        //        SendMailNotification(lbusUser);

                        //    }
                        //}
                    }
                    else
                    {
                        // "The Agent Registration was Already assigned to the selected user."
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "The Agent Registration was Already assigned to the selected user.";
                        ibusAgentRegistration.errorMsgList.Add(luMessage);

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
                if (ibusAgentRegistration != null && ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory != null &&
                                     ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Count > 0)
                {
                    busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                    if (lbusAgentRegistrationAssignedOfficerHistory != null &&
                        lbusAgentRegistrationAssignedOfficerHistory.idoBase != null && lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to != null)
                    {
                        entUser lcdoLastAsgndUser = AdminWrapper.GetUserByUserLoginId(lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to);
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

        private busAgentRegistrationAssignedOfficerHistory GetCurrentAssignedOfficer()
        {
            try
            {
                if (ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory != null && ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Count > 0)
                {
                    return ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.created_date).FirstOrDefault();
                }
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #region Internal
        public void SaveAgentRegistrationNotes(busAgentRegistrationNotes abusAgentRegistrationNotes)
        {
            bool IsValid = true;
            ibusAgentRegistration.errorMsgList = new List<uMessage>();
            abusAgentRegistrationNotes.errorMsgList = new List<uMessage>();
            ibusAgentRegistration.infoMessge = new uMessage();
            try
            {
                abusAgentRegistrationNotes.idoBase.agent_registration_id = ibusAgentRegistration.idoBase.agent_registration_id;
                abusAgentRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                abusAgentRegistrationNotes.idoBase.entered_date = DateTime.Now;

                if (abusAgentRegistrationNotes.idoBase.status_value != ibusAgentRegistration.idoBase.status_value)
                {
                    //validationAgentRegistrationstatusflow(abusAgentRegistrationNotes.idoBase.status_value);
                    validationAgentRegistrationstatusflowwithloggeduser(abusAgentRegistrationNotes.idoBase.status_value);
                    validationAgentRegistrationNotes(abusAgentRegistrationNotes);
                    if (ibusAgentRegistration.errorMsgList == null || ibusAgentRegistration.errorMsgList.Count == 0)
                    {
                        UpdateAgentRegistrationApplicationStatus(abusAgentRegistrationNotes);

                        ibusAgentRegistration.idoBase.status_value = abusAgentRegistrationNotes.idoBase.status_value;
                        if (ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Approved)
                        {
                            ibusAgentRegistration.idoBase.approved_date = DateTime.Now;
                        }
                        //AssignAndSendMailNotification();
                        //IsAssigedToCurrentOfficer();
                        busWorkflowElementStepInformation lbusWorkflowElementStepInformation = CompleteWorkflowElementStep();
                        InsertAgentRegistrationAssignOfficer(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep, lbusWorkflowElementStepInformation.ibusWorkflowElementCompletedStep.idoBase.actual_tat_in_minutes);
                        if (ibusAgentRegistration.idoBase.status_value != AgentRegistrationConstants.ApplicationStatus.Approved && ibusAgentRegistration.idoBase.status_value != AgentRegistrationConstants.ApplicationStatus.Rejected)
                        {
                            InsertAgentRegistrationEmailHistory(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep.ibusWorkflowElementStepEmailHistory);
                        }
                        blAgentRegistration lblAgentRegistration = new blAgentRegistration(ibusAgentRegistration);
                        lblAgentRegistration.SaveAgentRegistration();
                    }
                }
                if (abusAgentRegistrationNotes.userInfo == null)
                {
                    abusAgentRegistrationNotes.userInfo = DBInfo.iDBInfo.iUserInfo;
                }

                if (ibusAgentRegistration.errorMsgList == null || ibusAgentRegistration.errorMsgList.Count == 0)
                {
                    blAgentRegistrationNotes lblAgentRegistrationNotes = new blAgentRegistrationNotes(abusAgentRegistrationNotes);
                    lblAgentRegistrationNotes.SaveAgentRegistrationNotes();

                    if (ibusAgentRegistration.ilstbusAgentRegistrationNotes == null)
                        ibusAgentRegistration.ilstbusAgentRegistrationNotes = new List<busAgentRegistrationNotes>();
                    ibusAgentRegistration.ilstbusAgentRegistrationNotes.Add(abusAgentRegistrationNotes);

                    if (ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Approved || ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        Thread SecondThread = null;
                        SecondThread = new Thread(
                       new ThreadStart(() => SendEmailToAgentForApplicationEndStatus(ibusAgentRegistration.userInfo, ibusAgentRegistration)));
                        SecondThread.IsBackground = true;
                        SecondThread.Start();
                    }
                }
                    
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void validationAgentRegistrationNotes(busAgentRegistrationNotes abusAgentRegistrationNotes)
        {
            try
            {
                if (abusAgentRegistrationNotes.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Rejected || abusAgentRegistrationNotes.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.recommond_for_refusal)
                {
                    if (abusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason != null && abusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason.Count > 0 && abusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason.Any(x => x.idoBase.is_checked == MasterConstants.YesConst))
                    {

                    }
                    else
                    {
                        if (ibusAgentRegistration.errorMsgList == null)
                            ibusAgentRegistration.errorMsgList = new List<uMessage>();

                        ibusAgentRegistration.errorMsgList.Add(new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2524), errorMsgType = messageType.Error });
                    }
                }
                if (ibusAgentRegistration.ilstbusAgentRegistrationDocument != null && ibusAgentRegistration.ilstbusAgentRegistrationDocument.Count > 0)
                {
                    if (ibusAgentRegistration.ilstbusAgentRegistrationDocument == null ||
    ibusAgentRegistration.ilstbusAgentRegistrationDocument.Any(x =>
        string.IsNullOrEmpty(x.idoBase.document_status_value)))
                    {
                        if (ibusAgentRegistration.errorMsgList == null)
                            ibusAgentRegistration.errorMsgList = new List<uMessage>();

                        ibusAgentRegistration.errorMsgList.Add(new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3527), errorMsgType = messageType.Error });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #region SendEmailToAgentForApplicationEndStatus

        private void SendEmailToAgentForApplicationEndStatus(UserInfo aUserInfo, busAgentRegistration abusAgentRegistration)
        {
            try
            {
                if (abusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Approved)
                {
                    SendEmailToAgentForApproved(aUserInfo, abusAgentRegistration);
                    SendEmailToAgentContactForApproved(aUserInfo, abusAgentRegistration);
                }
                else if (abusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Rejected)
                {
                    SendEmailToAgentForRejected(aUserInfo, abusAgentRegistration);
                    SendEmailToAgentPrimaryContactForRejected(aUserInfo, abusAgentRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        private void SendEmailToAgentPrimaryContactForRejected(UserInfo aUserInfo, busAgentRegistration abusAgentRegistration)
        {
            try
            {
                busAgentRegistrationContact lbusAgentRegistrationContact = new busAgentRegistrationContact();
                lbusAgentRegistrationContact = dlBase.Select<busAgentRegistrationContact>(@"select EPC.* from APP_AGENT_REGISTRATION_CONTACT EPC with(nolock) where EPC.AGENT_REGISTRATION_ID = @AGENT_REGISTRATION_ID", new string[] { "@AGENT_REGISTRATION_ID" }, new object[] { ibusAgentRegistration.idoBase.agent_registration_id }).FirstOrDefault();
                string email_id = string.Empty;
                if (lbusAgentRegistrationContact != null && lbusAgentRegistrationContact.idoBase != null)
                {
                    email_id = lbusAgentRegistrationContact.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToAgentPrimaryConatctForRejected(abusAgentRegistration, lbusAgentRegistrationContact);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.AgentApplicationRejectedInternalMail, aUserInfo);
                    InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusAgentRegistration);
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        private List<string> GetParametersForEmailToAgentPrimaryConatctForRejected(busAgentRegistration abusAgentRegistration, busAgentRegistrationContact abusAgentRegistrationContact)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusAgentRegistrationContact.idoBase.contact_first_name + " " + abusAgentRegistrationContact.idoBase.contact_sur_name);
                if (abusAgentRegistration != null && abusAgentRegistration.ilstbusAgentRegistrationNotes != null && abusAgentRegistration.ilstbusAgentRegistrationNotes.Count > 0)
                {
                    busAgentRegistrationNotes lbusAgentRegistrationNotes = abusAgentRegistration.ilstbusAgentRegistrationNotes.OrderByDescending(x => x.idoBase.agent_registration_notes_id).ToList()[0];
                    if (lbusAgentRegistrationNotes != null && lbusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason != null && lbusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason.Count > 0)
                    {
                        string rejected_reason = string.Empty;
                        foreach (busAgentRegistrationNotesRejectionReason lbusAgentRegistrationNotesRejectionReason in lbusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason)
                        {
                            if (lbusAgentRegistrationNotesRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                            {
                                if (lbusAgentRegistrationNotesRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusAgentRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusAgentRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusAgentRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusAgentRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(rejected_reason))
                        {
                            lstparamerters.Add(rejected_reason);
                        }
                        else
                        {
                            lstparamerters.Add(" ");
                        }
                    }
                }
                //lstparamerters.Add("Agent");
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }


        private void SendEmailToAgentForRejected(UserInfo aUserInfo, busAgentRegistration abusAgentRegistration)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToAgentForRejected(abusAgentRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusAgentRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.AgentApplicationRejectedMail, aUserInfo);
                InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusAgentRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void InsertAgentRegistrationEmailHistoryByCommunicationTracking(cdoCommunicationTracking acdoCommunicationTracking, UserInfo aUserInfo, busAgentRegistration abusAgentRegistration)
        {
            try
            {
                if (acdoCommunicationTracking != null && acdoCommunicationTracking.communication_tracking_id > 0)
                {
                    busAgentRegistrationEmailHistory lbusAgentRegistrationEmailHistory = new busAgentRegistrationEmailHistory();
                    if (aUserInfo == null)
                    {
                        aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    }
                    lbusAgentRegistrationEmailHistory.userInfo = aUserInfo;
                    lbusAgentRegistrationEmailHistory.idoBase.agent_registration_id = abusAgentRegistration.idoBase.agent_registration_id;
                    lbusAgentRegistrationEmailHistory.idoBase.email_tracking_id = acdoCommunicationTracking.communication_tracking_id;
                    lbusAgentRegistrationEmailHistory.idoBase.sent_by = aUserInfo.userLoginID;
                    lbusAgentRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                    lbusAgentRegistrationEmailHistory.idoBase.status_value = abusAgentRegistration.idoBase.status_value;
                    blAgentRegistrationEmailHistory lblAgentRegistrationEmailHistory = new blAgentRegistrationEmailHistory(lbusAgentRegistrationEmailHistory);
                    lblAgentRegistrationEmailHistory.SaveAgentRegistrationEmailHistory();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailToAgentForRejected(busAgentRegistration abusAgentRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusAgentRegistration.idoBase.organization_name);
                if (abusAgentRegistration != null && abusAgentRegistration.ilstbusAgentRegistrationNotes != null && abusAgentRegistration.ilstbusAgentRegistrationNotes.Count > 0)
                {
                    busAgentRegistrationNotes lbusAgentRegistrationNotes = abusAgentRegistration.ilstbusAgentRegistrationNotes.OrderByDescending(x => x.idoBase.agent_registration_notes_id).ToList()[0];
                    if (lbusAgentRegistrationNotes != null && lbusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason != null && lbusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason.Count > 0)
                    {
                        string rejected_reason = string.Empty;
                        foreach (busAgentRegistrationNotesRejectionReason lbusAgentRegistrationNotesRejectionReason in lbusAgentRegistrationNotes.ilstbusAgentRegistrationNotesRejectionReason)
                        {
                            if (lbusAgentRegistrationNotesRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                            {
                                if (lbusAgentRegistrationNotesRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusAgentRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusAgentRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusAgentRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusAgentRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(rejected_reason))
                        {
                            lstparamerters.Add(rejected_reason);
                        }
                        else
                        {
                            lstparamerters.Add(" ");
                        }
                    }
                }
                if (abusAgentRegistration != null && abusAgentRegistration.ilstbusAgentRegistrationDocument != null && abusAgentRegistration.ilstbusAgentRegistrationDocument.Count > 0)
                {
                    string dcoument_reject_reason = string.Empty;
                    foreach (busAgentRegistrationDocument lbusAgentRegistrationDocument in abusAgentRegistration.ilstbusAgentRegistrationDocument)
                    {
                        if (lbusAgentRegistrationDocument != null && lbusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason != null && lbusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason.Count > 0)
                        {
                            if (lbusAgentRegistrationDocument.idoBase.document_status_value == MasterConstants.rejected_constant_value)
                            {
                                if (string.IsNullOrEmpty(dcoument_reject_reason))
                                {
                                    dcoument_reject_reason = lbusAgentRegistrationDocument.idoBase.document_type_description + ":-" + "\r\n" + "";
                                }
                                else
                                {
                                    dcoument_reject_reason = dcoument_reject_reason + "\r\n" + lbusAgentRegistrationDocument.idoBase.document_type_description + ":-" + "\r\n" + "";
                                }

                                foreach (busAgentRegistrationDocumentRejectionReason lbusAgentRegistrationDocumentRejectionReason in lbusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason)
                                {
                                    if (lbusAgentRegistrationDocumentRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                                    {
                                        if (lbusAgentRegistrationDocumentRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                        {
                                            dcoument_reject_reason = dcoument_reject_reason + "\r\n" + lbusAgentRegistrationDocumentRejectionReason.idoBase.reason_description;
                                        }
                                        else
                                        {
                                            dcoument_reject_reason = dcoument_reject_reason + "\r\n" + lbusAgentRegistrationDocumentRejectionReason.idoBase.other_reason;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(dcoument_reject_reason))
                    {
                        lstparamerters.Add(dcoument_reject_reason);
                    }
                    else
                    {
                        lstparamerters.Add(" ");
                    }

                }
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

        private void SendEmailToAgentContactForApproved(UserInfo aUserInfo, busAgentRegistration abusAgentRegistration)
        {
            try
            {
                busAgentContact lbusAgentContacts = GenerateOTPAndSaveinAgentContact(abusAgentRegistration);
                string email_id = string.Empty;
                if (lbusAgentContacts != null && lbusAgentContacts.idoBase != null)
                {
                    email_id = lbusAgentContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToAgentContactForApproved(abusAgentRegistration, lbusAgentContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.AgentPrimaryContactApprovedInternalMail, aUserInfo);
                    InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusAgentRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private busAgentContact GenerateOTPAndSaveinAgentContact(busAgentRegistration abusAgentRegistration)
        {
            busAgentContact lbusAgentContacts = new busAgentContact();
            try
            {
                lbusAgentContacts = dlBase.Select<busAgentContact>("select AGC.* from APP_Agent_CONTACT AGC with(nolock) left join APP_Agent\r\nAGT with(nolock) on AGT.Agent_ID = AGC.Agent_ID \r\nwhere AGT.AGENT_REGISTRATION_ID = @Agent_REGISTRATION_ID", new string[] { "@Agent_REGISTRATION_ID" }, new object[] { abusAgentRegistration.idoBase.agent_registration_id }).FirstOrDefault();
                if (lbusAgentContacts != null && lbusAgentContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    lbusAgentContacts.idoBase.otp = Convert.ToInt64(otp);
                    lbusAgentContacts.idoBase.url_sent_datetime = DateTime.Now;
                    lbusAgentContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blAgentContact lblAgentContacts = new blAgentContact(lbusAgentContacts);
                    lblAgentContacts.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusAgentContacts;
        }

        private List<string> GetParametersForEmailToAgentContactForApproved(busAgentRegistration abusAgentRegistration, busAgentContact abusAgentContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                void AddConfigParameter(string param, List<string> lstparamerters)
                {
                    lstparamerters.Add(string.IsNullOrEmpty(param) ? " " : param);
                }
                if (abusAgentContacts != null && abusAgentContacts.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContacts.idoBase.contact_first_name + " " + abusAgentContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusAgentRegistration.idoBase.organization_name);
                    lstparamerters.Add(abusAgentRegistration.idoBase.agent_no);
                    lstparamerters.Add(abusAgentContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordCreationLinkForAgentContact(abusAgentRegistration, abusAgentContacts));
                    string mins = ConfigurationManager.AppSettings["mins"];
                    AddConfigParameter(mins, lstparamerters);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private string GeneratePasswordCreationLinkForAgentContact(busAgentRegistration abusAgentRegistration, busAgentContact abusAgentContacts)
        {
            string link = string.Empty;
            try
            {

                string url = ConfigurationManager.AppSettings["ValidateAgentOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(abusAgentRegistration.idoBase.organization_name);
                    string encrypted_Agent_contact_id = string.Empty;
                    string encrypted_Agent_mail_id = string.Empty;
                    if (abusAgentContacts != null && abusAgentContacts.idoBase != null)
                    {
                        encrypted_Agent_contact_id = AESEncryption.AESEncrypt22(abusAgentContacts.idoBase.agent_contact_id.ToString());
                        encrypted_Agent_mail_id = AESEncryption.AESEncrypt22(abusAgentContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("OrganizationName", encrypted_organization_name);
                    query.Add("AgentContactId", encrypted_Agent_contact_id);
                    query.Add("AgentMailId", encrypted_Agent_mail_id);
                    uriBuilder.Query = query.ToString();
                    link = string.Concat(url, uriBuilder.Query);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return link;
        }

        private void SendEmailToAgentForApproved(UserInfo aUserInfo, busAgentRegistration abusAgentRegistration)
        {
            try
            {

                List<string> paramerters = GetParametersForEmailToAgentForApproved(abusAgentRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusAgentRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.AgentApplicationApprovedMail, aUserInfo);
                InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusAgentRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailToAgentForApproved(busAgentRegistration abusAgentRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusAgentRegistration.idoBase.organization_name);
                lstparamerters.Add(abusAgentRegistration.idoBase.agent_no);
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

        #endregion

        private void validationAgentRegistrationstatusflow(string movestatus)
        {
            try
            {
                if (movestatus != null)
                {
                    //“AgentRegistration Status can only be moved to "Pending Approval" or cancelled from "Pending Verification.”
                    if (ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Pending_Verification
                      && (movestatus != AgentRegistrationConstants.ApplicationStatus.Pending_Approval))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5741);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Agent Registration Status can only be moved to Recommend for Approval from Pending Verification.";
                        ibusAgentRegistration.errorMsgList.Add(luMessage);
                    }

                    //“AgentRegistration Status can only be moved to "Approved " or Rejected from "Pending Approval.”
                    else if (ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Pending_Approval
                      && (movestatus != AgentRegistrationConstants.ApplicationStatus.Approved
                            && movestatus != AgentRegistrationConstants.ApplicationStatus.Rejected
                            ))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Agent Registration Status can only be moved to Approved  or Rejected from Recommend for Approval.";
                        ibusAgentRegistration.errorMsgList.Add(luMessage);
                    }
                    //“AgentRegistration Status cannot be changed from Approved.”
                    else if (ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Approved
                      && movestatus != AgentRegistrationConstants.ApplicationStatus.Approved)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Agent Registration Status can only be moved to Approved  or Rejected from Recommend for Approval.";

                        ibusAgentRegistration.errorMsgList.Add(luMessage);
                    }

                    //“AgentRegistration Status cannot be changed from Rejected.”
                    else if (ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Rejected
                      && movestatus != AgentRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Agent Registration Status cannot be changed from Rejected.";

                        ibusAgentRegistration.errorMsgList.Add(luMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void validationAgentRegistrationstatusflowwithloggeduser(string movestatus)
        {
            try
            {
                entUser lentUser = new entUser();
                lentUser = AdminWrapper.GetUserByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);

                lentUser = AdminWrapper.GetUserByUserSerialId(lentUser.UserSerialId);

                if (lentUser != null)
                {
                    if (ibusAgentRegistration.idoBase.iOldColumnValues != null &&
               ibusAgentRegistration.idoBase.iOldColumnValues.Count > 0)
                    {
                        iPreviousStatusValue = Convert.ToString(ApplicationWrapper.GetOldColumnValue(ibusAgentRegistration.idoBase.iOldColumnValues["STATUS_VALUE"]));

                        if (iPreviousStatusValue != null && ibusAgentRegistration.userInfo != null)
                        {
                            entUserGroup lentUserGroup = new entUserGroup();

                            if (ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Pending_Verification)
                            {
                                lentUserGroup = GetUsergroupfromGroupList(lentUser, AgentRegistrationConstants.ApplicationGroups.AgentRegistrationVerificationGrp);

                                if (lentUserGroup != null)
                                {
                                    //“A logged-in user is not allowed to change the status as the user is not in a configured group.”
                                    if (ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Pending_Verification
                                      && (movestatus == AgentRegistrationConstants.ApplicationStatus.Pending_Approval)
                                      && lentUserGroup.StrGroupName != AgentRegistrationConstants.ApplicationGroups.AgentRegistrationVerificationGrp)
                                    {
                                        uMessage luMessage = new uMessage();
                                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5746);
                                        luMessage.errorMsgType = messageType.Error;
                                        ibusAgentRegistration.errorMsgList.Add(luMessage);
                                    }

                                }
                            }

                            if (ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Pending_Approval)
                            {
                                lentUserGroup = GetUsergroupfromGroupList(lentUser, AgentRegistrationConstants.ApplicationGroups.AgentRegistrationApprovalGrp);

                                if (lentUserGroup != null)
                                {
                                    //“A logged-in user is not allowed to change the status as the user is not in a configured group.”
                                    if ((ibusAgentRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Pending_Approval)
                                      && (movestatus == AgentRegistrationConstants.ApplicationStatus.Approved
                                            && movestatus == AgentRegistrationConstants.ApplicationStatus.Rejected
                                            )
                                      && lentUserGroup.StrGroupName != AgentRegistrationConstants.ApplicationGroups.AgentRegistrationApprovalGrp)
                                    {
                                        uMessage luMessage = new uMessage();
                                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5746);
                                        luMessage.errorMsgType = messageType.Error;
                                        ibusAgentRegistration.errorMsgList.Add(luMessage);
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

        private void InsertAgentRegistrationEmailHistory(busWorkflowElementStepEmailHistory lbusWorkflowElementStepEmailHistory)
        {
            try
            {
                if (lbusWorkflowElementStepEmailHistory != null)
                {
                    if (lbusWorkflowElementStepEmailHistory.icdoCommunicationTracking != null)
                    {
                        busAgentRegistrationEmailHistory lbusAgentRegistrationEmailHistory = new busAgentRegistrationEmailHistory();
                        lbusAgentRegistrationEmailHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusAgentRegistrationEmailHistory.idoBase.agent_registration_id = ibusAgentRegistration.idoBase.agent_registration_id;
                        lbusAgentRegistrationEmailHistory.idoBase.email_tracking_id = lbusWorkflowElementStepEmailHistory.icdoCommunicationTracking.communication_tracking_id;
                        lbusAgentRegistrationEmailHistory.idoBase.sent_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusAgentRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                        lbusAgentRegistrationEmailHistory.idoBase.status_value = ibusAgentRegistration.idoBase.status_value;
                        blAgentRegistrationEmailHistory lblAgentRegistrationEmailHistory = new blAgentRegistrationEmailHistory(lbusAgentRegistrationEmailHistory);
                        lblAgentRegistrationEmailHistory.SaveAgentRegistrationEmailHistory();

                        if (ibusAgentRegistration.ilstbusAgentRegistrationEmailHistory == null)
                            ibusAgentRegistration.ilstbusAgentRegistrationEmailHistory = new List<busAgentRegistrationEmailHistory>();
                        lbusAgentRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(lbusAgentRegistrationEmailHistory.idoBase.email_tracking_id);
                        ibusAgentRegistration.ilstbusAgentRegistrationEmailHistory.Add(lbusAgentRegistrationEmailHistory);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void InsertAgentRegistrationAssignOfficer(busWorkflowElementStep abusWorkflowElementNewStep, decimal actual_tat_in_minutes)
        {
            try
            {
                if (ibusAgentRegistration.ibusWorkflow != null && ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep != null)
                {
                    busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory = new busAgentRegistrationAssignedOfficerHistory();
                    if (abusWorkflowElementNewStep.idoBase.element_type_value == "STEP")
                    {
                        lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to = abusWorkflowElementNewStep.idoBase.assigned_to;
                        lbusAgentRegistrationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                        lbusAgentRegistrationAssignedOfficerHistory.idoBase.agent_registration_id = ibusAgentRegistration.idoBase.agent_registration_id;
                        lbusAgentRegistrationAssignedOfficerHistory.idoBase.status_value = ibusAgentRegistration.idoBase.status_value;
                        lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_date = abusWorkflowElementNewStep.idoBase.assigned_date_time;

                        blAgentRegistrationAssignedOfficerHistory lblAgentRegistrationAssignedOfficerHistory = new blAgentRegistrationAssignedOfficerHistory(lbusAgentRegistrationAssignedOfficerHistory);
                        lblAgentRegistrationAssignedOfficerHistory.SaveAssignedOfficerHistory();

                        // AssignAndSendMailNotification();
                    }
                    UpdateAssignOfficerInList(lbusAgentRegistrationAssignedOfficerHistory, actual_tat_in_minutes);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void UpdateAssignOfficerInList(busAgentRegistrationAssignedOfficerHistory abusAgentRegistrationAssignedOfficerHistory, decimal actual_tat_in_minutes)
        {
            try
            {
                if (ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory != null && ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Count > 0)
                {
                    busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory = ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.agent_registration_assigned_officer_history_id).FirstOrDefault();
                    int index = ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.IndexOf(lbusAgentRegistrationAssignedOfficerHistory);

                    int days = 0;
                    int hours = 0;
                    int minutes = 0;
                    lbusAgentRegistrationAssignedOfficerHistory.idoBase.tat = Convert.ToString(actual_tat_in_minutes);
                    blWorkflow.ConvertMinutesToWorkingTime(Convert.ToInt32(actual_tat_in_minutes), out days, out hours, out minutes);
                    lbusAgentRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_days = days;
                    lbusAgentRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_hours = hours;
                    lbusAgentRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_minutes = minutes;
                    blAgentRegistrationAssignedOfficerHistory lblAgentRegistrationAssignedOfficerHistory = new blAgentRegistrationAssignedOfficerHistory(lbusAgentRegistrationAssignedOfficerHistory);
                    lblAgentRegistrationAssignedOfficerHistory.Save();

                    ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory[index] = lbusAgentRegistrationAssignedOfficerHistory;
                }
                if (!string.IsNullOrWhiteSpace(abusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to))
                {
                    abusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_by);

                    abusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusAgentRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                    if (ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory == null)
                        ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory = new List<busAgentRegistrationAssignedOfficerHistory>();

                    ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.Add(abusAgentRegistrationAssignedOfficerHistory);
                }
                ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory = ibusAgentRegistration.ilstbusAgentRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.agent_registration_assigned_officer_history_id).ToList();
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
                lbusWorkflowParams.workflow_id = ibusAgentRegistration.idoBase.work_flow_id;
                lbusWorkflowParams.workflow_step_id = ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                lbusWorkflowParams.ibusBaseApplication = ibusAgentRegistration;
                lbusWorkflowParams.assignByWorkLoad = true;
                lbusWorkflowElementStepInformation = lblWorkflow.CompleteWorkflowElementStep(lbusWorkflowParams);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusWorkflowElementStepInformation;
        }

        private void UpdateAgentRegistrationApplicationStatus(busAgentRegistrationNotes abusAgentRegistrationNotes)
        {
            ibusAgentRegistration.errorMsgList = new List<uMessage>();
            ibusAgentRegistration.infoMessge = new uMessage();
            try
            {
                if (ibusAgentRegistration != null && ibusAgentRegistration.idoBase != null &&
                    ibusAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    switch (abusAgentRegistrationNotes.idoBase.status_value)
                    {
                        case AgentRegistrationConstants.ApplicationStatus.Pending_Approval:
                            SubmitAgentRegistrationForApproval();
                            break;
                        case AgentRegistrationConstants.ApplicationStatus.recommond_for_refusal:
                            SubmitAgentRegistrationForApproval();
                            break;
                        case AgentRegistrationConstants.ApplicationStatus.Approved:
                            ApproveAgentRegistration();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ApproveAgentRegistration()
        {
            try
            {
                if (ibusAgentRegistration.errorMsgList == null ||
                       ibusAgentRegistration.errorMsgList.Count == 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage = ibusAgentRegistration.infoMessge;
                    GenerateAgent();
                    ibusAgentRegistration.infoMessge = luMessage;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void GenerateAgent()
        {
            try
            {
                busAgent lbusAgent = SaveAgent();
                SaveAgentContact(lbusAgent);
                SaveAgentDocument(lbusAgent);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveAgentDocument(busAgent lbusAgent)
        {
            try
            {
                busAgentDocuments lbusAgentDocuments = null;
                if (ibusAgentRegistration.ilstbusAgentRegistrationDocument != null && ibusAgentRegistration.ilstbusAgentRegistrationDocument.Count > 0)
                {
                    foreach (busAgentRegistrationDocument lbusAgentRegistrationDocument in ibusAgentRegistration.ilstbusAgentRegistrationDocument)
                    {
                        if (lbusAgentRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            cdoAgentDocuments lcdoAgentDocuments = dlBase.Select<cdoAgentDocuments>(
                                new string[] { "DOCUMENT_TYPE_VALUE", "AGENT_ID" }, new string[] { "=", "=" },
                                new object[] { lbusAgentRegistrationDocument.idoBase.document_type_value, lbusAgent.idoBase.agent_id }).FirstOrDefault();
                            if (lcdoAgentDocuments == null)
                            {
                                lbusAgentDocuments = new busAgentDocuments();
                            }
                            else
                            {
                                lbusAgentDocuments = new busAgentDocuments();
                                lbusAgentDocuments.idoBase = lcdoAgentDocuments;
                            }
                            if (lbusAgentDocuments.idoBase != null && lbusAgent.idoBase != null)
                            {

                                lbusAgentDocuments.idoBase.agent_id = lbusAgent.idoBase.agent_id;
                                lbusAgentDocuments.idoBase.dms_ref_no = lbusAgentRegistrationDocument.idoBase.dms_ref_no;
                                lbusAgentDocuments.idoBase.expiry_date = lbusAgentRegistrationDocument.idoBase.expiry_date;
                                lbusAgentDocuments.idoBase.document_ref_no = lbusAgentRegistrationDocument.idoBase.document_ref_no;
                                lbusAgentDocuments.idoBase.document_file_id = lbusAgentRegistrationDocument.idoBase.document_file_id;
                                lbusAgentDocuments.idoBase.document_type_value = lbusAgentRegistrationDocument.idoBase.document_type_value;
                                lbusAgentDocuments.idoBase.is_mandatory = lbusAgentRegistrationDocument.idoBase.is_mandatory;
                                lbusAgentDocuments.userInfo = DBInfo.iDBInfo.iUserInfo;
                                lbusAgentDocuments.idoBase.uploaded_date = lbusAgentRegistrationDocument.idoBase.uploaded_date;

                                blAgentDocuments lblAgentDocuments = new blAgentDocuments(lbusAgentDocuments);
                                lblAgentDocuments.SaveAgentDocument();

                                //      blAgentRegistrationDocumentFile lblAgentRegistrationDocumentFile
                                //= new blAgentRegistrationDocumentFile(lbusAgentRegistrationDocuments.ientMemberDocumentFile);
                                //      lbusAgentRegistrationDocuments.ientMemberDocumentFile = lblAgentRegistrationDocumentFile.SaveAndWriteDocumentFile(
                                //          ibusAgentRegistration.ibusMember.idoBase.member_id);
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

        private void SaveAgentContact(busAgent lbusAgent)
        {
            try
            {
                if (ibusAgentRegistration.ilstbusAgentRegistrationContact != null && ibusAgentRegistration.ilstbusAgentRegistrationContact.Count > 0)
                {
                    List<busAgentContact> lstbusAgentContacts = new List<busAgentContact>();

                    foreach (var obj in ibusAgentRegistration.ilstbusAgentRegistrationContact)
                    {
                        busAgentContact lbusAgentContacts = new busAgentContact();
                        lbusAgentContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusAgentContacts.idoBase.agent_id = lbusAgent.idoBase.agent_id;
                        lbusAgentContacts.idoBase.contact_first_name = obj.idoBase.contact_first_name;
                        lbusAgentContacts.idoBase.contact_sur_name = obj.idoBase.contact_sur_name;
                        lbusAgentContacts.idoBase.contact_mail_id = obj.idoBase.contact_mail_id;
                        lbusAgentContacts.idoBase.contact_phone_number = obj.idoBase.contact_phone_number;
                        lbusAgentContacts.idoBase.contact_desingation = obj.idoBase.contact_designation;
                        lbusAgentContacts.idoBase.status_value = MasterConstants.common.ActiveStatus;
                        lbusAgentContacts.idoBase.contact_type_value = MasterConstants.common.Contact_Type_Admin;
                        lbusAgentContacts.idoBase.effective_date = DateTime.Now;

                        blAgentContact lblAgentContacts = new blAgentContact(lbusAgentContacts);

                        if (obj.ientAddress != null)
                        {
                            lbusAgentContacts.ientAddress = obj.ientAddress;
                            new srvMasterServiceUtility().SaveAddress(lbusAgentContacts.ientAddress);
                            lbusAgentContacts.idoBase.address_id = lbusAgentContacts.ientAddress.AddressId;
                        }
                        lblAgentContacts.Save();

                        if (lbusAgentContacts != null && lbusAgentContacts.idoBase.agent_contact_id > 0)
                        {
                            lstbusAgentContacts.Add(lbusAgentContacts);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private busAgent SaveAgent()
        {
            busAgent lbusAgent = new busAgent();
            try
            {
                if (ibusAgentRegistration.idoBase != null && ibusAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusAgent.idoBase.agent_registration_id = ibusAgentRegistration.idoBase.agent_registration_id;
                    lbusAgent.idoBase.reference_id = ibusAgentRegistration.idoBase.agent_registration_id;
                    lbusAgent.idoBase.organization_name = ibusAgentRegistration.idoBase.organization_name;
                    lbusAgent.idoBase.organization_type_value = ibusAgentRegistration.idoBase.organization_type_value;
                    lbusAgent.idoBase.industry_type_value = ibusAgentRegistration.idoBase.industry_type_value;
                    lbusAgent.idoBase.email_id = ibusAgentRegistration.idoBase.email_id;
                    lbusAgent.idoBase.contact_number = ibusAgentRegistration.idoBase.contact_number;
                    lbusAgent.idoBase.registration_date = ibusAgentRegistration.idoBase.registration_date;
                    lbusAgent.idoBase.agent_no = lblAgent.GenerateAgentNo();
                    lbusAgent.idoBase.status_value = MasterConstants.common.ActiveStatus;

                    if (lbusAgent?.idoBase?.agent_no != null)
                        ibusAgentRegistration.idoBase.agent_no = lbusAgent.idoBase.agent_no;

                    if (ibusAgentRegistration?.ientAddress != null)
                    {
                        lbusAgent.ientAddress = ibusAgentRegistration.ientAddress;
                        new srvMasterServiceUtility().SaveAddress(lbusAgent.ientAddress);
                        lbusAgent.idoBase.address_id = lbusAgent.ientAddress.AddressId;
                    }
                    lblAgent.Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusAgent;
        }

        private void SubmitAgentRegistrationForApproval()
        {
            try
            {
                if (ibusAgentRegistration.errorMsgList == null)
                    ibusAgentRegistration.errorMsgList = new List<uMessage>();

                if (ibusAgentRegistration != null && ibusAgentRegistration.idoBase != null)
                {
                    if (ibusAgentRegistration.errorMsgList == null || ibusAgentRegistration.errorMsgList.Count == 0)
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

        public void CheckIfAgentEmailAlreadyExists()
        {
            try
            {
                //cdoAgentRegistration lcdoAgentRegistration = dlBase.Select<cdoAgentRegistration>(
                //    new string[] { "EMAIL_ID", "AGENT_REGISTRATION_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusAgentRegistration.idoBase.email_id, ibusAgentRegistration.idoBase.agent_registration_id }
                //    ).FirstOrDefault();

                string quert = @"select * from APP_AGENT_REGISTRATION with(nolock) where EMAIL_ID = @EMAIL_ID and AGENT_REGISTRATION_ID != @AGENT_REGISTRATION_ID
                                and STATUS_VALUE not in ('REJEC')";

                busAgentRegistration lcdoAgentRegistration = dlBase.Select<busAgentRegistration>(
                    quert,
                   new string[] { "@EMAIL_ID", "@AGENT_REGISTRATION_ID" },
                    new object[] { ibusAgentRegistration.idoBase.email_id, ibusAgentRegistration.idoBase.agent_registration_id }
                   ).FirstOrDefault();

                if (lcdoAgentRegistration != null && lcdoAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    if (ibusAgentRegistration.errorMsgList == null)
                        ibusAgentRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2502);// Entered Email already used by another Agent.
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckIfAgentMobileAlreadyExists()
        {
            try
            {
                //cdoAgentRegistration lcdoAgentRegistration = dlBase.Select<cdoAgentRegistration>(
                //        new string[] { "CONTACT_NUMBER", "AGENT_REGISTRATION_ID" },
                //        new string[] { "=", "!=" },
                //        new object[] { ibusAgentRegistration.idoBase.contact_number, ibusAgentRegistration.idoBase.agent_registration_id }
                //        ).FirstOrDefault();

                string quert = @"select * from APP_AGENT_REGISTRATION with(nolock) where CONTACT_NUMBER = @CONTACT_NUMBER and AGENT_REGISTRATION_ID != @AGENT_REGISTRATION_ID
                                and STATUS_VALUE not in ('REJEC')";

                busAgentRegistration lcdoAgentRegistration = dlBase.Select<busAgentRegistration>(
                    quert,
                   new string[] { "@CONTACT_NUMBER", "@AGENT_REGISTRATION_ID" },
                    new object[] { ibusAgentRegistration.idoBase.contact_number, ibusAgentRegistration.idoBase.agent_registration_id }
                   ).FirstOrDefault();

                if (lcdoAgentRegistration != null && lcdoAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    if (ibusAgentRegistration.errorMsgList == null)
                        ibusAgentRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2501);// Entered Contact Number already used by another Agent.
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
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
                //cdoAgentRegistration cdoAgentRegistration = dlBase.Select<cdoAgentRegistration>(
                //    new string[] { "ORGANIZATION_NAME", "AGENT_REGISTRATION_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusAgentRegistration.idoBase.organization_name, ibusAgentRegistration.idoBase.Agent_registration_id }
                //    ).FirstOrDefault() ;

                string Qruery = @"select * from APP_AGENT_REGISTRATION with(nolock) where LOWER(TRIM(ORGANIZATION_NAME)) = @ORGANIZATION_NAME 
                                    and AGENT_REGISTRATION_ID != @AGENT_REGISTRATION_ID";

                cdoAgentRegistration lcdoAgentRegistration = dlBase.Select<cdoAgentRegistration>(
                    Qruery, new string[] { "@ORGANIZATION_NAME", "@AGENT_REGISTRATION_ID" },
                    new object[] { ibusAgentRegistration.idoBase.organization_name.ToLower().Trim(), ibusAgentRegistration.idoBase.agent_registration_id }
                    ).FirstOrDefault();

                if (lcdoAgentRegistration != null && lcdoAgentRegistration.agent_registration_id > 0)
                {
                    if (ibusAgentRegistration.errorMsgList == null)
                        ibusAgentRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2503);//Oragnization Name already Exists
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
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
                if (string.IsNullOrWhiteSpace(ibusAgentRegistration.idoBase.organization_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2504);//Organization Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusAgentRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2505);//Organization Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusAgentRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2506);//Industry Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
                }
                else if (string.IsNullOrWhiteSpace(ibusAgentRegistration.idoBase.other_industry_type) &&
                    ibusAgentRegistration.idoBase.organization_type_value == AgentRegistrationConstants.IndustryTypeConstatnt.Other_Industry)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2507);//Other Type Description can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusAgentRegistration.idoBase.email_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2508);// Email can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusAgentRegistration.idoBase.contact_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2509);// Contact Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistration.errorMsgList.Add(luMessage);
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

                ibusAgentRegistration.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusAgentRegistration.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusAgentRegistration.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusAgentRegistration.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusAgentRegistration.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusAgentRegistration.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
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

                return ibusAgentRegistration.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public long SumbitandAgentRegistration()
        {
            try
            {
                string DMSFOlderId = "";
                ///1. Save Agentbasinc infor

                ibusAgentRegistration.idoBase.status_value = AgentRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusAgentRegistration.idoBase.registration_date = DateTime.Now;
                SaveAgentRegistrationBasicInfo();

                if (ibusAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    if (ibusAgentRegistration.ibusAgentRegistrationPrimaryContact != null && ibusAgentRegistration.ibusAgentRegistrationPrimaryContact.idoBase != null)
                    {
                        ///1. Save Contact Info
                        ibusAgentRegistration.ibusAgentRegistrationPrimaryContact.idoBase.agent_registration_id = ibusAgentRegistration.idoBase.agent_registration_id;
                        SaveAgentRegistrationPrimaryContact(ibusAgentRegistration.ibusAgentRegistrationPrimaryContact);

                        if (ibusAgentRegistration.ibusAgentRegistrationPrimaryContact.errorMsgList != null &&
                            ibusAgentRegistration.ibusAgentRegistrationPrimaryContact.errorMsgList.Count > 0)
                        {
                            if (ibusAgentRegistration.errorMsgList == null)
                                ibusAgentRegistration.errorMsgList = new List<uMessage>();

                            ibusAgentRegistration.errorMsgList.AddRange(ibusAgentRegistration.ibusAgentRegistrationPrimaryContact.errorMsgList);
                            return 0;
                        }

                        ibusAgentRegistration.idoBase.Folder_Id = CreateDMSFolderforAgentRegistration();

                        Save();

                    }
                }
                return ibusAgentRegistration.idoBase.Folder_Id;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveAgentRegistrationBasicInfo()
        {
            try
            {
                ValidateMandatoryFields();
                CheckEnderedAgentdetailAlreadyinSystem();

                if (ibusAgentRegistration.errorMsgList == null || ibusAgentRegistration.errorMsgList.Count == 0)
                {
                    ibusAgentRegistration.idoBase.agent_registration_ref_no = GenerateAgentRegistrationReferenceNO();

                    Save();

                    if (ibusAgentRegistration.ientAddress != null)
                    {
                        SaveAgentRegistrationAddress();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
        }

        private void CheckEnderedAgentdetailAlreadyinSystem()
        {
            try
            {
                if (ibusAgentRegistration.errorMsgList == null || ibusAgentRegistration.errorMsgList.Count == 0)
                {
                    CheckIfOrganizationNameAlreadyExists();

                    CheckIfAgentEmailAlreadyExists();

                    CheckIfAgentMobileAlreadyExists();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        static object _RefNoNoLock = new object();
        private string GenerateAgentRegistrationReferenceNO()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusAgentRegistration.idoBase.agent_registration_ref_no))
                {
                    DataSet dt = dlBase.SelectSP(AgentRegistrationConstants.SP.RefNo_SP, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { AgentRegistrationConstants.ReferenceNoConst.RefNo_Config_ID, AgentRegistrationConstants.ReferenceNoConst.RefNo_Config_Constatnt, AgentRegistrationConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusAgentRegistration.idoBase.agent_registration_ref_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusAgentRegistration.idoBase.agent_registration_ref_no;
            }
        }

        private void SaveAgentRegistrationAddress()
        {
            try
            {
                if (ibusAgentRegistration.idoBase != null && ibusAgentRegistration.idoBase.agent_registration_id > 0 &&
                    ibusAgentRegistration.ientAddress != null)
                {
                    ibusAgentRegistration.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusAgentRegistration.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Agent_Registration;
                    ibusAgentRegistration.ientAddress = SaveAddress();

                    if (ibusAgentRegistration.ientAddress != null && ibusAgentRegistration.ientAddress.AddressId > 0 &&
                        ibusAgentRegistration.ientAddress.UpdateSeq == 0)
                    {
                        ibusAgentRegistration.idoBase.address_id = ibusAgentRegistration.ientAddress.AddressId;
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
                if (ibusAgentRegistration.ientAddress != null)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusAgentRegistration.ientAddress = lInternalServiceLogic.SavePortalAddress(ibusAgentRegistration.ientAddress);

                }

                return ibusAgentRegistration.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveAgentRegistrationPrimaryContact(busAgentRegistrationContact lbusAgentRegistrationContacts)
        {
            try
            {
                if (lbusAgentRegistrationContacts != null && lbusAgentRegistrationContacts.idoBase != null &&
                    lbusAgentRegistrationContacts.idoBase.agent_registration_id > 0)
                {

                    blAgentRegistrationContact lblAgentRegistrationContacts = new blAgentRegistrationContact(lbusAgentRegistrationContacts);
                    lblAgentRegistrationContacts.SaveAgentRegistrationPrimaryContact();
                    if (lbusAgentRegistrationContacts.errorMsgList != null && lbusAgentRegistrationContacts.errorMsgList.Count > 0)
                    {
                        ibusAgentRegistration.errorMsgList.AddRange(lbusAgentRegistrationContacts.errorMsgList);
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

        private long CreateDMSFolderforAgentRegistration()
        {
            try
            {
                long FolderId = blDMS.CreateDMSFolderforRegistration(MasterConstants.ReferenceType.Agent_Registration, ibusAgentRegistration.idoBase.agent_registration_ref_no);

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
                if (ibusAgentRegistration != null && ibusAgentRegistration.idoBase != null && ibusAgentRegistration.idoBase.agent_registration_id > 0)
                {
                    ibusAgentRegistration.idoBase.status_value = AgentRegistrationConstants.ApplicationStatus.Pending_Verification;
                    Save();
                    InitiateWorkflow();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void InitiateWorkflow()
        {
            try
            {
                if (ibusAgentRegistration.idoBase.work_flow_id == 0)
                {
                    busWorkflow lbusWorkflow = new busWorkflow();
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    blWorkflow lblWorkflow = new blWorkflow(lbusWorkflow);
                    lbusWorkflowParams.workflow_template_guid = AdminWrapper.GetMetadataValueBasedOnMetadataName(AgentRegistrationConstants.Workflow_Configuration.Config_Id, AgentRegistrationConstants.Workflow_Configuration.Constant, AgentRegistrationConstants.Workflow_Configuration.Workflow_Template_MetadataName);
                    //lbusWorkflowParams.workflow_template_guid = "8559ca84-ed2d-4155-8027-24f1b833d0b6";
                    lbusWorkflowParams.source_ref_value = AgentRegistrationConstants.Workflow_Configuration.Constant;
                    lbusWorkflowParams.source_ref_id = AgentRegistrationConstants.Workflow_Configuration.Config_Id;
                    lbusWorkflowParams.source_primary_key = ibusAgentRegistration.idoBase.agent_registration_id;
                    lbusWorkflowParams.source_ref_no = ibusAgentRegistration.idoBase.agent_registration_ref_no;
                    lbusWorkflowParams.assignToInitiator = false;
                    lbusWorkflowParams.assignByWorkLoad = true;
                    ibusAgentRegistration.ibusWorkflow = lblWorkflow.InitiateWorkflow(lbusWorkflowParams);
                    ibusAgentRegistration.idoBase.work_flow_id = lbusWorkflow.idoBase.workflow_id;
                    new blBase(ibusAgentRegistration).Save();

                    InsertAgentRegistrationAssignOfficer(ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep, ibusAgentRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.actual_tat_in_minutes);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public entStringData3 CheckAgentRegistrationStatusCheck(string data)
        {
            try
            {
                entStringData3 lentStringData3 = new entStringData3();
                if (!string.IsNullOrWhiteSpace(data))
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_GenerateAgentRegistrationStatusInfo",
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
        public void CreateNewAgentRegistration()
        {
            if (ibusAgentRegistration != null)
            {
                ibusAgentRegistration.idoBase.status_value = AgentRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusAgentRegistration.idoBase.registration_printed = MasterConstants.NoConst;
                iDLBase.UpdateConfigValueDescription();
            }
        }
        private decimal tatInHours(DateTime date)
        {
            try
            {

                TimeSpan tatHours = DateTime.Now - date;
                decimal tatHoursDecimal = (decimal)tatHours.TotalMinutes;
                return tatHoursDecimal;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
