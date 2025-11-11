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
using static ApplicationConstants.InstitutionRegistrationConstants;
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
            ApplicationWrapper.SetUserInfo();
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

        private void UpdateStatusHistory()
        {
            try
            {
                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.Count > 0)
                {
                    busInstitutionRegistrationStatusHistory llbusInstitutionRegistrationStatusHistory = ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.OrderByDescending(x => x.idoBase.institution_registration_status_history_id).FirstOrDefault();
                    int index = ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.IndexOf(llbusInstitutionRegistrationStatusHistory);
                    if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Count > 0)
                    {
                        busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Where(x => x.idoBase.status_value == llbusInstitutionRegistrationStatusHistory.idoBase.status_value).OrderByDescending(x => x.idoBase.institution_registration_assigned_officer_history_id).FirstOrDefault();
                        if (lbusInstitutionRegistrationAssignedOfficerHistory != null && lbusInstitutionRegistrationAssignedOfficerHistory.idoBase != null)
                        {
                            llbusInstitutionRegistrationStatusHistory.idoBase.tat_in_hours = Convert.ToDecimal(lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.tat);
                            llbusInstitutionRegistrationStatusHistory.idoBase.worked_tat_in_days = lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_days;
                            llbusInstitutionRegistrationStatusHistory.idoBase.worked_tat_in_hours = lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_hours;
                            llbusInstitutionRegistrationStatusHistory.idoBase.worked_tat_in_minutes = lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_minutes;
                            blInstitutionRegistrationStatusHistory llblInstitutionRegistrationStatusHistory = new blInstitutionRegistrationStatusHistory(llbusInstitutionRegistrationStatusHistory);
                            llblInstitutionRegistrationStatusHistory.Save();
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory[index] = llbusInstitutionRegistrationStatusHistory;
                        }
                    }
                }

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

                ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.Reverse();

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
                    IsAssigedToCurrentOfficer();

                }
                else
                {
                    uMessage luMessage = new uMessage();
                    //luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5701);
                    luMessage.errorMsgType = messageType.Error;
                    luMessage.errorMsg = "Institution Rejistration Id can not be empty";
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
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
                if (ibusInstitutionRegistration.idoBase.status_value != InstitutionRegistrationConstants.ApplicationStatus.Approved)
                {
                    if (ibusInstitutionRegistration?.idoBase?.registration_date != null)
                    {
                        long obj = ((long)(DateTime.Now - ibusInstitutionRegistration.idoBase.registration_date).TotalDays);

                        //8 Elappsed day configured
                        long ElapsedDay = 8 - obj;

                        ibusInstitutionRegistration.idoBase.str_expiry_comment = string.Format("{0} Days More", ElapsedDay);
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
                lbusWorkflowParams.workflow_id = ibusInstitutionRegistration.idoBase.work_flow_id;
                blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                if (ibusInstitutionRegistration.ibusWorkflow == null)
                    ibusInstitutionRegistration.ibusWorkflow = new busWorkflow();



               // string ElapsedDays = lblWorkflow.CalculateRemainingTotalTAT(lbusWorkflowParams.workflow_id);


                if (ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                    ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void LoadInstitutionRegistrationChildDetails()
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
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory = blBase.GetList<busInstitutionRegistrationStatusHistory>(ldtset.Tables[0]).OrderByDescending(x => x.idoBase.institution_registration_status_history_id).ToList();
                            if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.Count > 0)
                            {
                                for (int i = 0; i < ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory.Count; i++)
                                {
                                    DataRow row = ldtset.Tables[0].Rows[i];
                                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory[i].idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory[i].idoBase.changed_by);

                                    if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory[i].idoBase.changed_by_full_name))
                                    {
                                        ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory[i].idoBase.changed_by_full_name = ibusInstitutionRegistration.ilstbusInstitutionRegistrationStatusHistory[i].idoBase.changed_by;
                                    }
                                }
                            }
                        }
                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts = blBase.GetList<busInstitutionRegistrationContacts>(ldtset.Tables[1]).OrderByDescending(x => x.idoBase.institution_registration_contact_id).ToList();

                            foreach (busInstitutionRegistrationContacts lbusInstitutionRegistrationContacts in ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts)
                            {
                                lbusInstitutionRegistrationContacts.ientAddress = LoadAddress(lbusInstitutionRegistrationContacts.idoBase.contact_address_id);
                            }

                            if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts.Count == 1)
                            {
                                ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact = ibusInstitutionRegistration.ilstbusInstitutionRegistrationContacts[0];
                            }
                        }
                        List<busInstitutionRegistrationDocumentRejectionReason> lstbusInstitutionRegistrationDocumentRejectionReason = new List<busInstitutionRegistrationDocumentRejectionReason>();
                        if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                        {
                            lstbusInstitutionRegistrationDocumentRejectionReason = blBase.GetList<busInstitutionRegistrationDocumentRejectionReason>(ldtset.Tables[6]);
                        }

                        List<busInstitutionRegistrationNotesRejectionReason> lstbusInstitutionRegistrationNotesRejectionReason = new List<busInstitutionRegistrationNotesRejectionReason>();
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            lstbusInstitutionRegistrationNotesRejectionReason = blBase.GetList<busInstitutionRegistrationNotesRejectionReason>(ldtset.Tables[7]);
                        }
                        if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                        {
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes = blBase.GetList<busInstitutionRegistrationNotes>(ldtset.Tables[2]).OrderByDescending(x => x.idoBase.institution_registration_notes_id).ToList();
                            if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.Count > 0)
                            {
                                foreach (busInstitutionRegistrationNotes lbusInstitutionRegistrationNotes in ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes)
                                {
                                    lbusInstitutionRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusInstitutionRegistrationNotes.idoBase.entered_by);
                                    if (lstbusInstitutionRegistrationNotesRejectionReason != null && lstbusInstitutionRegistrationNotesRejectionReason.Count > 0)
                                    {
                                        lbusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason = lstbusInstitutionRegistrationNotesRejectionReason.Where(x => x.idoBase.institution_registration_notes_id == lbusInstitutionRegistrationNotes.idoBase.institution_registration_notes_id).ToList();
                                    }
                                }
                                ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.Reverse();
                            }
                        }
                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory = blBase.GetList<busInstitutionRegistrationAssignedOfficerHistory>(ldtset.Tables[3]).OrderByDescending(x => x.idoBase.institution_registration_assigned_officer_history_id).ToList();

                            if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Count > 0)
                            {
                                foreach (busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory in ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory)
                                {
                                    lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by);
                                    lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                                    if (string.IsNullOrWhiteSpace(lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name))
                                    {
                                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by;
                                    }
                                }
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
                                    if (lstbusInstitutionRegistrationDocumentRejectionReason != null && lstbusInstitutionRegistrationDocumentRejectionReason.Count > 0)
                                    {
                                        doc.ilstbusInstitutionRegistrationDocumentRejectionReason = lstbusInstitutionRegistrationDocumentRejectionReason.Where(x => x.idoBase.institution_registration_document_id == doc.idoBase.institution_registration_document_id).ToList();
                                    }
                                }
                                ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument.AddRange(lstbusInstitutionRegistrationDocument);
                            }
                        }
                        if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        {
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory = blBase.GetList<busInstitutionRegistrationEmailHistory>(ldtset.Tables[5]).OrderByDescending(x => x.idoBase.institution_registration_email_history_id).ToList();
                            if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory.Count > 0)
                            {
                                ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory.RemoveAll(id => id.idoBase.email_tracking_id == 0);
                                foreach (busInstitutionRegistrationEmailHistory lbusInstitutionRegistrationEmailHistory in ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory)
                                {
                                    lbusInstitutionRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.GetCommunicationTrackingInformationbyCommunicationTrackingId(lbusInstitutionRegistrationEmailHistory.idoBase.email_tracking_id);
                                }
                            }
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
                if (abusInstitutionRegistrationDocument?.idoBase?.expiry_date != null && ibusInstitutionRegistration?.idoBase?.registration_date != null)
                {
                    long obj = ((long)(abusInstitutionRegistrationDocument.idoBase.expiry_date.Value.Date - ibusInstitutionRegistration.idoBase.registration_date.Date).TotalDays);
                    long expired = ((long)(abusInstitutionRegistrationDocument.idoBase.expiry_date.Value.Date - DateTime.Now.Date).TotalDays);

                    if (obj > 0)
                    {
                        abusInstitutionRegistrationDocument.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", obj);
                    }
                    if(expired<0)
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


        public void SaveInstitutionRegistrationAssignedOfficerManualAssign(busInstitutionRegistrationAssignedOfficerHistory abusInstitutionRegistrationAssignedOfficerHistory)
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
                        InsertInstitutionRegistrationAssignOfficer(lbusWorkflowElementStep, lbusWorkflowElementStep.idoBase.actual_tat_in_minutes);

                        //busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                        //entUser lbusUser = AdminWrapper.GetUserByUserLoginId(abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                        ////SendMailNotification(lbusUser);
                        //ibusInstitutionRegistration.infoMessge = abusInstitutionRegistrationAssignedOfficerHistory.infoMessge;
                        IsAssigedToCurrentOfficer();

                    }
                    else
                    {
                        // "The plan draft was Already assigned to the selected user."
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

                    ShowSelfAssingedAndReAssinged(lbusInstitutionRegistrationAssignedOfficerHistory);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ShowSelfAssingedAndReAssinged(busInstitutionRegistrationAssignedOfficerHistory? lbusInstitutionRegistrationAssignedOfficerHistory)
        {
            try
            {
                ibusInstitutionRegistration.idoBase.bln_show_self_assign_btn = false;
                ibusInstitutionRegistration.idoBase.bln_show_re_assign_btn = false;
                ibusInstitutionRegistration.idoBase.bln_is_assigned_officer = false;

                if (ibusInstitutionRegistration.userInfo == null)
                {
                    ibusInstitutionRegistration.userInfo = new Galaxy.Common.UserInfo();
                    ApplicationWrapper.SetUserInfo();
                }
                entUserList lentUserList = new entUserList();
                if (lbusInstitutionRegistrationAssignedOfficerHistory != null && lbusInstitutionRegistrationAssignedOfficerHistory.idoBase != null && lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.institution_registration_assigned_officer_history_id > 0)
                {
                    lentUserList = AdminWrapper.GetUsersByConfiguredGroup(
                        InstitutionRegistrationConstants.ApplicationStatus.Status_Id,
                        ibusInstitutionRegistration.idoBase.status_value,
                        InstitutionRegistrationConstants.ApplicationGroups.InstitutionRegistrationGroup);

                    if (lentUserList.IlstUser != null && lentUserList.IlstUser.Count > 0)
                    {
                        if (lentUserList.IlstUser.Any(x => x.UserLoginId == DBInfo.iDBInfo.iUserInfo.userLoginID))
                        {
                            entUser lbusUser = lentUserList.IlstUser.Where(x => x.UserLoginId == DBInfo.iDBInfo.iUserInfo.userLoginID).FirstOrDefault();
                            if (lbusUser != null)
                            {
                                // ReAssign
                                if (lbusUser.UserLoginId == lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to)
                                {
                                    ibusInstitutionRegistration.idoBase.bln_is_assigned_officer = true;
                                    ibusInstitutionRegistration.idoBase.bln_show_re_assign_btn = true;
                                }

                                // Self Assign
                                else
                                {
                                    ibusInstitutionRegistration.idoBase.bln_is_assigned_officer = false;
                                    ibusInstitutionRegistration.idoBase.bln_show_self_assign_btn = true;
                                }
                            }
                        }
                        else
                        {
                            ibusInstitutionRegistration.idoBase.bln_is_assigned_officer = false;
                            ibusInstitutionRegistration.idoBase.bln_show_self_assign_btn = false;
                            ibusInstitutionRegistration.idoBase.bln_show_re_assign_btn = false;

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
                        InsertInstitutionRegistrationAssignOfficer(lbusWorkflowElementStep, lbusWorkflowElementStep.idoBase.actual_tat_in_minutes);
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
                        // "The plan draft was Already assigned to the selected user."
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
                    //validationInstitutionRegistrationstatusflow(abusInstitutionRegistrationNotes.idoBase.status_value);
                    validationInstitutionRegistrationstatusflowwithloggeduser(abusInstitutionRegistrationNotes.idoBase.status_value);
                    validationInstitutionRegistrationNotes(abusInstitutionRegistrationNotes);
                    
                    if (ibusInstitutionRegistration.errorMsgList == null || ibusInstitutionRegistration.errorMsgList.Count == 0)
                    {
                        UpdateInstitutionRegistrationApplicationStatus(abusInstitutionRegistrationNotes);
                        ibusInstitutionRegistration.idoBase.status_value = abusInstitutionRegistrationNotes.idoBase.status_value;
                        if (ibusInstitutionRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Approved)
                        {
                            ibusInstitutionRegistration.idoBase.approved_date = DateTime.Now;
                        }
                        //AssignAndSendMailNotification();
                        //IsAssigedToCurrentOfficer();
                        busWorkflowElementStepInformation lbusWorkflowElementStepInformation = CompleteWorkflowElementStep();
                        InsertInstitutionRegistrationAssignOfficer(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep, lbusWorkflowElementStepInformation.ibusWorkflowElementCompletedStep.idoBase.actual_tat_in_minutes);
                        if (ibusInstitutionRegistration.idoBase.status_value != AgentRegistrationConstants.ApplicationStatus.Approved && ibusInstitutionRegistration.idoBase.status_value != AgentRegistrationConstants.ApplicationStatus.Rejected)
                        {
                            InsertInstitutionRegistrationEmailHistory(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep.ibusWorkflowElementStepEmailHistory);
                        }
                        blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(ibusInstitutionRegistration);
                        lblInstitutionRegistration.SaveInstitutionRegistration();
                    }
                }
                if (abusInstitutionRegistrationNotes.userInfo == null)
                {
                    abusInstitutionRegistrationNotes.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusInstitutionRegistration.errorMsgList == null || ibusInstitutionRegistration.errorMsgList.Count == 0)
                {
                    blInstitutionRegistrationNotes lblInstitutionRegistrationNotes = new blInstitutionRegistrationNotes(abusInstitutionRegistrationNotes);
                    lblInstitutionRegistrationNotes.SaveInstitutionRegistrationNotes();

                    if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes == null)
                        ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes = new List<busInstitutionRegistrationNotes>();
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.Add(abusInstitutionRegistrationNotes);
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes = ibusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.OrderByDescending(x => x.idoBase.institution_registration_notes_id).ToList();
                    SendMailtoEmpolyerandContact();
                }
                    
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void validationInstitutionRegistrationNotes(busInstitutionRegistrationNotes abusInstitutionRegistrationNotes)
        {
            try
            {
                if (abusInstitutionRegistrationNotes.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Rejected || abusInstitutionRegistrationNotes.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.recommond_for_refusal)
                {
                    if (abusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason != null && abusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason.Count > 0 && abusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason.Any(x => x.idoBase.is_checked == MasterConstants.YesConst))
                    {

                    }
                    else
                    {
                        if (ibusInstitutionRegistration.errorMsgList == null)
                            ibusInstitutionRegistration.errorMsgList = new List<uMessage>();

                        ibusInstitutionRegistration.errorMsgList.Add(new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2524), errorMsgType = messageType.Error });
                    }
                }
                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument.Count > 0)
                {
                    if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument == null || 
    ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument.Any(x => 
        string.IsNullOrEmpty(x.idoBase.document_status_value)))
                    {
                        if (ibusInstitutionRegistration.errorMsgList == null)
                            ibusInstitutionRegistration.errorMsgList = new List<uMessage>();

                        ibusInstitutionRegistration.errorMsgList.Add(new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3527), errorMsgType = messageType.Error });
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
                if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Approved || ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Rejected)
                {
                    Thread SecondThread = null;
                    SecondThread = new Thread(
                   new ThreadStart(() => SendEmailToInstitutionForApplicationEndStatus(ibusInstitutionRegistration.userInfo, ibusInstitutionRegistration)));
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
                        luMessage.errorMsg = "Institution Registration Status can only be moved to Recommend for Approval from Pending Verification.";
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
                        luMessage.errorMsg = "Institution Registration Status can only be moved to Approved  or Rejected from Recommend for Approval.";
                        ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                    }
                    //“InstitutionRegistration Status cannot be changed from Approved.”
                    else if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Approved
                      && movestatus != InstitutionRegistrationConstants.ApplicationStatus.Approved)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Institution Registration Status can only be moved to Approved  or Rejected from Recommend for Approval.";

                        ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                    }

                    //“InstitutionRegistration Status cannot be changed from Rejected.”
                    else if (ibusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Rejected
                      && movestatus != InstitutionRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Institution Registration Status cannot be changed from Rejected.";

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

        #region SendEmailToInstitutionForApplicationEndStatus

        private void SendEmailToInstitutionForApplicationEndStatus(UserInfo aUserInfo, busInstitutionRegistration abusInstitutionRegistration)
        {
            try
            {
                if (abusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Approved)
                {
                    SendEmailToInstitutionForApproved(aUserInfo, abusInstitutionRegistration);
                    SendEmailToInstitutionContactForApproved(aUserInfo, abusInstitutionRegistration);
                }
                else if (abusInstitutionRegistration.idoBase.status_value == InstitutionRegistrationConstants.ApplicationStatus.Rejected)
                {
                    SendEmailToInstitutionForRejected(aUserInfo, abusInstitutionRegistration);
                    SendEmailToInstitutionPrimaryContactForRejected(aUserInfo, abusInstitutionRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SendEmailToInstitutionForRejected(UserInfo aUserInfo, busInstitutionRegistration abusInstitutionRegistration)
        {
            try
            {

                List<string> paramerters = GetParametersForEmailToInstitutionForRejected(abusInstitutionRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusInstitutionRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.InstitutionApplicationRejectedMail, aUserInfo);
                InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusInstitutionRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(cdoCommunicationTracking acdoCommunicationTracking, UserInfo aUserInfo, busInstitutionRegistration abusInstitutionRegistration)
        {
            try
            {
                if (acdoCommunicationTracking != null&& acdoCommunicationTracking.communication_tracking_id>0)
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

                    if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory == null)
                        ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory = new List<busInstitutionRegistrationEmailHistory>();

                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory.Add(lbusInstitutionRegistrationEmailHistory);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailToInstitutionForRejected(busInstitutionRegistration abusInstitutionRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusInstitutionRegistration.idoBase.organization_name);
                if (abusInstitutionRegistration != null && abusInstitutionRegistration.ilstbusInstitutionRegistrationNotes != null && abusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.Count > 0)
                {
                    busInstitutionRegistrationNotes lbusInstitutionRegistrationNotes = abusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.OrderByDescending(x => x.idoBase.institution_registration_notes_id).ToList()[0];
                    if (lbusInstitutionRegistrationNotes != null && lbusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason != null && lbusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason.Count > 0)
                    {
                        string rejected_reason = string.Empty;
                        foreach (busInstitutionRegistrationNotesRejectionReason lbusInstitutionRegistrationNotesRejectionReason in lbusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason)
                        {
                            if (lbusInstitutionRegistrationNotesRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                            {
                                if (lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusInstitutionRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusInstitutionRegistrationNotesRejectionReason.idoBase.other_reason;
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
                if (abusInstitutionRegistration != null && abusInstitutionRegistration.ilstbusInstitutionRegistrationDocument != null && abusInstitutionRegistration.ilstbusInstitutionRegistrationDocument.Count > 0)
                {
                    string dcoument_reject_reason = string.Empty;
                    foreach (busInstitutionRegistrationDocument lbusInstitutionRegistrationDocument in abusInstitutionRegistration.ilstbusInstitutionRegistrationDocument)
                    {
                        if (lbusInstitutionRegistrationDocument != null && lbusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason != null && lbusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason.Count > 0)
                        {
                            if (lbusInstitutionRegistrationDocument.idoBase.document_status_value == MasterConstants.rejected_constant_value)
                            {
                                if (string.IsNullOrEmpty(dcoument_reject_reason))
                                {
                                    dcoument_reject_reason = lbusInstitutionRegistrationDocument.idoBase.document_type_description + ":-" + "\r\n" + "";
                                }
                                else
                                {
                                    dcoument_reject_reason = dcoument_reject_reason + "\r\n\r\n" + lbusInstitutionRegistrationDocument.idoBase.document_type_description + ":-" + "\r\n" + "";
                                }

                                foreach (busInstitutionRegistrationDocumentRejectionReason lbusInstitutionRegistrationDocumentRejectionReason in lbusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason)
                                {
                                    if (lbusInstitutionRegistrationDocumentRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                                    {
                                        if (lbusInstitutionRegistrationDocumentRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                        {
                                            dcoument_reject_reason = dcoument_reject_reason + "\r\n" + lbusInstitutionRegistrationDocumentRejectionReason.idoBase.reason_description;
                                        }
                                        else
                                        {
                                            dcoument_reject_reason = dcoument_reject_reason + "\r\n" + lbusInstitutionRegistrationDocumentRejectionReason.idoBase.other_reason;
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
        private List<string> GetParametersForEmailToInstitutionPrimaryConatctForRejected(busInstitutionRegistration abusInstitutionRegistration , busInstitutionRegistrationContacts abusInstitutionRegistrationContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusInstitutionRegistrationContacts.idoBase.contact_first_name + " " + abusInstitutionRegistrationContacts.idoBase.contact_sur_name);               
                if (abusInstitutionRegistration != null && abusInstitutionRegistration.ilstbusInstitutionRegistrationNotes != null && abusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.Count > 0)
                {
                    busInstitutionRegistrationNotes lbusInstitutionRegistrationNotes = abusInstitutionRegistration.ilstbusInstitutionRegistrationNotes.OrderByDescending(x => x.idoBase.institution_registration_notes_id).ToList()[0];
                    if (lbusInstitutionRegistrationNotes != null && lbusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason != null && lbusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason.Count > 0)
                    {
                        string rejected_reason = string.Empty;
                        foreach (busInstitutionRegistrationNotesRejectionReason lbusInstitutionRegistrationNotesRejectionReason in lbusInstitutionRegistrationNotes.ilstbusInstitutionRegistrationNotesRejectionReason)
                        {
                            if (lbusInstitutionRegistrationNotesRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                            {
                                if (lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusInstitutionRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusInstitutionRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusInstitutionRegistrationNotesRejectionReason.idoBase.other_reason;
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
               // lstparamerters.Add("Institution");
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private void SendEmailToInstitutionContactForApproved(UserInfo aUserInfo, busInstitutionRegistration abusInstitutionRegistration)
        {
            try
            {
                busInstitutionContacts lbusInstitutionContacts = GenerateOTPAndSaveinInstitutionContact(abusInstitutionRegistration);
                string email_id = string.Empty;
                if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase != null)
                {
                    email_id = lbusInstitutionContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToInstitutionContactForApproved(abusInstitutionRegistration, lbusInstitutionContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.InstitutionPrimaryContactInternalApprovedMail, aUserInfo);
                    InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusInstitutionRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SendEmailToInstitutionPrimaryContactForRejected(UserInfo aUserInfo, busInstitutionRegistration abusInstitutionRegistration)
        {
            try
            { 
                busInstitutionRegistrationContacts lbusInstitutionRegistrationContacts = new busInstitutionRegistrationContacts();
                lbusInstitutionRegistrationContacts = dlBase.Select<busInstitutionRegistrationContacts>("select EPC.* from APP_INSTITUTION_REGISTRATION_CONTACTS EPC with(nolock) where EPC.INSTITUTION_REGISTRATION_ID = @INSTITUTION_REGISTRATION_ID", new string[] { "@INSTITUTION_REGISTRATION_ID" }, new object[] { abusInstitutionRegistration.idoBase.institution_registration_id }).FirstOrDefault();
                string email_id = string.Empty;
                if (lbusInstitutionRegistrationContacts != null && lbusInstitutionRegistrationContacts.idoBase != null)
                {
                    email_id = lbusInstitutionRegistrationContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToInstitutionPrimaryConatctForRejected(abusInstitutionRegistration, lbusInstitutionRegistrationContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.InstitutionApplicationRejectedMailToPrmiaryContact, aUserInfo);
                    InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusInstitutionRegistration);
                }
               
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        private busInstitutionContacts GenerateOTPAndSaveinInstitutionContact(busInstitutionRegistration abusInstitutionRegistration)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                lbusInstitutionContacts = dlBase.Select<busInstitutionContacts>("select EPC.* from APP_INSTITUTION_CONTACTS EPC with(nolock) left join APP_INSTITUTION EMP with(nolock) on EMP.INSTITUTION_ID = EPC.INSTITUTION_ID where EMP.INSTITUTION_REGISTRATION_ID = @INSTITUTION_REGISTRATION_ID", new string[] { "@INSTITUTION_REGISTRATION_ID" }, new object[] { abusInstitutionRegistration.idoBase.institution_registration_id }).FirstOrDefault();
                if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    lbusInstitutionContacts.idoBase.otp = Convert.ToInt64(otp);
                    lbusInstitutionContacts.idoBase.url_sent_datetime = DateTime.Now;
                    lbusInstitutionContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusInstitutionContacts;
        }

        private List<string> GetParametersForEmailToInstitutionContactForApproved(busInstitutionRegistration abusInstitutionRegistration, busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {              
                void AddConfigParameter(string param, List<string> lstparamerters)
                {
                    lstparamerters.Add(string.IsNullOrEmpty(param) ? " " : param);
                }               
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusInstitutionRegistration.idoBase.organization_name);
                    lstparamerters.Add(abusInstitutionRegistration.idoBase.institution_no);
                    lstparamerters.Add(abusInstitutionContacts.idoBase.otp.ToString());                   
                    lstparamerters.Add(GeneratePasswordCreationLinkForInstitutionContact(abusInstitutionRegistration, abusInstitutionContacts));                                     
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

        private string GeneratePasswordCreationLinkForInstitutionContact(busInstitutionRegistration abusInstitutionRegistration, busInstitutionContacts abusInstitutionContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateInstitutionOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(abusInstitutionRegistration.idoBase.organization_name);
                    string encrypted_institution_contact_id = string.Empty;
                    string encrypted_institution_mail_id = string.Empty;
                    if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                    {
                        encrypted_institution_contact_id = AESEncryption.AESEncrypt22(abusInstitutionContacts.idoBase.institution_contact_id.ToString());
                        encrypted_institution_mail_id = AESEncryption.AESEncrypt22(abusInstitutionContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("ReferenceType", encrypted_organization_name);
                    query.Add("ContactId", encrypted_institution_contact_id);
                    query.Add("MailId", encrypted_institution_mail_id);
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

        private void SendEmailToInstitutionForApproved(UserInfo aUserInfo, busInstitutionRegistration abusInstitutionRegistration)
        {
            try
            {

                List<string> paramerters = GetParametersForEmailToInstitutionForApproved(abusInstitutionRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusInstitutionRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.InstitutionApplicationApprovedMail, aUserInfo);
                InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusInstitutionRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailToInstitutionForApproved(busInstitutionRegistration abusInstitutionRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusInstitutionRegistration.idoBase.organization_name);
                lstparamerters.Add(abusInstitutionRegistration.idoBase.institution_no);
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

        private void SaveInstitutionRegistration()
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

        private void InsertInstitutionRegistrationEmailHistory(busWorkflowElementStepEmailHistory lbusWorkflowElementStepEmailHistory)
        {
            try
            {
                if (lbusWorkflowElementStepEmailHistory != null)
                {
                    if (lbusWorkflowElementStepEmailHistory.icdoCommunicationTracking != null)
                    {
                        busInstitutionRegistrationEmailHistory lbusInstitutionRegistrationEmailHistory = new busInstitutionRegistrationEmailHistory();
                        lbusInstitutionRegistrationEmailHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusInstitutionRegistrationEmailHistory.idoBase.institution_registration_id = ibusInstitutionRegistration.idoBase.institution_registration_id;
                        lbusInstitutionRegistrationEmailHistory.idoBase.email_tracking_id = lbusWorkflowElementStepEmailHistory.icdoCommunicationTracking.communication_tracking_id;
                        lbusInstitutionRegistrationEmailHistory.idoBase.sent_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusInstitutionRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                        lbusInstitutionRegistrationEmailHistory.idoBase.status_value = ibusInstitutionRegistration.idoBase.status_value;
                        blInstitutionRegistrationEmailHistory lblInstitutionRegistrationEmailHistory = new blInstitutionRegistrationEmailHistory(lbusInstitutionRegistrationEmailHistory);
                        lblInstitutionRegistrationEmailHistory.SaveInstitutionRegistrationEmailHistory();

                        if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory == null)
                            ibusInstitutionRegistration.ilstbusInstitutionRegistrationEmailHistory = new List<busInstitutionRegistrationEmailHistory>();                      
                            lbusInstitutionRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(lbusInstitutionRegistrationEmailHistory.idoBase.email_tracking_id);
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

        private void InsertInstitutionRegistrationAssignOfficer(busWorkflowElementStep abusWorkflowElementStep, decimal actual_tat_in_minutes)
        {
            try
            {
                if (ibusInstitutionRegistration.ibusWorkflow != null && ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep != null)
                {
                    busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = new busInstitutionRegistrationAssignedOfficerHistory();
                    if (abusWorkflowElementStep.idoBase.element_type_value == "STEP")
                    {
                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to = abusWorkflowElementStep.idoBase.assigned_to;
                        lbusInstitutionRegistrationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.institution_registration_id = ibusInstitutionRegistration.idoBase.institution_registration_id;
                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.status_value = ibusInstitutionRegistration.idoBase.status_value;
                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_date = abusWorkflowElementStep.idoBase.assigned_date_time;

                        blInstitutionRegistrationAssignedOfficerHistory lblInstitutionRegistrationAssignedOfficerHistory = new blInstitutionRegistrationAssignedOfficerHistory(lbusInstitutionRegistrationAssignedOfficerHistory);
                        lblInstitutionRegistrationAssignedOfficerHistory.SaveAssignedOfficerHistory();
                        //AssignAndSendMailNotification();
                    }

                    UpdateAssignOfficerInList(lbusInstitutionRegistrationAssignedOfficerHistory, actual_tat_in_minutes);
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
                lbusWorkflowParams.workflow_id = ibusInstitutionRegistration.idoBase.work_flow_id;
                lbusWorkflowParams.workflow_step_id = ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                lbusWorkflowParams.ibusBaseApplication = ibusInstitutionRegistration;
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
                    ibusInstitutionRegistration.idoBase.approved_date = DateTime.Now;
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
                                lbusInstitutionDocuments.idoBase.expiry_date = lbusInstitutionRegistrationDocument.idoBase.expiry_date;
                                lbusInstitutionDocuments.idoBase.document_ref_no = lbusInstitutionRegistrationDocument.idoBase.document_ref_no;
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
                        lbusInstitutionContacts.idoBase.contact_desingation = obj.idoBase.contact_designation;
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
                        lblInstitutionContacts.SaveInstitutionContact();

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
                    lbusInstitution.idoBase.institution_registration_id = ibusInstitutionRegistration.idoBase.institution_registration_id;
                    lbusInstitution.idoBase.organization_name = ibusInstitutionRegistration.idoBase.organization_name;
                    lbusInstitution.idoBase.organization_type_value = ibusInstitutionRegistration.idoBase.organization_type_value;
                    lbusInstitution.idoBase.industry_type_value = ibusInstitutionRegistration.idoBase.industry_type_value;
                    lbusInstitution.idoBase.email_id = ibusInstitutionRegistration.idoBase.email_id;
                    lbusInstitution.idoBase.contact_number = ibusInstitutionRegistration.idoBase.contact_number;
                    lbusInstitution.idoBase.has_foreign_shareholder = ibusInstitutionRegistration.idoBase.has_foreign_shareholder;
                    lbusInstitution.idoBase.registration_date = ibusInstitutionRegistration.idoBase.registration_date;
                    lbusInstitution.idoBase.institution_no = lblInstitution.GenerateInstitutionNo();
                    lbusInstitution.idoBase.status_value = MasterConstants.common.ActiveStatus;
                    lbusInstitution.idoBase.institution_type_value = ibusInstitutionRegistration.idoBase.institution_type_value;
                    lbusInstitution.idoBase.other_institution_type = ibusInstitutionRegistration.idoBase.other_institution_type;
                    lbusInstitution.idoBase.is_listed_institution = ibusInstitutionRegistration.idoBase.is_listed_institution;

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

        public void CreateNewInstitutionRegistration()
        {
            if (ibusInstitutionRegistration != null)
            {
                ibusInstitutionRegistration.idoBase.status_value = InstitutionRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusInstitutionRegistration.idoBase.has_foreign_shareholder = MasterConstants.NoConst;
                ibusInstitutionRegistration.idoBase.registration_printed = MasterConstants.NoConst;
                iDLBase.UpdateConfigValueDescription();
            }
        }

        public void SaveInstitutionRegistrationBasicInfo()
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

        private void CheckEnderedInstitutiondetailAlreadyinSystem()
        {
            try
            {
                if (ibusInstitutionRegistration.errorMsgList == null || ibusInstitutionRegistration.errorMsgList.Count == 0)
                {
                    CheckIfOrganizationNameAlreadyExists();

                    CheckIfInstitutionEmailAlreadyExists();

                    CheckIfInstitutionMobileAlreadyExists();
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


                //cdoInstitutionRegistration cdoInstitutionRegistration = dlBase.Select<cdoInstitutionRegistration>(
                //        new string[] { "CONTACT_NUMBER", "INSTITUTION_REGISTRATION_ID" },
                //        new string[] { "=", "!=" },
                //        new object[] { ibusInstitutionRegistration.idoBase.contact_number, ibusInstitutionRegistration.idoBase.institution_registration_id }
                //        ).FirstOrDefault();

                string Qruery = @"select * from APP_INSTITUTION_REGISTRATION with(nolock) where CONTACT_NUMBER = @CONTACT_NUMBER and INSTITUTION_REGISTRATION_ID != @INSTITUTION_REGISTRATION_ID
                                        and STATUS_VALUE not in ('REJEC')";


                busInstitutionRegistration lbusInstitutionRegistration = dlBase.Select<busInstitutionRegistration>(Qruery,
                    new string[] { "@CONTACT_NUMBER", "@INSTITUTION_REGISTRATION_ID" },
                    new object[] { ibusInstitutionRegistration.idoBase.contact_number, ibusInstitutionRegistration.idoBase.institution_registration_id }
                    ).FirstOrDefault();

                if (lbusInstitutionRegistration != null && lbusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistration.errorMsgList == null)
                        ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5027);// Entered Contact Number already used by another institution.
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

        public void CheckIfInstitutionEmailAlreadyExists()
        {
            try
            {
                //cdoInstitutionRegistration cdoInstitutionRegistration = dlBase.Select<cdoInstitutionRegistration>(
                //    new string[] { "EMAIL_ID", "INSTITUTION_REGISTRATION_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusInstitutionRegistration.idoBase.email_id, ibusInstitutionRegistration.idoBase.institution_registration_id }
                //    ).FirstOrDefault();

                string Qruery = @"select * from APP_INSTITUTION_REGISTRATION with(nolock) where EMAIL_ID = @EMAIL_ID and INSTITUTION_REGISTRATION_ID != @INSTITUTION_REGISTRATION_ID
                                        and STATUS_VALUE not in ('REJEC')";


                busInstitutionRegistration lbusInstitutionRegistration = dlBase.Select<busInstitutionRegistration>(Qruery,
                    new string[] { "@EMAIL_ID", "@INSTITUTION_REGISTRATION_ID" },
                    new object[] { ibusInstitutionRegistration.idoBase.email_id, ibusInstitutionRegistration.idoBase.institution_registration_id }
                    ).FirstOrDefault();

                if (lbusInstitutionRegistration != null && lbusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistration.errorMsgList == null)
                        ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5002);// Entered Email already used by another institution.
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
                //    new object[] { ibusInstitutionRegistration.idoBase.organization_name, ibusInstitutionRegistration.idoBase.institution_registration_id }
                //    ).FirstOrDefault() ;

                string Qruery = @"select * from APP_INSTITUTION_REGISTRATION with(nolock) where LOWER(TRIM(ORGANIZATION_NAME)) = @ORGANIZATION_NAME 
                                    and INSTITUTION_REGISTRATION_ID != @INSTITUTION_REGISTRATION_ID";

                cdoInstitutionRegistration cdoInstitutionRegistration = dlBase.Select<cdoInstitutionRegistration>(
                    Qruery, new string[] { "@ORGANIZATION_NAME", "@INSTITUTION_REGISTRATION_ID" },
                    new object[] { ibusInstitutionRegistration.idoBase.organization_name.ToLower().Trim(), ibusInstitutionRegistration.idoBase.institution_registration_id }
                    ).FirstOrDefault();

                if (cdoInstitutionRegistration != null && cdoInstitutionRegistration.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistration.errorMsgList == null)
                        ibusInstitutionRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5003);//Organization Name already Exists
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
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusInstitutionRegistration.ientAddress = lInternalServiceLogic.SavePortalAddress(ibusInstitutionRegistration.ientAddress);

                }

                return ibusInstitutionRegistration.ientAddress;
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
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5004);//Organization Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5005);//Organization Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5006);//Industry Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }
                else if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.other_industry_type) &&
                    ibusInstitutionRegistration.idoBase.organization_type_value == InstitutionRegistrationConstants.IndustryTypeConstatnt.Other_Industry)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5007);//Other Type Description can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.email_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5008);// Email can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistration.idoBase.contact_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5009);// Contact Number can not be empty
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
                ibusInstitutionRegistration.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusInstitutionRegistration.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusInstitutionRegistration.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusInstitutionRegistration.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusInstitutionRegistration.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusInstitutionRegistration.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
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

                    blInstitutionRegistrationContacts lblInstitutionRegistrationContacts = new blInstitutionRegistrationContacts(lbusInstitutionRegistrationContacts);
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

        private void LoadandSaveInstitutionRegistrationDocument()
        {
            try
            {
                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument == null || ibusInstitutionRegistration.ilstbusInstitutionRegistrationDocument.Count == 0)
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

        private void UpdateAssignOfficerInList(busInstitutionRegistrationAssignedOfficerHistory abusInstitutionRegistrationAssignedOfficerHistory, decimal actual_tat_in_minutes)
        {
            try
            {
                if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory != null && ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Count > 0)
                {
                    busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.institution_registration_assigned_officer_history_id).FirstOrDefault();

                    int index = ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.IndexOf(lbusInstitutionRegistrationAssignedOfficerHistory);

                    lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.tat = Convert.ToString(actual_tat_in_minutes); 
                    int days = 0;
                    int hours = 0;
                    int minutes = 0;
                    blWorkflow.ConvertMinutesToWorkingTime(Convert.ToInt32(actual_tat_in_minutes), out days, out hours, out minutes);
                    lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_days = days;
                    lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_hours = hours;
                    lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_minutes = minutes;
                    blInstitutionRegistrationAssignedOfficerHistory lblInstitutionRegistrationAssignedOfficerHistory = new blInstitutionRegistrationAssignedOfficerHistory(lbusInstitutionRegistrationAssignedOfficerHistory);
                    lblInstitutionRegistrationAssignedOfficerHistory.Save();
                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory[index] = lbusInstitutionRegistrationAssignedOfficerHistory;
                }
                if (!string.IsNullOrWhiteSpace(abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to))
                {
                    abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_by);

                    abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusInstitutionRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                    if (ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory == null)
                        ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory = new List<busInstitutionRegistrationAssignedOfficerHistory>();

                    ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.Add(abusInstitutionRegistrationAssignedOfficerHistory);
                }
                ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory = ibusInstitutionRegistration.ilstbusInstitutionRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.institution_registration_assigned_officer_history_id).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw;
            }
        }

        #region SubmitInstitutionRegistration
        public long SumbitandInstitutionRegistration()
        {
            try
            {
                string DMSFOlderId = "";
                ///1. Save Institutionbasinc infor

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

                            ibusInstitutionRegistration.errorMsgList.AddRange(ibusInstitutionRegistration.ibusInstitutionRegistrationPrimaryContact.errorMsgList);
                            return 0;
                        }

                        ibusInstitutionRegistration.idoBase.Folder_Id = CreateDMSFolderforInstitutionRegistration();

                        Save();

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
                    ibusInstitutionRegistration.idoBase.status_value = InstitutionRegistrationConstants.ApplicationStatus.Pending_Verification;
                    Save();
                    InitiateWorkflow();
                    SendEmailToInstitution();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToInstitution()
        {
            try
            {
                List<string> paramerters = GetParametersForEmail();
                UserInfo lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(ibusInstitutionRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.InstitutionApplicationSubmittedMail, lUserInfo);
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
                lstparamerters.Add(ibusInstitutionRegistration.idoBase.organization_name);
                lstparamerters.Add(ibusInstitutionRegistration.idoBase.registration_ref_no);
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
                if (ibusInstitutionRegistration.idoBase.work_flow_id == 0)
                {
                    busWorkflow lbusWorkflow = new busWorkflow();
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    blWorkflow lblWorkflow = new blWorkflow(lbusWorkflow);
                    lbusWorkflowParams.workflow_template_guid = AdminWrapper.GetMetadataValueBasedOnMetadataName(InstitutionRegistrationConstants.Workflow_Configuration.Config_Id, InstitutionRegistrationConstants.Workflow_Configuration.Constant, InstitutionRegistrationConstants.Workflow_Configuration.Workflow_Template_MetadataName);
                    //lbusWorkflowParams.workflow_template_guid = "1dbaf218-deef-49a9-a018-246814d54a51";
                    lbusWorkflowParams.source_ref_value = InstitutionRegistrationConstants.Workflow_Configuration.Constant;
                    lbusWorkflowParams.source_ref_id = InstitutionRegistrationConstants.Workflow_Configuration.Config_Id;
                    lbusWorkflowParams.source_primary_key = ibusInstitutionRegistration.idoBase.institution_registration_id;
                    lbusWorkflowParams.source_ref_no = ibusInstitutionRegistration.idoBase.registration_ref_no;
                    lbusWorkflowParams.assignToInitiator = false;
                    lbusWorkflowParams.assignByWorkLoad = true;
                    ibusInstitutionRegistration.ibusWorkflow = lblWorkflow.InitiateWorkflow(lbusWorkflowParams);
                    ibusInstitutionRegistration.idoBase.work_flow_id = lbusWorkflow.idoBase.workflow_id;
                    new blBase(ibusInstitutionRegistration).Save();

                    InsertInstitutionRegistrationAssignOfficer(ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep, ibusInstitutionRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.actual_tat_in_minutes);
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


        #endregion

        public byte[] PrintSumbittedInstitutionRegistrationApplication()
        {
            byte[] byteResult = null;
            try
            {
                if (ibusInstitutionRegistration != null && ibusInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    Open();
                    LoadInstitutionRegistrationChildDetails();
                    using (ExternalTemplateService lExternalTemplateService = new ExternalTemplateService())
                    {
                        //byteResult = lExternalTemplateService.PrintAppliedInstitutionRegisteredApplication(ibusInstitutionRegistration);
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
