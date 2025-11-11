using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using InternalBusinessLogics;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using static ApplicationConstants.EmployerRegistrationConstants;
using AdminUtility;
using Master.Entity;
using ApplicationServiceUtility;
using Galaxy.Workflow.Runtime;
using ITGAdminServiceContract;
using ApplicationUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Office2016.Excel;
using DMSRestAPIIntegration;
using ITGCommonServiceContract;
using Galaxy.BaseObjects;
using Grpc.Net.Client;
using System.Web;
using Galaxy.SecurityServices;
using Galaxy.BaseModules;
using InternalServiceLogics;
using DocumentFormat.OpenXml.Spreadsheet;
using UserInfo = Galaxy.Common.UserInfo;
using System.Text;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployerRegistration : blBase
    {
        public blEmployerRegistration(busEmployerRegistration abusEmployerRegistration) : base(abusEmployerRegistration)
        {
            ibusEmployerRegistration = abusEmployerRegistration;
            iDLBase = new dlBase(abusEmployerRegistration.idoBase);
        }

        public string iPreviousStatusValue = string.Empty;

        [DataMember]
        public busEmployerRegistration ibusEmployerRegistration { get; private set; }

        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusEmployerRegistration.idoBase.iOldColumnValues != null && ibusEmployerRegistration.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousStatusValue = ibusEmployerRegistration.idoBase.iOldColumnValues["STATUS_VALUE"].ToString();
            }
            ApplicationWrapper.SetUserInfo();
            return ibusEmployerRegistration;
        }
        public override busBase AfterSave()
        {
            try
            {
                if (ibusEmployerRegistration.idoBase.work_flow_id > 0)
                {
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                    lbusWorkflowParams.workflow_id = ibusEmployerRegistration.idoBase.work_flow_id;
                    blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                    if (ibusEmployerRegistration.ibusWorkflow == null)
                        ibusEmployerRegistration.ibusWorkflow = new busWorkflow();

                    if (ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                        ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                    ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
                }

                IsAssigedToCurrentOfficer();
                if (DBInfo.iDBInfo.iUserInfo == null)
                    DBInfo.iDBInfo.iUserInfo = ibusEmployerRegistration.userInfo;
                ibusEmployerRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (iPreviousStatusValue != ibusEmployerRegistration.idoBase.status_value)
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

        private void UpdateStatusHistory()
        {
            try
            {
                if (ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory != null && ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory.Count > 0)
                {
                    busEmployerRegistrationStatusHistory llbusEmployerRegistrationStatusHistory = ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory.OrderByDescending(x => x.idoBase.employer_registration_status_history_id).FirstOrDefault();
                    int index = ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory.IndexOf(llbusEmployerRegistrationStatusHistory);
                    if (ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory != null && ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.Count > 0)
                    {
                        busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.Where(x => x.idoBase.status_value == llbusEmployerRegistrationStatusHistory.idoBase.status_value).OrderByDescending(x => x.idoBase.employer_registration_assigned_officer_history_id).FirstOrDefault();
                        if (lbusEmployerRegistrationAssignedOfficerHistory != null && lbusEmployerRegistrationAssignedOfficerHistory.idoBase != null)
                        {
                            llbusEmployerRegistrationStatusHistory.idoBase.tat_in_hours = Convert.ToDecimal(lbusEmployerRegistrationAssignedOfficerHistory.idoBase.tat);
                            llbusEmployerRegistrationStatusHistory.idoBase.worked_tat_in_days = lbusEmployerRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_days;
                            llbusEmployerRegistrationStatusHistory.idoBase.worked_tat_in_hours = lbusEmployerRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_hours;
                            llbusEmployerRegistrationStatusHistory.idoBase.worked_tat_in_minutes = lbusEmployerRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_minutes;
                            blEmployerRegistrationStatusHistory llblEmployerRegistrationStatusHistory = new blEmployerRegistrationStatusHistory(llbusEmployerRegistrationStatusHistory);
                            llblEmployerRegistrationStatusHistory.Save();
                            ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory[index] = llbusEmployerRegistrationStatusHistory;
                        }
                    }
                }

                busEmployerRegistrationStatusHistory lbusEmployerRegistrationStatusHistory = new busEmployerRegistrationStatusHistory();
                lbusEmployerRegistrationStatusHistory.userInfo = ibusEmployerRegistration.userInfo;
                lbusEmployerRegistrationStatusHistory.idoBase.employer_registration_id = ibusEmployerRegistration.idoBase.employer_registration_id;
                lbusEmployerRegistrationStatusHistory.idoBase.status_id = ibusEmployerRegistration.idoBase.status_id;
                lbusEmployerRegistrationStatusHistory.idoBase.status_value = ibusEmployerRegistration.idoBase.status_value;
                lbusEmployerRegistrationStatusHistory.idoBase.changed_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                lbusEmployerRegistrationStatusHistory.idoBase.changed_date = ibusEmployerRegistration.idoBase.modified_date;
                lbusEmployerRegistrationStatusHistory.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);
                blEmployerRegistrationStatusHistory lblEmployerRegistrationStatusHistory = new blEmployerRegistrationStatusHistory(lbusEmployerRegistrationStatusHistory);
                lblEmployerRegistrationStatusHistory.SaveStatusHistory();

                if (ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory == null)
                    ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory = new List<busEmployerRegistrationStatusHistory>();

                ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory.Add(lbusEmployerRegistrationStatusHistory);

                ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory.Reverse();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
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

        public void UpdateStatusHistoryIfRecordModified()
        {
            try
            {
                bool iblnPreviouslyEditedUser = false;

                if (ibusEmployerRegistration != null && ibusEmployerRegistration.idoBase != null &&
                    ibusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    if (ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory != null &&
                        ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory.Count > 0)
                    {
                        busEmployerRegistrationStatusHistory lbusEmployerRegistrationStatusHistory =
                           ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory.OrderByDescending(date => date.idoBase.created_date).FirstOrDefault();
                        if (lbusEmployerRegistrationStatusHistory != null && lbusEmployerRegistrationStatusHistory.idoBase != null)
                        {
                            if (lbusEmployerRegistrationStatusHistory.idoBase.created_by ==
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


        public void LoadEmployerRegistrationWithAllChilds()
        {
            try
            {
                if (ibusEmployerRegistration.errorMsgList == null)
                    ibusEmployerRegistration.errorMsgList = new List<uMessage>();

                if (ibusEmployerRegistration != null && ibusEmployerRegistration.idoBase != null &&
                    ibusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    Open();
                    LoadEmployerRegistrationChildDetails();
                    LoadWorkflowandStep();
                    CalculateApplicationElapsedDays();
                    IsAssigedToCurrentOfficer();

                }
                else
                {
                    uMessage luMessage = new uMessage();
                    //luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5701);
                    luMessage.errorMsgType = messageType.Error;
                    luMessage.errorMsg = "Employer Rejistration Id can not be empty";
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CalculateApplicationElapsedDays()
        {
            try
            {
                if (ibusEmployerRegistration.idoBase.status_value != EmployerRegistrationConstants.ApplicationStatus.Approved)
                {
                    if (ibusEmployerRegistration?.idoBase?.registration_date != null)
                    {
                        long obj = ((long)(DateTime.Now - ibusEmployerRegistration.idoBase.registration_date).TotalDays);

                        //8 Elappsed day configured
                        long ElapsedDay = 8 - obj;

                        ibusEmployerRegistration.idoBase.str_expiry_comment = string.Format("{0} Days More", ElapsedDay);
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
                blWorkflow lblWorkflow = new blWorkflow(new busWorkflow());
                lbusWorkflowParams.workflow_id = ibusEmployerRegistration.idoBase.work_flow_id;
                blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                if (ibusEmployerRegistration.ibusWorkflow == null)
                    ibusEmployerRegistration.ibusWorkflow = new busWorkflow();



               // string ElapsedDays = lblWorkflow.CalculateRemainingTotalTAT(lbusWorkflowParams.workflow_id);


                if (ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                    ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void LoadEmployerRegistrationChildDetails()
        {
            try
            {
                if (ibusEmployerRegistration != null && ibusEmployerRegistration.idoBase != null && ibusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_GetAllEmployerRegistrationApplicationChild", new string[] { "@Employer_Registration_Id" },
                        new object[] { ibusEmployerRegistration.idoBase.employer_registration_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory = blBase.GetList<busEmployerRegistrationStatusHistory>(ldtset.Tables[0]).OrderByDescending(x => x.idoBase.employer_registration_status_history_id).ToList();
                            if (ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory != null && ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory.Count > 0)
                            {
                                for (int i = 0; i < ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory.Count; i++)
                                {
                                    DataRow row = ldtset.Tables[0].Rows[i];
                                    ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory[i].idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory[i].idoBase.changed_by);

                                    if (string.IsNullOrWhiteSpace(ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory[i].idoBase.changed_by_full_name))
                                    {
                                        ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory[i].idoBase.changed_by_full_name = ibusEmployerRegistration.ilstbusEmployerRegistrationStatusHistory[i].idoBase.changed_by;
                                    }
                                }
                            }
                        }
                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            ibusEmployerRegistration.ilstbusEmployerRegistrationContacts = blBase.GetList<busEmployerRegistrationContacts>(ldtset.Tables[1]).OrderByDescending(x => x.idoBase.employer_registration_contact_id).ToList();

                            foreach (busEmployerRegistrationContacts lbusEmployerRegistrationContacts in ibusEmployerRegistration.ilstbusEmployerRegistrationContacts)
                            {
                                lbusEmployerRegistrationContacts.ientAddress = LoadAddress(lbusEmployerRegistrationContacts.idoBase.contact_address_id);
                            }

                            if (ibusEmployerRegistration.ilstbusEmployerRegistrationContacts != null && ibusEmployerRegistration.ilstbusEmployerRegistrationContacts.Count == 1)
                            {
                                ibusEmployerRegistration.ibusEmployerRegistrationPrimaryContact = ibusEmployerRegistration.ilstbusEmployerRegistrationContacts[0];
                            }
                        }
                        List<busEmployerRegistrationDocumentRejectionReason> lstbusEmployerRegistrationDocumentRejectionReason = new List<busEmployerRegistrationDocumentRejectionReason>();
                        if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                        {
                            lstbusEmployerRegistrationDocumentRejectionReason = blBase.GetList<busEmployerRegistrationDocumentRejectionReason>(ldtset.Tables[6]);
                        }

                        List<busEmployerRegistrationNotesRejectionReason> lstbusEmployerRegistrationNotesRejectionReason = new List<busEmployerRegistrationNotesRejectionReason>();
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            lstbusEmployerRegistrationNotesRejectionReason = blBase.GetList<busEmployerRegistrationNotesRejectionReason>(ldtset.Tables[7]);
                        }
                        if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                        {
                            ibusEmployerRegistration.ilstbusEmployerRegistrationNotes = blBase.GetList<busEmployerRegistrationNotes>(ldtset.Tables[2]).OrderByDescending(x => x.idoBase.employer_registration_notes_id).ToList();
                            if (ibusEmployerRegistration.ilstbusEmployerRegistrationNotes != null && ibusEmployerRegistration.ilstbusEmployerRegistrationNotes.Count > 0)
                            {
                                foreach (busEmployerRegistrationNotes lbusEmployerRegistrationNotes in ibusEmployerRegistration.ilstbusEmployerRegistrationNotes)
                                {
                                    lbusEmployerRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmployerRegistrationNotes.idoBase.entered_by);
                                    if (lstbusEmployerRegistrationNotesRejectionReason != null && lstbusEmployerRegistrationNotesRejectionReason.Count > 0)
                                    {
                                        lbusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason = lstbusEmployerRegistrationNotesRejectionReason.Where(x => x.idoBase.employer_registration_notes_id == lbusEmployerRegistrationNotes.idoBase.employer_registration_notes_id).ToList();
                                    }
                                }
                                ibusEmployerRegistration.ilstbusEmployerRegistrationNotes.Reverse();
                            }
                        }
                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory = blBase.GetList<busEmployerRegistrationAssignedOfficerHistory>(ldtset.Tables[3]).OrderByDescending(x => x.idoBase.employer_registration_assigned_officer_history_id).ToList();

                            if (ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory != null && ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.Count > 0)
                            {
                                foreach (busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory in ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory)
                                {
                                    lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_by);
                                    lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                                    if (string.IsNullOrWhiteSpace(lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name))
                                    {
                                        lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_by;
                                    }
                                }
                            }
                        }
                        if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                        {
                            List<busEmployerRegistrationDocument> lstbusEmployerRegistrationDocument = new List<busEmployerRegistrationDocument>();
                            ibusEmployerRegistration.ilstbusEmployerRegistrationDocument = new List<busEmployerRegistrationDocument>();
                            lstbusEmployerRegistrationDocument = blBase.GetList<busEmployerRegistrationDocument>(ldtset.Tables[4]).ToList();
                            if (lstbusEmployerRegistrationDocument != null && lstbusEmployerRegistrationDocument.Count > 0)
                            {
                                foreach (busEmployerRegistrationDocument doc in lstbusEmployerRegistrationDocument)
                                {
                                    blEmployerRegistrationDocument lblEmployerRegistrationDocument = new blEmployerRegistrationDocument(doc);
                                    lblEmployerRegistrationDocument.LoadEmployerRegDocumentFile();
                                    CalculateDocumentExpiryDays(doc);
                                    if (lstbusEmployerRegistrationDocumentRejectionReason != null && lstbusEmployerRegistrationDocumentRejectionReason.Count > 0)
                                    {
                                        doc.ilstbusEmployerRegistrationDocumentRejectionReason = lstbusEmployerRegistrationDocumentRejectionReason.Where(x => x.idoBase.employer_registration_document_id == doc.idoBase.employer_registration_document_id).ToList();
                                    }
                                }
                                ibusEmployerRegistration.ilstbusEmployerRegistrationDocument.AddRange(lstbusEmployerRegistrationDocument);
                            }
                        }
                        if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        {
                            ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory = blBase.GetList<busEmployerRegistrationEmailHistory>(ldtset.Tables[5]).OrderByDescending(x => x.idoBase.employer_registration_email_history_id).ToList();
                            if (ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory != null && ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory.Count > 0)
                            {
                                ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory.RemoveAll(id => id.idoBase.email_tracking_id == 0);
                                foreach (busEmployerRegistrationEmailHistory lbusEmployerRegistrationEmailHistory in ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory)
                                {
                                    lbusEmployerRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.GetCommunicationTrackingInformationbyCommunicationTrackingId(lbusEmployerRegistrationEmailHistory.idoBase.email_tracking_id);
                                }
                            }
                        }

                        if (ibusEmployerRegistration.idoBase.address_id > 0)
                        {
                            ibusEmployerRegistration.ientAddress = LoadAddress(ibusEmployerRegistration.idoBase.address_id);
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




        private void CalculateDocumentExpiryDays(busEmployerRegistrationDocument abusEmployerRegistrationDocument)
        {
            try
            {
                if (abusEmployerRegistrationDocument?.idoBase?.expiry_date != null && ibusEmployerRegistration?.idoBase?.registration_date != null)
                {
                    long obj = ((long)(abusEmployerRegistrationDocument.idoBase.expiry_date.Value.Date - ibusEmployerRegistration.idoBase.registration_date.Date).TotalDays);
                    long expired = ((long)(abusEmployerRegistrationDocument.idoBase.expiry_date.Value.Date - DateTime.Now.Date).TotalDays);

                    if (obj > 0)
                    {
                        abusEmployerRegistrationDocument.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", obj);
                    }
                    if(expired<0)
                    {
                        abusEmployerRegistrationDocument.idoBase.str_expiry_comment = string.Format("Expired");
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void SaveEmployerRegistrationAssignedOfficerManualAssign(busEmployerRegistrationAssignedOfficerHistory abusEmployerRegistrationAssignedOfficerHistory)
        {
            if (ibusEmployerRegistration != null && ibusEmployerRegistration.idoBase != null &&
               abusEmployerRegistrationAssignedOfficerHistory != null &&
               abusEmployerRegistrationAssignedOfficerHistory.idoBase != null &&
               !string.IsNullOrEmpty(abusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to))
            {
                ibusEmployerRegistration.errorMsgList = new List<uMessage>();
                ibusEmployerRegistration.infoMessge = new uMessage();
                try
                {
                    bool iblnIsSameAssignedOfficer = IsCurrentlyAssignedUser(abusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                    if (!iblnIsSameAssignedOfficer)
                    {
                        busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                        busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                        blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);
                        lbusWorkflowParams.assign_to_user_login_id = abusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to;
                        lbusWorkflowParams.workflow_id = ibusEmployerRegistration.idoBase.work_flow_id;
                        lbusWorkflowParams.workflow_step_id = ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                        lbusWorkflowElementStep = lblWorkflowElementStep.AssignWorkflowstepToUser(lbusWorkflowParams);

                        //lbusWorkflowElementStep = new srvMasterServiceUtility().AssignWorkflowstepToUser(lbusWorkflowParams);
                        InsertEmployerRegistrationAssignOfficer(lbusWorkflowElementStep, lbusWorkflowElementStep.idoBase.actual_tat_in_minutes);

                        //busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                        //entUser lbusUser = AdminWrapper.GetUserByUserLoginId(abusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                        ////SendMailNotification(lbusUser);
                        //ibusEmployerRegistration.infoMessge = abusEmployerRegistrationAssignedOfficerHistory.infoMessge;
                        IsAssigedToCurrentOfficer();

                    }
                    else
                    {
                        // "The plan draft was Already assigned to the selected user."
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "The Employer Registration was Already assigned to the selected user.";
                        ibusEmployerRegistration.errorMsgList.Add(luMessage);
                        // Error
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        private void IsAssigedToCurrentOfficer()
        {
            try
            {
                if (ibusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = new busEmployerRegistrationAssignedOfficerHistory();
                    if (ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory == null || ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.Count == 0)
                    {
                        lbusEmployerRegistrationAssignedOfficerHistory =
                         dlBase.Select<busEmployerRegistrationAssignedOfficerHistory>(new string[] { "EMPLOYER_REGISTRATION_ID" },
                         new string[] { "=" },
                         new object[] { ibusEmployerRegistration.idoBase.employer_registration_id }).OrderByDescending(x => x.idoBase.employer_registration_assigned_officer_history_id).FirstOrDefault();
                    }
                    else if (ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.Count > 0)
                    {
                        lbusEmployerRegistrationAssignedOfficerHistory = ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.employer_registration_assigned_officer_history_id).FirstOrDefault();
                    }


                    //if (ibusEmployerRegistration.userInfo == null)
                    //{
                    //    ibusEmployerRegistration.userInfo = new Galaxy.Common.UserInfo();
                    //    ApplicationWrapper.SetUserInfo();
                    //}

                    ShowSelfAssingedAndReAssinged(lbusEmployerRegistrationAssignedOfficerHistory);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ShowSelfAssingedAndReAssinged(busEmployerRegistrationAssignedOfficerHistory? lbusEmployerRegistrationAssignedOfficerHistory)
        {
            try
            {
                ibusEmployerRegistration.idoBase.bln_show_self_assign_btn = false;
                ibusEmployerRegistration.idoBase.bln_show_re_assign_btn = false;
                ibusEmployerRegistration.idoBase.bln_is_assigned_officer = false;

                if (ibusEmployerRegistration.userInfo == null)
                {
                    ibusEmployerRegistration.userInfo = new Galaxy.Common.UserInfo();
                    ApplicationWrapper.SetUserInfo();
                }
                entUserList lentUserList = new entUserList();
                if (lbusEmployerRegistrationAssignedOfficerHistory != null && lbusEmployerRegistrationAssignedOfficerHistory.idoBase != null && lbusEmployerRegistrationAssignedOfficerHistory.idoBase.employer_registration_assigned_officer_history_id > 0)
                {
                    lentUserList = AdminWrapper.GetUsersByConfiguredGroup(
                        EmployerRegistrationConstants.ApplicationStatus.Status_Id,
                        ibusEmployerRegistration.idoBase.status_value,
                        EmployerRegistrationConstants.ApplicationGroups.EmployerRegistrationGroup);

                    if (lentUserList.IlstUser != null && lentUserList.IlstUser.Count > 0)
                    {
                        if (lentUserList.IlstUser.Any(x => x.UserLoginId == DBInfo.iDBInfo.iUserInfo.userLoginID))
                        {
                            entUser lbusUser = lentUserList.IlstUser.Where(x => x.UserLoginId == DBInfo.iDBInfo.iUserInfo.userLoginID).FirstOrDefault();
                            if (lbusUser != null)
                            {
                                // ReAssign
                                if (lbusUser.UserLoginId == lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to)
                                {
                                    ibusEmployerRegistration.idoBase.bln_is_assigned_officer = true;
                                    ibusEmployerRegistration.idoBase.bln_show_re_assign_btn = true;
                                }

                                // Self Assign
                                else
                                {
                                    ibusEmployerRegistration.idoBase.bln_is_assigned_officer = false;
                                    ibusEmployerRegistration.idoBase.bln_show_self_assign_btn = true;
                                }
                            }
                        }
                        else
                        {
                            ibusEmployerRegistration.idoBase.bln_is_assigned_officer = false;
                            ibusEmployerRegistration.idoBase.bln_show_self_assign_btn = false;
                            ibusEmployerRegistration.idoBase.bln_show_re_assign_btn = false;

                        }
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
                if (ibusEmployerRegistration != null && ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory != null &&
                                     ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.Count > 0)
                {
                    busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                    if (lbusEmployerRegistrationAssignedOfficerHistory != null &&
                        lbusEmployerRegistrationAssignedOfficerHistory.idoBase != null && lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to != null)
                    {
                        entUser lcdoLastAsgndUser = AdminWrapper.GetUserByUserLoginId(lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to);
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

        private busEmployerRegistrationAssignedOfficerHistory GetCurrentAssignedOfficer()
        {
            try
            {
                if (ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory != null && ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.Count > 0)
                {
                    return ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.created_date).FirstOrDefault();
                }
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveEmployerRegistrationAssignedOfficerSelfAssign(busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory)
        {
            ibusEmployerRegistration.errorMsgList = new List<uMessage>();
            ibusEmployerRegistration.infoMessge = new uMessage();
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
                        lbusWorkflowParams.workflow_id = ibusEmployerRegistration.idoBase.work_flow_id;
                        lbusWorkflowParams.workflow_step_id = ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                        lbusWorkflowElementStep = lblWorkflowElementStep.SelfAssignWorkflowStep(lbusWorkflowParams);
                        InsertEmployerRegistrationAssignOfficer(lbusWorkflowElementStep, lbusWorkflowElementStep.idoBase.actual_tat_in_minutes);
                        IsAssigedToCurrentOfficer();
                        //if (IsValidAssignedUser(lentUser.UserSerialId))
                        //{
                        //    validationplanstatusflowwithloggeduserforselfassign(ibusEmployerRegistration.idoBase.status_value);

                        //    if (ibusEmployerRegistration.errorMsgList == null || ibusEmployerRegistration.errorMsgList.Count == 0)
                        //    {
                        //        InsertEmployerRegistrationAssignOfficer(lentUser.UserLoginId);
                        //        entUser lbusUser = AdminWrapper.GetUserByUserLoginId(lentUser.UserLoginId);
                        //        SendMailNotification(lbusUser);

                        //    }
                        //}
                    }
                    else
                    {
                        // "The plan draft was Already assigned to the selected user."
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5744);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "The Employer Registration was Already assigned to the selected user.";
                        ibusEmployerRegistration.errorMsgList.Add(luMessage);

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveEmployerRegistrationNotes(busEmployerRegistrationNotes abusEmployerRegistrationNotes)
        {
            bool IsValid = true;
            ibusEmployerRegistration.errorMsgList = new List<uMessage>();
            abusEmployerRegistrationNotes.errorMsgList = new List<uMessage>();
            ibusEmployerRegistration.infoMessge = new uMessage();
            try
            {
                abusEmployerRegistrationNotes.idoBase.employer_registration_id = ibusEmployerRegistration.idoBase.employer_registration_id;
                abusEmployerRegistrationNotes.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                abusEmployerRegistrationNotes.idoBase.entered_date = DateTime.Now;

                if (abusEmployerRegistrationNotes.idoBase.status_value != ibusEmployerRegistration.idoBase.status_value)
                {
                    //validationEmployerRegistrationstatusflow(abusEmployerRegistrationNotes.idoBase.status_value);
                    validationEmployerRegistrationstatusflowwithloggeduser(abusEmployerRegistrationNotes.idoBase.status_value);
                    validationEmployerRegistrationNotes(abusEmployerRegistrationNotes);
                    
                    if (ibusEmployerRegistration.errorMsgList == null || ibusEmployerRegistration.errorMsgList.Count == 0)
                    {
                        UpdateEmployerRegistrationApplicationStatus(abusEmployerRegistrationNotes);
                        ibusEmployerRegistration.idoBase.status_value = abusEmployerRegistrationNotes.idoBase.status_value;
                        if (ibusEmployerRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Approved)
                        {
                            ibusEmployerRegistration.idoBase.approved_date = DateTime.Now;
                        }
                        //AssignAndSendMailNotification();
                        //IsAssigedToCurrentOfficer();
                        busWorkflowElementStepInformation lbusWorkflowElementStepInformation = CompleteWorkflowElementStep();
                        InsertEmployerRegistrationAssignOfficer(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep, lbusWorkflowElementStepInformation.ibusWorkflowElementCompletedStep.idoBase.actual_tat_in_minutes);
                        if (ibusEmployerRegistration.idoBase.status_value != AgentRegistrationConstants.ApplicationStatus.Approved && ibusEmployerRegistration.idoBase.status_value != AgentRegistrationConstants.ApplicationStatus.Rejected)
                        {
                            InsertEmployerRegistrationEmailHistory(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep.ibusWorkflowElementStepEmailHistory);
                        }
                        blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(ibusEmployerRegistration);
                        lblEmployerRegistration.SaveEmployerRegistration();
                    }
                }
                if (abusEmployerRegistrationNotes.userInfo == null)
                {
                    abusEmployerRegistrationNotes.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusEmployerRegistration.errorMsgList == null || ibusEmployerRegistration.errorMsgList.Count == 0)
                {
                    blEmployerRegistrationNotes lblEmployerRegistrationNotes = new blEmployerRegistrationNotes(abusEmployerRegistrationNotes);
                    lblEmployerRegistrationNotes.SaveEmployerRegistrationNotes();

                    if (ibusEmployerRegistration.ilstbusEmployerRegistrationNotes == null)
                        ibusEmployerRegistration.ilstbusEmployerRegistrationNotes = new List<busEmployerRegistrationNotes>();
                    ibusEmployerRegistration.ilstbusEmployerRegistrationNotes.Add(abusEmployerRegistrationNotes);
                    ibusEmployerRegistration.ilstbusEmployerRegistrationNotes = ibusEmployerRegistration.ilstbusEmployerRegistrationNotes.OrderByDescending(x => x.idoBase.employer_registration_notes_id).ToList();
                    SendMailtoEmpolyerandContact();
                }
                    
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void validationEmployerRegistrationNotes(busEmployerRegistrationNotes abusEmployerRegistrationNotes)
        {
            try
            {
                if (abusEmployerRegistrationNotes.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Rejected || abusEmployerRegistrationNotes.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.recommond_for_refusal)
                {
                    if (abusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason != null && abusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason.Count > 0 && abusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason.Any(x => x.idoBase.is_checked == MasterConstants.YesConst))
                    {

                    }
                    else
                    {
                        if (ibusEmployerRegistration.errorMsgList == null)
                            ibusEmployerRegistration.errorMsgList = new List<uMessage>();

                        ibusEmployerRegistration.errorMsgList.Add(new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2524), errorMsgType = messageType.Error });
                    }
                }
                if (ibusEmployerRegistration.ilstbusEmployerRegistrationDocument != null && ibusEmployerRegistration.ilstbusEmployerRegistrationDocument.Count > 0)
                {
                    if (ibusEmployerRegistration.ilstbusEmployerRegistrationDocument == null || 
    ibusEmployerRegistration.ilstbusEmployerRegistrationDocument.Any(x => 
        string.IsNullOrEmpty(x.idoBase.document_status_value)))
                    {
                        if (ibusEmployerRegistration.errorMsgList == null)
                            ibusEmployerRegistration.errorMsgList = new List<uMessage>();

                        ibusEmployerRegistration.errorMsgList.Add(new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3527), errorMsgType = messageType.Error });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendMailtoEmpolyerandContact()
        {
            try
            {
                if (ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Approved || ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Rejected)
                {
                    Thread SecondThread = null;
                    SecondThread = new Thread(
                   new ThreadStart(() => SendEmailToEmployerForApplicationEndStatus(ibusEmployerRegistration.userInfo, ibusEmployerRegistration)));
                    SecondThread.IsBackground = true;
                    SecondThread.Start();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void validationEmployerRegistrationstatusflow(string movestatus)
        {
            try
            {
                if (movestatus != null)
                {
                    //“EmployerRegistration Status can only be moved to "Pending Approval" or cancelled from "Pending Verification.”
                    if (ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Pending_Verification
                      && (movestatus != EmployerRegistrationConstants.ApplicationStatus.Pending_Approval))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5741);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Employer Registration Status can only be moved to Recommend for Approval from Pending Verification.";
                        ibusEmployerRegistration.errorMsgList.Add(luMessage);
                    }

                    //“EmployerRegistration Status can only be moved to "Approved " or Rejected from "Pending Approval.”
                    else if (ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Pending_Approval
                      && (movestatus != EmployerRegistrationConstants.ApplicationStatus.Approved
                            && movestatus != EmployerRegistrationConstants.ApplicationStatus.Rejected
                            ))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Employer Registration Status can only be moved to Approved  or Rejected from Recommend for Approval.";
                        ibusEmployerRegistration.errorMsgList.Add(luMessage);
                    }
                    //“EmployerRegistration Status cannot be changed from Approved.”
                    else if (ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Approved
                      && movestatus != EmployerRegistrationConstants.ApplicationStatus.Approved)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Employer Registration Status can only be moved to Approved  or Rejected from Recommend for Approval.";

                        ibusEmployerRegistration.errorMsgList.Add(luMessage);
                    }

                    //“EmployerRegistration Status cannot be changed from Rejected.”
                    else if (ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Rejected
                      && movestatus != EmployerRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Employer Registration Status cannot be changed from Rejected.";

                        ibusEmployerRegistration.errorMsgList.Add(luMessage);
                    }
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void validationEmployerRegistrationstatusflowwithloggeduser(string movestatus)
        {
            try
            {
                entUser lentUser = new entUser();
                lentUser = AdminWrapper.GetUserByUserLoginId(DBInfo.iDBInfo.iUserInfo.userLoginID);

                lentUser = AdminWrapper.GetUserByUserSerialId(lentUser.UserSerialId);

                if (lentUser != null)
                {
                    if (ibusEmployerRegistration.idoBase.iOldColumnValues != null &&
               ibusEmployerRegistration.idoBase.iOldColumnValues.Count > 0)
                    {
                        iPreviousStatusValue = Convert.ToString(ApplicationWrapper.GetOldColumnValue(ibusEmployerRegistration.idoBase.iOldColumnValues["STATUS_VALUE"]));

                        if (iPreviousStatusValue != null && ibusEmployerRegistration.userInfo != null)
                        {
                            entUserGroup lentUserGroup = new entUserGroup();

                            if (ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Pending_Verification)
                            {
                                lentUserGroup = GetUsergroupfromGroupList(lentUser, EmployerRegistrationConstants.ApplicationGroups.EmployerRegistrationVerificationGrp);

                                if (lentUserGroup != null)
                                {
                                    //“A logged-in user is not allowed to change the status as the user is not in a configured group.”
                                    if (ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Pending_Verification
                                      && (movestatus == EmployerRegistrationConstants.ApplicationStatus.Pending_Approval)
                                      && lentUserGroup.StrGroupName != EmployerRegistrationConstants.ApplicationGroups.EmployerRegistrationVerificationGrp)
                                    {
                                        uMessage luMessage = new uMessage();
                                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5746);
                                        luMessage.errorMsgType = messageType.Error;
                                        ibusEmployerRegistration.errorMsgList.Add(luMessage);
                                    }

                                }
                            }

                            if (ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Pending_Approval)
                            {
                                lentUserGroup = GetUsergroupfromGroupList(lentUser, EmployerRegistrationConstants.ApplicationGroups.EmployerRegistrationApprovalGrp);

                                if (lentUserGroup != null)
                                {
                                    //“A logged-in user is not allowed to change the status as the user is not in a configured group.”
                                    if ((ibusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Pending_Approval)
                                      && (movestatus == EmployerRegistrationConstants.ApplicationStatus.Approved
                                            && movestatus == EmployerRegistrationConstants.ApplicationStatus.Rejected
                                            )
                                      && lentUserGroup.StrGroupName != EmployerRegistrationConstants.ApplicationGroups.EmployerRegistrationApprovalGrp)
                                    {
                                        uMessage luMessage = new uMessage();
                                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5746);
                                        luMessage.errorMsgType = messageType.Error;
                                        ibusEmployerRegistration.errorMsgList.Add(luMessage);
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

        #region SendEmailToEmployerForApplicationEndStatus

        private void SendEmailToEmployerForApplicationEndStatus(UserInfo aUserInfo, busEmployerRegistration abusEmployerRegistration)
        {
            try
            {
                if (abusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Approved)
                {
                    SendEmailToEmployerForApproved(aUserInfo, abusEmployerRegistration);
                    SendEmailToEmployerContactForApproved(aUserInfo, abusEmployerRegistration);
                }
                else if (abusEmployerRegistration.idoBase.status_value == EmployerRegistrationConstants.ApplicationStatus.Rejected)
                {
                    SendEmailToEmployerForRejected(aUserInfo, abusEmployerRegistration);
                    SendEmailToEmployerPrimaryContactForRejected(aUserInfo, abusEmployerRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SendEmailToEmployerForRejected(UserInfo aUserInfo, busEmployerRegistration abusEmployerRegistration)
        {
            try
            {

                List<string> paramerters = GetParametersForEmailToEmployerForRejected(abusEmployerRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusEmployerRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.EmployerApplicationRejectedMail, aUserInfo);
                InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmployerRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void InsertEmployerRegistrationEmailHistoryByCommunicationTracking(cdoCommunicationTracking acdoCommunicationTracking, UserInfo aUserInfo, busEmployerRegistration abusEmployerRegistration)
        {
            try
            {
                if (acdoCommunicationTracking != null&& acdoCommunicationTracking.communication_tracking_id>0)
                {
                    busEmployerRegistrationEmailHistory lbusEmployerRegistrationEmailHistory = new busEmployerRegistrationEmailHistory();
                    if (aUserInfo == null)
                    {
                        aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    }
                    lbusEmployerRegistrationEmailHistory.userInfo = aUserInfo;
                    lbusEmployerRegistrationEmailHistory.idoBase.employer_registration_id = abusEmployerRegistration.idoBase.employer_registration_id;
                    lbusEmployerRegistrationEmailHistory.idoBase.email_tracking_id = acdoCommunicationTracking.communication_tracking_id;
                    lbusEmployerRegistrationEmailHistory.idoBase.sent_by = aUserInfo.userLoginID;
                    lbusEmployerRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                    lbusEmployerRegistrationEmailHistory.idoBase.status_value = abusEmployerRegistration.idoBase.status_value;
                    blEmployerRegistrationEmailHistory lblEmployerRegistrationEmailHistory = new blEmployerRegistrationEmailHistory(lbusEmployerRegistrationEmailHistory);
                    lblEmployerRegistrationEmailHistory.SaveEmployerRegistrationEmailHistory();

                    if (ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory == null)
                        ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory = new List<busEmployerRegistrationEmailHistory>();

                    ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory.Add(lbusEmployerRegistrationEmailHistory);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailToEmployerForRejected(busEmployerRegistration abusEmployerRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusEmployerRegistration.idoBase.organization_name);
                if (abusEmployerRegistration != null && abusEmployerRegistration.ilstbusEmployerRegistrationNotes != null && abusEmployerRegistration.ilstbusEmployerRegistrationNotes.Count > 0)
                {
                    busEmployerRegistrationNotes lbusEmployerRegistrationNotes = abusEmployerRegistration.ilstbusEmployerRegistrationNotes.OrderByDescending(x => x.idoBase.employer_registration_notes_id).ToList()[0];
                    if (lbusEmployerRegistrationNotes != null && lbusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason != null && lbusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason.Count > 0)
                    {
                        string rejected_reason = string.Empty;
                        foreach (busEmployerRegistrationNotesRejectionReason lbusEmployerRegistrationNotesRejectionReason in lbusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason)
                        {
                            if (lbusEmployerRegistrationNotesRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                            {
                                if (lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusEmployerRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusEmployerRegistrationNotesRejectionReason.idoBase.other_reason;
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
                if (abusEmployerRegistration != null && abusEmployerRegistration.ilstbusEmployerRegistrationDocument != null && abusEmployerRegistration.ilstbusEmployerRegistrationDocument.Count > 0)
                {
                    string dcoument_reject_reason = string.Empty;
                    foreach (busEmployerRegistrationDocument lbusEmployerRegistrationDocument in abusEmployerRegistration.ilstbusEmployerRegistrationDocument)
                    {
                        if (lbusEmployerRegistrationDocument != null && lbusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason != null && lbusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason.Count > 0)
                        {
                            if (lbusEmployerRegistrationDocument.idoBase.document_status_value == MasterConstants.rejected_constant_value)
                            {
                                if (string.IsNullOrEmpty(dcoument_reject_reason))
                                {
                                    dcoument_reject_reason = lbusEmployerRegistrationDocument.idoBase.document_type_description + ":-" + "\r\n" + "";
                                }
                                else
                                {
                                    dcoument_reject_reason = dcoument_reject_reason + "\r\n\r\n" + lbusEmployerRegistrationDocument.idoBase.document_type_description + ":-" + "\r\n" + "";
                                }

                                foreach (busEmployerRegistrationDocumentRejectionReason lbusEmployerRegistrationDocumentRejectionReason in lbusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason)
                                {
                                    if (lbusEmployerRegistrationDocumentRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                                    {
                                        if (lbusEmployerRegistrationDocumentRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                        {
                                            dcoument_reject_reason = dcoument_reject_reason + "\r\n" + lbusEmployerRegistrationDocumentRejectionReason.idoBase.reason_description;
                                        }
                                        else
                                        {
                                            dcoument_reject_reason = dcoument_reject_reason + "\r\n" + lbusEmployerRegistrationDocumentRejectionReason.idoBase.other_reason;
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
        private List<string> GetParametersForEmailToEmployerPrimaryConatctForRejected(busEmployerRegistration abusEmployerRegistration , busEmployerRegistrationContacts abusEmployerRegistrationContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusEmployerRegistrationContacts.idoBase.contact_first_name + " " + abusEmployerRegistrationContacts.idoBase.contact_sur_name);               
                if (abusEmployerRegistration != null && abusEmployerRegistration.ilstbusEmployerRegistrationNotes != null && abusEmployerRegistration.ilstbusEmployerRegistrationNotes.Count > 0)
                {
                    busEmployerRegistrationNotes lbusEmployerRegistrationNotes = abusEmployerRegistration.ilstbusEmployerRegistrationNotes.OrderByDescending(x => x.idoBase.employer_registration_notes_id).ToList()[0];
                    if (lbusEmployerRegistrationNotes != null && lbusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason != null && lbusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason.Count > 0)
                    {
                        string rejected_reason = string.Empty;
                        foreach (busEmployerRegistrationNotesRejectionReason lbusEmployerRegistrationNotesRejectionReason in lbusEmployerRegistrationNotes.ilstbusEmployerRegistrationNotesRejectionReason)
                        {
                            if (lbusEmployerRegistrationNotesRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                            {
                                if (lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusEmployerRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusEmployerRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusEmployerRegistrationNotesRejectionReason.idoBase.other_reason;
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
               // lstparamerters.Add("Employer");
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private void SendEmailToEmployerContactForApproved(UserInfo aUserInfo, busEmployerRegistration abusEmployerRegistration)
        {
            try
            {
                busEmployerContacts lbusEmployerContacts = GenerateOTPAndSaveinEmployerContact(abusEmployerRegistration);
                string email_id = string.Empty;
                if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase != null)
                {
                    email_id = lbusEmployerContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmployerContactForApproved(abusEmployerRegistration, lbusEmployerContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.EmployerPrimaryContactInternalApprovedMail, aUserInfo);
                    InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmployerRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SendEmailToEmployerPrimaryContactForRejected(UserInfo aUserInfo, busEmployerRegistration abusEmployerRegistration)
        {
            try
            { 
                busEmployerRegistrationContacts lbusEmployerRegistrationContacts = new busEmployerRegistrationContacts();
                lbusEmployerRegistrationContacts = dlBase.Select<busEmployerRegistrationContacts>("select EPC.* from APP_EMPLOYER_REGISTRATION_CONTACTS EPC with(nolock) where EPC.EMPLOYER_REGISTRATION_ID = @EMPLOYER_REGISTRATION_ID", new string[] { "@EMPLOYER_REGISTRATION_ID" }, new object[] { abusEmployerRegistration.idoBase.employer_registration_id }).FirstOrDefault();
                string email_id = string.Empty;
                if (lbusEmployerRegistrationContacts != null && lbusEmployerRegistrationContacts.idoBase != null)
                {
                    email_id = lbusEmployerRegistrationContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmployerPrimaryConatctForRejected(abusEmployerRegistration, lbusEmployerRegistrationContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.EmployerApplicationRejectedMailToPrmiaryContact, aUserInfo);
                    InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmployerRegistration);
                }
               
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        private busEmployerContacts GenerateOTPAndSaveinEmployerContact(busEmployerRegistration abusEmployerRegistration)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                lbusEmployerContacts = dlBase.Select<busEmployerContacts>("select EPC.* from APP_EMPLOYER_CONTACTS EPC with(nolock) left join APP_EMPLOYER EMP with(nolock) on EMP.EMPLOYER_ID = EPC.EMPLOYER_ID where EMP.EMPLOYER_REGISTRATION_ID = @EMPLOYER_REGISTRATION_ID", new string[] { "@EMPLOYER_REGISTRATION_ID" }, new object[] { abusEmployerRegistration.idoBase.employer_registration_id }).FirstOrDefault();
                if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    lbusEmployerContacts.idoBase.otp = Convert.ToInt64(otp);
                    lbusEmployerContacts.idoBase.url_sent_datetime = DateTime.Now;
                    lbusEmployerContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusEmployerContacts;
        }

        private List<string> GetParametersForEmailToEmployerContactForApproved(busEmployerRegistration abusEmployerRegistration, busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {              
                void AddConfigParameter(string param, List<string> lstparamerters)
                {
                    lstparamerters.Add(string.IsNullOrEmpty(param) ? " " : param);
                }               
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmployerRegistration.idoBase.organization_name);
                    lstparamerters.Add(abusEmployerRegistration.idoBase.employer_no);
                    lstparamerters.Add(abusEmployerContacts.idoBase.otp.ToString());                   
                    lstparamerters.Add(GeneratePasswordCreationLinkForEmployerContact(abusEmployerRegistration, abusEmployerContacts));                                     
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

        private string GeneratePasswordCreationLinkForEmployerContact(busEmployerRegistration abusEmployerRegistration, busEmployerContacts abusEmployerContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateEmployerOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(abusEmployerRegistration.idoBase.organization_name);
                    string encrypted_employer_contact_id = string.Empty;
                    string encrypted_employer_mail_id = string.Empty;
                    if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                    {
                        encrypted_employer_contact_id = AESEncryption.AESEncrypt22(abusEmployerContacts.idoBase.employer_contact_id.ToString());
                        encrypted_employer_mail_id = AESEncryption.AESEncrypt22(abusEmployerContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("ReferenceType", encrypted_organization_name);
                    query.Add("ContactId", encrypted_employer_contact_id);
                    query.Add("MailId", encrypted_employer_mail_id);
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

        private void SendEmailToEmployerForApproved(UserInfo aUserInfo, busEmployerRegistration abusEmployerRegistration)
        {
            try
            {

                List<string> paramerters = GetParametersForEmailToEmployerForApproved(abusEmployerRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusEmployerRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.EmployerApplicationApprovedMail, aUserInfo);
                InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmployerRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailToEmployerForApproved(busEmployerRegistration abusEmployerRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusEmployerRegistration.idoBase.organization_name);
                lstparamerters.Add(abusEmployerRegistration.idoBase.employer_no);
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

        private void SaveEmployerRegistration()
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

        private void InsertEmployerRegistrationEmailHistory(busWorkflowElementStepEmailHistory lbusWorkflowElementStepEmailHistory)
        {
            try
            {
                if (lbusWorkflowElementStepEmailHistory != null)
                {
                    if (lbusWorkflowElementStepEmailHistory.icdoCommunicationTracking != null)
                    {
                        busEmployerRegistrationEmailHistory lbusEmployerRegistrationEmailHistory = new busEmployerRegistrationEmailHistory();
                        lbusEmployerRegistrationEmailHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusEmployerRegistrationEmailHistory.idoBase.employer_registration_id = ibusEmployerRegistration.idoBase.employer_registration_id;
                        lbusEmployerRegistrationEmailHistory.idoBase.email_tracking_id = lbusWorkflowElementStepEmailHistory.icdoCommunicationTracking.communication_tracking_id;
                        lbusEmployerRegistrationEmailHistory.idoBase.sent_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusEmployerRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                        lbusEmployerRegistrationEmailHistory.idoBase.status_value = ibusEmployerRegistration.idoBase.status_value;
                        blEmployerRegistrationEmailHistory lblEmployerRegistrationEmailHistory = new blEmployerRegistrationEmailHistory(lbusEmployerRegistrationEmailHistory);
                        lblEmployerRegistrationEmailHistory.SaveEmployerRegistrationEmailHistory();

                        if (ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory == null)
                            ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory = new List<busEmployerRegistrationEmailHistory>();                      
                            lbusEmployerRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(lbusEmployerRegistrationEmailHistory.idoBase.email_tracking_id);
                           ibusEmployerRegistration.ilstbusEmployerRegistrationEmailHistory.Add(lbusEmployerRegistrationEmailHistory);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void InsertEmployerRegistrationAssignOfficer(busWorkflowElementStep abusWorkflowElementStep, decimal actual_tat_in_minutes)
        {
            try
            {
                if (ibusEmployerRegistration.ibusWorkflow != null && ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep != null)
                {
                    busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = new busEmployerRegistrationAssignedOfficerHistory();
                    if (abusWorkflowElementStep.idoBase.element_type_value == "STEP")
                    {
                        lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to = abusWorkflowElementStep.idoBase.assigned_to;
                        lbusEmployerRegistrationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                        lbusEmployerRegistrationAssignedOfficerHistory.idoBase.employer_registration_id = ibusEmployerRegistration.idoBase.employer_registration_id;
                        lbusEmployerRegistrationAssignedOfficerHistory.idoBase.status_value = ibusEmployerRegistration.idoBase.status_value;
                        lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_date = abusWorkflowElementStep.idoBase.assigned_date_time;

                        blEmployerRegistrationAssignedOfficerHistory lblEmployerRegistrationAssignedOfficerHistory = new blEmployerRegistrationAssignedOfficerHistory(lbusEmployerRegistrationAssignedOfficerHistory);
                        lblEmployerRegistrationAssignedOfficerHistory.SaveAssignedOfficerHistory();
                        //AssignAndSendMailNotification();
                    }

                    UpdateAssignOfficerInList(lbusEmployerRegistrationAssignedOfficerHistory, actual_tat_in_minutes);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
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
                lbusWorkflowParams.workflow_id = ibusEmployerRegistration.idoBase.work_flow_id;
                lbusWorkflowParams.workflow_step_id = ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                lbusWorkflowParams.ibusBaseApplication = ibusEmployerRegistration;
                lbusWorkflowParams.assignByWorkLoad = true;
                lbusWorkflowElementStepInformation = lblWorkflow.CompleteWorkflowElementStep(lbusWorkflowParams);
                //new srvMasterServiceUtility().workflowcheck(lbusWorkflowParams);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusWorkflowElementStepInformation;
        }





        private void UpdateEmployerRegistrationApplicationStatus(busEmployerRegistrationNotes abusEmployerRegistrationNotes)
        {
            ibusEmployerRegistration.errorMsgList = new List<uMessage>();
            ibusEmployerRegistration.infoMessge = new uMessage();
            try
            {
                if (ibusEmployerRegistration != null && ibusEmployerRegistration.idoBase != null &&
                    ibusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    switch (abusEmployerRegistrationNotes.idoBase.status_value)
                    {
                        case EmployerRegistrationConstants.ApplicationStatus.Pending_Approval:
                            SubmitEmployerRegistrationForApproval();
                            break;
                        case EmployerRegistrationConstants.ApplicationStatus.Approved:
                            ApproveEmployerRegistration();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ApproveEmployerRegistration()
        {
            try
            {
                if (ibusEmployerRegistration.errorMsgList == null ||
                       ibusEmployerRegistration.errorMsgList.Count == 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage = ibusEmployerRegistration.infoMessge;
                    GenerateEmployer();
                    ibusEmployerRegistration.idoBase.approved_date = DateTime.Now;
                    ibusEmployerRegistration.infoMessge = luMessage;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void GenerateEmployer()
        {
            try
            {
                busEmployer lbusEmployer = SaveEmployer();
                SaveEmployerContact(lbusEmployer);
                SaveEmployerDocument(lbusEmployer);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void SaveEmployerDocument(busEmployer lbusEmployer)
        {
            try
            {
                busEmployerDocuments lbusEmployerDocuments = null;
                if (ibusEmployerRegistration.ilstbusEmployerRegistrationDocument != null && ibusEmployerRegistration.ilstbusEmployerRegistrationDocument.Count > 0)
                {
                    foreach (busEmployerRegistrationDocument lbusEmployerRegistrationDocument in ibusEmployerRegistration.ilstbusEmployerRegistrationDocument)
                    {
                        if (lbusEmployerRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            cdoEmployerDocuments lcdoEmployerDocuments = dlBase.Select<cdoEmployerDocuments>(
                                new string[] { "DOCUMENT_TYPE_VALUE", "EMPLOYER_ID" }, new string[] { "=", "=" },
                                new object[] { lbusEmployerRegistrationDocument.idoBase.document_type_value, lbusEmployer.idoBase.employer_id }).FirstOrDefault();
                            if (lcdoEmployerDocuments == null)
                            {
                                lbusEmployerDocuments = new busEmployerDocuments();
                            }
                            else
                            {
                                lbusEmployerDocuments = new busEmployerDocuments();
                                lbusEmployerDocuments.idoBase = lcdoEmployerDocuments;
                            }
                            if (lbusEmployerDocuments.idoBase != null && lbusEmployer.idoBase != null)
                            {
                                lbusEmployerDocuments.idoBase.employer_id = lbusEmployer.idoBase.employer_id;
                                lbusEmployerDocuments.idoBase.dms_ref_no = lbusEmployerRegistrationDocument.idoBase.dms_ref_no;
                                lbusEmployerDocuments.idoBase.expiry_date = lbusEmployerRegistrationDocument.idoBase.expiry_date;
                                lbusEmployerDocuments.idoBase.document_ref_no = lbusEmployerRegistrationDocument.idoBase.document_ref_no;
                                lbusEmployerDocuments.idoBase.document_file_id = lbusEmployerRegistrationDocument.idoBase.document_file_id;
                                lbusEmployerDocuments.idoBase.document_type_value = lbusEmployerRegistrationDocument.idoBase.document_type_value;
                                lbusEmployerDocuments.idoBase.is_mandatory = lbusEmployerRegistrationDocument.idoBase.is_mandatory;
                                lbusEmployerDocuments.userInfo = DBInfo.iDBInfo.iUserInfo;
                                lbusEmployerDocuments.idoBase.uploaded_date = lbusEmployerRegistrationDocument.idoBase.uploaded_date;

                                blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(lbusEmployerDocuments);
                                lblEmployerDocuments.SaveEmployerDocument();

                                //      blEmployerRegistrationDocumentFile lblEmployerRegistrationDocumentFile
                                //= new blEmployerRegistrationDocumentFile(lbusEmployerRegistrationDocuments.ientMemberDocumentFile);
                                //      lbusEmployerRegistrationDocuments.ientMemberDocumentFile = lblEmployerRegistrationDocumentFile.SaveAndWriteDocumentFile(
                                //          ibusEmployerRegistration.ibusMember.idoBase.member_id);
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

        private void SaveEmployerContact(busEmployer lbusEmployer)
        {
            try
            {
                if (ibusEmployerRegistration.ilstbusEmployerRegistrationContacts != null && ibusEmployerRegistration.ilstbusEmployerRegistrationContacts.Count > 0)
                {
                    List<busEmployerContacts> lstbusEmployerContacts = new List<busEmployerContacts>();

                    foreach (var obj in ibusEmployerRegistration.ilstbusEmployerRegistrationContacts)
                    {
                        busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
                        lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusEmployerContacts.idoBase.employer_id = lbusEmployer.idoBase.employer_id;
                        lbusEmployerContacts.idoBase.contact_first_name = obj.idoBase.contact_first_name;
                        lbusEmployerContacts.idoBase.contact_sur_name = obj.idoBase.contact_sur_name;
                        lbusEmployerContacts.idoBase.contact_mail_id = obj.idoBase.contact_mail_id;
                        lbusEmployerContacts.idoBase.contact_phone_number = obj.idoBase.contact_phone_number;
                        lbusEmployerContacts.idoBase.contact_desingation = obj.idoBase.contact_designation;
                        lbusEmployerContacts.idoBase.status_value = MasterConstants.common.ActiveStatus;
                        lbusEmployerContacts.idoBase.contact_type_value = MasterConstants.common.Contact_Type_Admin;
                        lbusEmployerContacts.idoBase.effective_date = DateTime.Now;

                        blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);

                        if (obj.ientAddress != null)
                        {
                            lbusEmployerContacts.ientAddress = obj.ientAddress;
                            new srvMasterServiceUtility().SaveAddress(lbusEmployerContacts.ientAddress);
                            lbusEmployerContacts.idoBase.address_id = lbusEmployerContacts.ientAddress.AddressId;
                        }
                        lblEmployerContacts.SaveEmployerContact();

                        if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase.employer_contact_id > 0)
                        {
                            lstbusEmployerContacts.Add(lbusEmployerContacts);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private busEmployer SaveEmployer()
        {
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                if (ibusEmployerRegistration.idoBase != null && ibusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                    lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusEmployer.idoBase.employer_registration_id = ibusEmployerRegistration.idoBase.employer_registration_id;
                    lbusEmployer.idoBase.organization_name = ibusEmployerRegistration.idoBase.organization_name;
                    lbusEmployer.idoBase.organization_type_value = ibusEmployerRegistration.idoBase.organization_type_value;
                    lbusEmployer.idoBase.industry_type_value = ibusEmployerRegistration.idoBase.industry_type_value;
                    lbusEmployer.idoBase.email_id = ibusEmployerRegistration.idoBase.email_id;
                    lbusEmployer.idoBase.contact_number = ibusEmployerRegistration.idoBase.contact_number;
                    lbusEmployer.idoBase.has_foreign_shareholder = ibusEmployerRegistration.idoBase.has_foreign_shareholder;
                    lbusEmployer.idoBase.registration_date = ibusEmployerRegistration.idoBase.registration_date;
                    lbusEmployer.idoBase.is_applicable_for_applying_exemption = ibusEmployerRegistration.idoBase.is_applicable_for_applying_exemption;
                    lbusEmployer.idoBase.employer_no = lblEmployer.GenerateEmployerNo();
                    lbusEmployer.idoBase.status_value = MasterConstants.common.ActiveStatus;

                    if (lbusEmployer?.idoBase?.employer_no != null)
                        ibusEmployerRegistration.idoBase.employer_no = lbusEmployer.idoBase.employer_no;

                    if (ibusEmployerRegistration?.ientAddress != null)
                    {
                        lbusEmployer.ientAddress = ibusEmployerRegistration.ientAddress;
                        new srvMasterServiceUtility().SaveAddress(lbusEmployer.ientAddress);
                        lbusEmployer.idoBase.address_id = lbusEmployer.ientAddress.AddressId;
                    }

                    lblEmployer.Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusEmployer;
        }

        private void SubmitEmployerRegistrationForApproval()
        {
            try
            {
                if (ibusEmployerRegistration.errorMsgList == null)
                    ibusEmployerRegistration.errorMsgList = new List<uMessage>();

                if (ibusEmployerRegistration != null && ibusEmployerRegistration.idoBase != null)
                {
                    if (ibusEmployerRegistration.errorMsgList == null || ibusEmployerRegistration.errorMsgList.Count == 0)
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


        static object _RefNoNoLock = new object();
        private string GenerateEmployerRegistrationReferenceNO()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusEmployerRegistration.idoBase.registration_ref_no))
                {
                    DataSet dt = dlBase.SelectSP(EmployerRegistrationConstants.SP.RefNo_SP, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { EmployerRegistrationConstants.ReferenceNoConst.RefNo_Config_ID, EmployerRegistrationConstants.ReferenceNoConst.RefNo_Config_Constatnt, EmployerRegistrationConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusEmployerRegistration.idoBase.registration_ref_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusEmployerRegistration.idoBase.registration_ref_no;
            }
        }

        public void CreateNewEmployerRegistration()
        {
            if (ibusEmployerRegistration != null)
            {
                ibusEmployerRegistration.idoBase.status_value = EmployerRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusEmployerRegistration.idoBase.has_foreign_shareholder = MasterConstants.NoConst;
                ibusEmployerRegistration.idoBase.registration_printed = MasterConstants.NoConst;
                iDLBase.UpdateConfigValueDescription();
            }
        }

        public void SaveEmployerRegistrationBasicInfo()
        {
            try
            {
                ValidateMandatoryFields();
                CheckEnderedEmployerdetailAlreadyinSystem();

                if (ibusEmployerRegistration.errorMsgList == null || ibusEmployerRegistration.errorMsgList.Count == 0)
                {
                    ibusEmployerRegistration.idoBase.registration_ref_no = GenerateEmployerRegistrationReferenceNO();

                    Save();

                    if (ibusEmployerRegistration.ientAddress != null)
                    {
                        SaveEmployerRegistrationAddress();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
        }

        private void CheckEnderedEmployerdetailAlreadyinSystem()
        {
            try
            {
                if (ibusEmployerRegistration.errorMsgList == null || ibusEmployerRegistration.errorMsgList.Count == 0)
                {
                    CheckIfOrganizationNameAlreadyExists();

                    CheckIfEmployerEmailAlreadyExists();

                    CheckIfEmployerMobileAlreadyExists();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckIfEmployerMobileAlreadyExists()
        {
            try
            {


                //cdoEmployerRegistration cdoEmployerRegistration = dlBase.Select<cdoEmployerRegistration>(
                //        new string[] { "CONTACT_NUMBER", "EMPLOYER_REGISTRATION_ID" },
                //        new string[] { "=", "!=" },
                //        new object[] { ibusEmployerRegistration.idoBase.contact_number, ibusEmployerRegistration.idoBase.employer_registration_id }
                //        ).FirstOrDefault();

                string Qruery = @"select * from APP_EMPLOYER_REGISTRATION with(nolock) where CONTACT_NUMBER = @CONTACT_NUMBER and EMPLOYER_REGISTRATION_ID != @EMPLOYER_REGISTRATION_ID
                                        and STATUS_VALUE not in ('REJEC')";


                busEmployerRegistration lbusEmployerRegistration = dlBase.Select<busEmployerRegistration>(Qruery,
                    new string[] { "@CONTACT_NUMBER", "@EMPLOYER_REGISTRATION_ID" },
                    new object[] { ibusEmployerRegistration.idoBase.contact_number, ibusEmployerRegistration.idoBase.employer_registration_id }
                    ).FirstOrDefault();

                if (lbusEmployerRegistration != null && lbusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    if (ibusEmployerRegistration.errorMsgList == null)
                        ibusEmployerRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2001);// Entered Contact Number already used by another employer.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckIfEmployerEmailAlreadyExists()
        {
            try
            {
                //cdoEmployerRegistration cdoEmployerRegistration = dlBase.Select<cdoEmployerRegistration>(
                //    new string[] { "EMAIL_ID", "EMPLOYER_REGISTRATION_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmployerRegistration.idoBase.email_id, ibusEmployerRegistration.idoBase.employer_registration_id }
                //    ).FirstOrDefault();

                string Qruery = @"select * from APP_EMPLOYER_REGISTRATION with(nolock) where EMAIL_ID = @EMAIL_ID and EMPLOYER_REGISTRATION_ID != @EMPLOYER_REGISTRATION_ID
                                        and STATUS_VALUE not in ('REJEC')";


                busEmployerRegistration lbusEmployerRegistration = dlBase.Select<busEmployerRegistration>(Qruery,
                    new string[] { "@EMAIL_ID", "@EMPLOYER_REGISTRATION_ID" },
                    new object[] { ibusEmployerRegistration.idoBase.email_id, ibusEmployerRegistration.idoBase.employer_registration_id }
                    ).FirstOrDefault();

                if (lbusEmployerRegistration != null && lbusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    if (ibusEmployerRegistration.errorMsgList == null)
                        ibusEmployerRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4502);// Entered Email already used by another employer.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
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
                //cdoEmployerRegistration cdoEmployerRegistration = dlBase.Select<cdoEmployerRegistration>(
                //    new string[] { "ORGANIZATION_NAME", "EMPLOYER_REGISTRATION_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmployerRegistration.idoBase.organization_name, ibusEmployerRegistration.idoBase.employer_registration_id }
                //    ).FirstOrDefault() ;

                string Qruery = @"select * from APP_EMPLOYER_REGISTRATION with(nolock) where LOWER(TRIM(ORGANIZATION_NAME)) = @ORGANIZATION_NAME 
                                    and EMPLOYER_REGISTRATION_ID != @EMPLOYER_REGISTRATION_ID";

                cdoEmployerRegistration cdoEmployerRegistration = dlBase.Select<cdoEmployerRegistration>(
                    Qruery, new string[] { "@ORGANIZATION_NAME", "@EMPLOYER_REGISTRATION_ID" },
                    new object[] { ibusEmployerRegistration.idoBase.organization_name.ToLower().Trim(), ibusEmployerRegistration.idoBase.employer_registration_id }
                    ).FirstOrDefault();

                if (cdoEmployerRegistration != null && cdoEmployerRegistration.employer_registration_id > 0)
                {
                    if (ibusEmployerRegistration.errorMsgList == null)
                        ibusEmployerRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2003);//Organization Name already Exists
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveEmployerRegistrationAddress()
        {
            try
            {
                if (ibusEmployerRegistration.idoBase != null && ibusEmployerRegistration.idoBase.employer_registration_id > 0 &&
                    ibusEmployerRegistration.ientAddress != null)
                {
                    ibusEmployerRegistration.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusEmployerRegistration.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Employer_Registration;
                    ibusEmployerRegistration.ientAddress = SaveAddress();

                    if (ibusEmployerRegistration.ientAddress != null && ibusEmployerRegistration.ientAddress.AddressId > 0 &&
                        ibusEmployerRegistration.ientAddress.UpdateSeq == 0)
                    {
                        ibusEmployerRegistration.idoBase.address_id = ibusEmployerRegistration.ientAddress.AddressId;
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
                if (ibusEmployerRegistration.ientAddress != null)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusEmployerRegistration.ientAddress = lInternalServiceLogic.SavePortalAddress(ibusEmployerRegistration.ientAddress);

                }

                return ibusEmployerRegistration.ientAddress;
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
                if (string.IsNullOrWhiteSpace(ibusEmployerRegistration.idoBase.organization_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2004);//Organization Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmployerRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2005);//Organization Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmployerRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2006);//Industry Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
                }
                else if (string.IsNullOrWhiteSpace(ibusEmployerRegistration.idoBase.other_industry_type) &&
                    ibusEmployerRegistration.idoBase.organization_type_value == EmployerRegistrationConstants.IndustryTypeConstatnt.Other_Industry)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2007);//Other Type Description can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmployerRegistration.idoBase.email_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2008);// Email can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmployerRegistration.idoBase.contact_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2009);// Contact Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistration.errorMsgList.Add(luMessage);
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
                ibusEmployerRegistration.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusEmployerRegistration.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusEmployerRegistration.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusEmployerRegistration.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusEmployerRegistration.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusEmployerRegistration.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
                return ibusEmployerRegistration.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveEmployerRegistrationPrimaryContact(busEmployerRegistrationContacts lbusEmployerRegistrationContacts)
        {
            try
            {
                if (lbusEmployerRegistrationContacts != null && lbusEmployerRegistrationContacts.idoBase != null &&
                    lbusEmployerRegistrationContacts.idoBase.employer_registration_id > 0)
                {

                    blEmployerRegistrationContacts lblEmployerRegistrationContacts = new blEmployerRegistrationContacts(lbusEmployerRegistrationContacts);
                    lblEmployerRegistrationContacts.SaveEmployerRegistrationPrimaryContact();
                    if (lbusEmployerRegistrationContacts.errorMsgList != null && lbusEmployerRegistrationContacts.errorMsgList.Count > 0)
                    {
                        ibusEmployerRegistration.errorMsgList.AddRange(lbusEmployerRegistrationContacts.errorMsgList);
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

        private void LoadandSaveEmployerRegistrationDocument()
        {
            try
            {
                if (ibusEmployerRegistration.ilstbusEmployerRegistrationDocument == null || ibusEmployerRegistration.ilstbusEmployerRegistrationDocument.Count == 0)
                {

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
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void UpdateAssignOfficerInList(busEmployerRegistrationAssignedOfficerHistory abusEmployerRegistrationAssignedOfficerHistory, decimal actual_tat_in_minutes)
        {
            try
            {
                if (ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory != null && ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.Count > 0)
                {
                    busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.employer_registration_assigned_officer_history_id).FirstOrDefault();

                    int index = ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.IndexOf(lbusEmployerRegistrationAssignedOfficerHistory);

                    lbusEmployerRegistrationAssignedOfficerHistory.idoBase.tat = Convert.ToString(actual_tat_in_minutes); 
                    int days = 0;
                    int hours = 0;
                    int minutes = 0;
                    blWorkflow.ConvertMinutesToWorkingTime(Convert.ToInt32(actual_tat_in_minutes), out days, out hours, out minutes);
                    lbusEmployerRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_days = days;
                    lbusEmployerRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_hours = hours;
                    lbusEmployerRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_minutes = minutes;
                    blEmployerRegistrationAssignedOfficerHistory lblEmployerRegistrationAssignedOfficerHistory = new blEmployerRegistrationAssignedOfficerHistory(lbusEmployerRegistrationAssignedOfficerHistory);
                    lblEmployerRegistrationAssignedOfficerHistory.Save();
                    ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory[index] = lbusEmployerRegistrationAssignedOfficerHistory;
                }
                if (!string.IsNullOrWhiteSpace(abusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to))
                {
                    abusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_by);

                    abusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusEmployerRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                    if (ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory == null)
                        ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory = new List<busEmployerRegistrationAssignedOfficerHistory>();

                    ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.Add(abusEmployerRegistrationAssignedOfficerHistory);
                }
                ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory = ibusEmployerRegistration.ilstbusEmployerRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.employer_registration_assigned_officer_history_id).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw;
            }
        }

        #region SubmitEmployerRegistration
        public long SumbitandEmployerRegistration()
        {
            try
            {
                string DMSFOlderId = "";
                ///1. Save Employerbasinc infor

                ibusEmployerRegistration.idoBase.status_value = EmployerRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusEmployerRegistration.idoBase.registration_date = DateTime.Now;
                SaveEmployerRegistrationBasicInfo();

                if (ibusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    if (ibusEmployerRegistration.ibusEmployerRegistrationPrimaryContact != null && ibusEmployerRegistration.ibusEmployerRegistrationPrimaryContact.idoBase != null)
                    {
                        ///1. Save Contact Info
                        ibusEmployerRegistration.ibusEmployerRegistrationPrimaryContact.idoBase.employer_registration_id = ibusEmployerRegistration.idoBase.employer_registration_id;
                        SaveEmployerRegistrationPrimaryContact(ibusEmployerRegistration.ibusEmployerRegistrationPrimaryContact);

                        if (ibusEmployerRegistration.ibusEmployerRegistrationPrimaryContact.errorMsgList != null &&
                            ibusEmployerRegistration.ibusEmployerRegistrationPrimaryContact.errorMsgList.Count > 0)
                        {
                            if (ibusEmployerRegistration.errorMsgList == null)
                                ibusEmployerRegistration.errorMsgList = new List<uMessage>();

                            ibusEmployerRegistration.errorMsgList.AddRange(ibusEmployerRegistration.ibusEmployerRegistrationPrimaryContact.errorMsgList);
                            return 0;
                        }

                        ibusEmployerRegistration.idoBase.Folder_Id = CreateDMSFolderforEmployerRegistration();

                        Save();

                    }
                }
                return ibusEmployerRegistration.idoBase.Folder_Id;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private long CreateDMSFolderforEmployerRegistration()
        {
            try
            {
                long FolderId = blDMS.CreateDMSFolderforRegistration(MasterConstants.ReferenceType.Employer_Registration, ibusEmployerRegistration.idoBase.registration_ref_no);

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
                if (ibusEmployerRegistration != null && ibusEmployerRegistration.idoBase != null && ibusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    ibusEmployerRegistration.idoBase.status_value = EmployerRegistrationConstants.ApplicationStatus.Pending_Verification;
                    Save();
                    InitiateWorkflow();
                    SendEmailToEmployer();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToEmployer()
        {
            try
            {
                List<string> paramerters = GetParametersForEmail();
                UserInfo lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(ibusEmployerRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.EmployerApplicationSubmittedMail, lUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForEmail()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(ibusEmployerRegistration.idoBase.organization_name);
                lstparamerters.Add(ibusEmployerRegistration.idoBase.registration_ref_no);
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
                throw ex;
            }
            return lstparamerters;
        }

        private void InitiateWorkflow()
        {
            try
            {
                if (ibusEmployerRegistration.idoBase.work_flow_id == 0)
                {
                    busWorkflow lbusWorkflow = new busWorkflow();
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    blWorkflow lblWorkflow = new blWorkflow(lbusWorkflow);
                    lbusWorkflowParams.workflow_template_guid = AdminWrapper.GetMetadataValueBasedOnMetadataName(EmployerRegistrationConstants.Workflow_Configuration.Config_Id, EmployerRegistrationConstants.Workflow_Configuration.Constant, EmployerRegistrationConstants.Workflow_Configuration.Workflow_Template_MetadataName);
                    //lbusWorkflowParams.workflow_template_guid = "1dbaf218-deef-49a9-a018-246814d54a51";
                    lbusWorkflowParams.source_ref_value = EmployerRegistrationConstants.Workflow_Configuration.Constant;
                    lbusWorkflowParams.source_ref_id = EmployerRegistrationConstants.Workflow_Configuration.Config_Id;
                    lbusWorkflowParams.source_primary_key = ibusEmployerRegistration.idoBase.employer_registration_id;
                    lbusWorkflowParams.source_ref_no = ibusEmployerRegistration.idoBase.registration_ref_no;
                    lbusWorkflowParams.assignToInitiator = false;
                    lbusWorkflowParams.assignByWorkLoad = true;
                    ibusEmployerRegistration.ibusWorkflow = lblWorkflow.InitiateWorkflow(lbusWorkflowParams);
                    ibusEmployerRegistration.idoBase.work_flow_id = lbusWorkflow.idoBase.workflow_id;
                    new blBase(ibusEmployerRegistration).Save();

                    InsertEmployerRegistrationAssignOfficer(ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep, ibusEmployerRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.actual_tat_in_minutes);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entStringData3 CheckEmployerRegistrationStatusCheck(string data)
        {
            try
            {
                entStringData3 lentStringData3 = new entStringData3();
                if (!string.IsNullOrWhiteSpace(data))
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_GenerateEmployerRegistrationStatusInfo",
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


        #endregion

        public byte[] PrintSumbittedEmployerRegistrationApplication()
        {
            byte[] byteResult = null;
            try
            {
                if (ibusEmployerRegistration != null && ibusEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    Open();
                    LoadEmployerRegistrationChildDetails();
                    using (ExternalTemplateService lExternalTemplateService = new ExternalTemplateService())
                    {
                        byteResult = lExternalTemplateService.PrintAppliedEmployerRegisteredApplication(ibusEmployerRegistration);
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
        public void SaveEmplyerRegistration()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
        }

    }
}
