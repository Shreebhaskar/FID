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
using static ApplicationConstants.EmbassyRegistrationConstants;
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
using ExternalBusinessLogics;

namespace InternalBusinessLogics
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
            ApplicationWrapper.SetUserInfo();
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

        private void UpdateStatusHistory()
        {
            try
            {
                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.Count > 0)
                {
                    busEmbassyRegistrationStatusHistory llbusEmbassyRegistrationStatusHistory = ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.OrderByDescending(x => x.idoBase.embassy_registration_status_history_id).FirstOrDefault();
                    int index = ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.IndexOf(llbusEmbassyRegistrationStatusHistory);
                    if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Count > 0)
                    {
                        busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Where(x => x.idoBase.status_value == llbusEmbassyRegistrationStatusHistory.idoBase.status_value).OrderByDescending(x => x.idoBase.embassy_registration_assigned_officer_history_id).FirstOrDefault();
                        if (lbusEmbassyRegistrationAssignedOfficerHistory != null && lbusEmbassyRegistrationAssignedOfficerHistory.idoBase != null)
                        {
                            llbusEmbassyRegistrationStatusHistory.idoBase.tat_in_hours = Convert.ToDecimal(lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.tat);
                            llbusEmbassyRegistrationStatusHistory.idoBase.worked_tat_in_days = lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_days;
                            llbusEmbassyRegistrationStatusHistory.idoBase.worked_tat_in_hours = lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_hours;
                            llbusEmbassyRegistrationStatusHistory.idoBase.worked_tat_in_minutes = lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_minutes;
                            blEmbassyRegistrationStatusHistory llblEmbassyRegistrationStatusHistory = new blEmbassyRegistrationStatusHistory(llbusEmbassyRegistrationStatusHistory);
                            llblEmbassyRegistrationStatusHistory.Save();
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory[index] = llbusEmbassyRegistrationStatusHistory;
                        }
                    }
                }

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

                ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.Reverse();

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
                    IsAssigedToCurrentOfficer();

                }
                else
                {
                    uMessage luMessage = new uMessage();
                    //luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5701);
                    luMessage.errorMsgType = messageType.Error;
                    luMessage.errorMsg = "Embassy Rejistration Id can not be empty";
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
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
                if (ibusEmbassyRegistration.idoBase.status_value != EmbassyRegistrationConstants.ApplicationStatus.Approved)
                {
                    if (ibusEmbassyRegistration?.idoBase?.registration_date != null)
                    {
                        long obj = ((long)(DateTime.Now - ibusEmbassyRegistration.idoBase.registration_date).TotalDays);

                        //8 Elappsed day configured
                        long ElapsedDay = 8 - obj;

                        ibusEmbassyRegistration.idoBase.str_expiry_comment = string.Format("{0} Days More", ElapsedDay);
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
                lbusWorkflowParams.workflow_id = ibusEmbassyRegistration.idoBase.work_flow_id;
                blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                if (ibusEmbassyRegistration.ibusWorkflow == null)
                    ibusEmbassyRegistration.ibusWorkflow = new busWorkflow();



               // string ElapsedDays = lblWorkflow.CalculateRemainingTotalTAT(lbusWorkflowParams.workflow_id);


                if (ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                    ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void LoadEmbassyRegistrationChildDetails()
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
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory = blBase.GetList<busEmbassyRegistrationStatusHistory>(ldtset.Tables[0]).OrderByDescending(x => x.idoBase.embassy_registration_status_history_id).ToList();
                            if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.Count > 0)
                            {
                                for (int i = 0; i < ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory.Count; i++)
                                {
                                    DataRow row = ldtset.Tables[0].Rows[i];
                                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory[i].idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory[i].idoBase.changed_by);

                                    if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory[i].idoBase.changed_by_full_name))
                                    {
                                        ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory[i].idoBase.changed_by_full_name = ibusEmbassyRegistration.ilstbusEmbassyRegistrationStatusHistory[i].idoBase.changed_by;
                                    }
                                }
                            }
                        }
                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts = blBase.GetList<busEmbassyRegistrationContacts>(ldtset.Tables[1]).OrderByDescending(x => x.idoBase.embassy_registration_contact_id).ToList();

                            foreach (busEmbassyRegistrationContacts lbusEmbassyRegistrationContacts in ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts)
                            {
                                lbusEmbassyRegistrationContacts.ientAddress = LoadAddress(lbusEmbassyRegistrationContacts.idoBase.contact_address_id);
                            }

                            if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts.Count == 1)
                            {
                                ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact = ibusEmbassyRegistration.ilstbusEmbassyRegistrationContacts[0];
                            }
                        }
                        List<busEmbassyRegistrationDocumentRejectionReason> lstbusEmbassyRegistrationDocumentRejectionReason = new List<busEmbassyRegistrationDocumentRejectionReason>();
                        if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                        {
                            lstbusEmbassyRegistrationDocumentRejectionReason = blBase.GetList<busEmbassyRegistrationDocumentRejectionReason>(ldtset.Tables[6]);
                        }

                        List<busEmbassyRegistrationNotesRejectionReason> lstbusEmbassyRegistrationNotesRejectionReason = new List<busEmbassyRegistrationNotesRejectionReason>();
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            lstbusEmbassyRegistrationNotesRejectionReason = blBase.GetList<busEmbassyRegistrationNotesRejectionReason>(ldtset.Tables[7]);
                        }
                        if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                        {
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes = blBase.GetList<busEmbassyRegistrationNotes>(ldtset.Tables[2]).OrderByDescending(x => x.idoBase.embassy_registration_notes_id).ToList();
                            if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.Count > 0)
                            {
                                foreach (busEmbassyRegistrationNotes lbusEmbassyRegistrationNotes in ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes)
                                {
                                    lbusEmbassyRegistrationNotes.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmbassyRegistrationNotes.idoBase.entered_by);
                                    if (lstbusEmbassyRegistrationNotesRejectionReason != null && lstbusEmbassyRegistrationNotesRejectionReason.Count > 0)
                                    {
                                        lbusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason = lstbusEmbassyRegistrationNotesRejectionReason.Where(x => x.idoBase.embassy_registration_notes_id == lbusEmbassyRegistrationNotes.idoBase.embassy_registration_notes_id).ToList();
                                    }
                                }
                                ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.Reverse();
                            }
                        }
                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory = blBase.GetList<busEmbassyRegistrationAssignedOfficerHistory>(ldtset.Tables[3]).OrderByDescending(x => x.idoBase.embassy_registration_assigned_officer_history_id).ToList();

                            if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Count > 0)
                            {
                                foreach (busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory in ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory)
                                {
                                    lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by);
                                    lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                                    if (string.IsNullOrWhiteSpace(lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name))
                                    {
                                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by;
                                    }
                                }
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
                                    if (lstbusEmbassyRegistrationDocumentRejectionReason != null && lstbusEmbassyRegistrationDocumentRejectionReason.Count > 0)
                                    {
                                        doc.ilstbusEmbassyRegistrationDocumentRejectionReason = lstbusEmbassyRegistrationDocumentRejectionReason.Where(x => x.idoBase.embassy_registration_document_id == doc.idoBase.embassy_registration_document_id).ToList();
                                    }
                                }
                                ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument.AddRange(lstbusEmbassyRegistrationDocument);
                            }
                        }
                        if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        {
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory = blBase.GetList<busEmbassyRegistrationEmailHistory>(ldtset.Tables[5]).OrderByDescending(x => x.idoBase.embassy_registration_email_history_id).ToList();
                            if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory.Count > 0)
                            {
                                ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory.RemoveAll(id => id.idoBase.email_tracking_id == 0);
                                foreach (busEmbassyRegistrationEmailHistory lbusEmbassyRegistrationEmailHistory in ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory)
                                {
                                    lbusEmbassyRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.GetCommunicationTrackingInformationbyCommunicationTrackingId(lbusEmbassyRegistrationEmailHistory.idoBase.email_tracking_id);
                                }
                            }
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
                if (abusEmbassyRegistrationDocument?.idoBase?.expiry_date != null && ibusEmbassyRegistration?.idoBase?.registration_date != null)
                {
                    long obj = ((long)(abusEmbassyRegistrationDocument.idoBase.expiry_date.Value.Date - ibusEmbassyRegistration.idoBase.registration_date.Date).TotalDays);
                    long expired = ((long)(abusEmbassyRegistrationDocument.idoBase.expiry_date.Value.Date - DateTime.Now.Date).TotalDays);

                    if (obj > 0)
                    {
                        abusEmbassyRegistrationDocument.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", obj);
                    }
                    if(expired<0)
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


        public void SaveEmbassyRegistrationAssignedOfficerManualAssign(busEmbassyRegistrationAssignedOfficerHistory abusEmbassyRegistrationAssignedOfficerHistory)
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
                        InsertEmbassyRegistrationAssignOfficer(lbusWorkflowElementStep, lbusWorkflowElementStep.idoBase.actual_tat_in_minutes);

                        //busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = GetCurrentAssignedOfficer();
                        //entUser lbusUser = AdminWrapper.GetUserByUserLoginId(abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to);
                        ////SendMailNotification(lbusUser);
                        //ibusEmbassyRegistration.infoMessge = abusEmbassyRegistrationAssignedOfficerHistory.infoMessge;
                        IsAssigedToCurrentOfficer();

                    }
                    else
                    {
                        // "The plan draft was Already assigned to the selected user."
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

                    ShowSelfAssingedAndReAssinged(lbusEmbassyRegistrationAssignedOfficerHistory);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ShowSelfAssingedAndReAssinged(busEmbassyRegistrationAssignedOfficerHistory? lbusEmbassyRegistrationAssignedOfficerHistory)
        {
            try
            {
                ibusEmbassyRegistration.idoBase.bln_show_self_assign_btn = false;
                ibusEmbassyRegistration.idoBase.bln_show_re_assign_btn = false;
                ibusEmbassyRegistration.idoBase.bln_is_assigned_officer = false;

                if (ibusEmbassyRegistration.userInfo == null)
                {
                    ibusEmbassyRegistration.userInfo = new Galaxy.Common.UserInfo();
                    ApplicationWrapper.SetUserInfo();
                }
                entUserList lentUserList = new entUserList();
                if (lbusEmbassyRegistrationAssignedOfficerHistory != null && lbusEmbassyRegistrationAssignedOfficerHistory.idoBase != null && lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.embassy_registration_assigned_officer_history_id > 0)
                {
                    lentUserList = AdminWrapper.GetUsersByConfiguredGroup(
                        EmbassyRegistrationConstants.ApplicationStatus.Status_Id,
                        ibusEmbassyRegistration.idoBase.status_value,
                        EmbassyRegistrationConstants.ApplicationGroups.EmbassyRegistrationGroup);

                    if (lentUserList.IlstUser != null && lentUserList.IlstUser.Count > 0)
                    {
                        if (lentUserList.IlstUser.Any(x => x.UserLoginId == DBInfo.iDBInfo.iUserInfo.userLoginID))
                        {
                            entUser lbusUser = lentUserList.IlstUser.Where(x => x.UserLoginId == DBInfo.iDBInfo.iUserInfo.userLoginID).FirstOrDefault();
                            if (lbusUser != null)
                            {
                                // ReAssign
                                if (lbusUser.UserLoginId == lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to)
                                {
                                    ibusEmbassyRegistration.idoBase.bln_is_assigned_officer = true;
                                    ibusEmbassyRegistration.idoBase.bln_show_re_assign_btn = true;
                                }

                                // Self Assign
                                else
                                {
                                    ibusEmbassyRegistration.idoBase.bln_is_assigned_officer = false;
                                    ibusEmbassyRegistration.idoBase.bln_show_self_assign_btn = true;
                                }
                            }
                        }
                        else
                        {
                            ibusEmbassyRegistration.idoBase.bln_is_assigned_officer = false;
                            ibusEmbassyRegistration.idoBase.bln_show_self_assign_btn = false;
                            ibusEmbassyRegistration.idoBase.bln_show_re_assign_btn = false;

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
                        InsertEmbassyRegistrationAssignOfficer(lbusWorkflowElementStep, lbusWorkflowElementStep.idoBase.actual_tat_in_minutes);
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
                        // "The plan draft was Already assigned to the selected user."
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
                    //validationEmbassyRegistrationstatusflow(abusEmbassyRegistrationNotes.idoBase.status_value);
                    validationEmbassyRegistrationstatusflowwithloggeduser(abusEmbassyRegistrationNotes.idoBase.status_value);
                    validationEmbassyRegistrationNotes(abusEmbassyRegistrationNotes);
                    
                    if (ibusEmbassyRegistration.errorMsgList == null || ibusEmbassyRegistration.errorMsgList.Count == 0)
                    {
                        UpdateEmbassyRegistrationApplicationStatus(abusEmbassyRegistrationNotes);
                        ibusEmbassyRegistration.idoBase.status_value = abusEmbassyRegistrationNotes.idoBase.status_value;
                        if (ibusEmbassyRegistration.idoBase.status_value == AgentRegistrationConstants.ApplicationStatus.Approved)
                        {
                            ibusEmbassyRegistration.idoBase.approved_date = DateTime.Now;
                        }
                        //AssignAndSendMailNotification();
                        //IsAssigedToCurrentOfficer();
                        busWorkflowElementStepInformation lbusWorkflowElementStepInformation = CompleteWorkflowElementStep();
                        InsertEmbassyRegistrationAssignOfficer(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep, lbusWorkflowElementStepInformation.ibusWorkflowElementCompletedStep.idoBase.actual_tat_in_minutes);
                        if (ibusEmbassyRegistration.idoBase.status_value != AgentRegistrationConstants.ApplicationStatus.Approved && ibusEmbassyRegistration.idoBase.status_value != AgentRegistrationConstants.ApplicationStatus.Rejected)
                        {
                            InsertEmbassyRegistrationEmailHistory(lbusWorkflowElementStepInformation.ibusWorkflowElementNewStep.ibusWorkflowElementStepEmailHistory);
                        }
                        blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(ibusEmbassyRegistration);
                        lblEmbassyRegistration.SaveEmbassyRegistration();
                    }
                }
                if (abusEmbassyRegistrationNotes.userInfo == null)
                {
                    abusEmbassyRegistrationNotes.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusEmbassyRegistration.errorMsgList == null || ibusEmbassyRegistration.errorMsgList.Count == 0)
                {
                    blEmbassyRegistrationNotes lblEmbassyRegistrationNotes = new blEmbassyRegistrationNotes(abusEmbassyRegistrationNotes);
                    lblEmbassyRegistrationNotes.SaveEmbassyRegistrationNotes();

                    if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes == null)
                        ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes = new List<busEmbassyRegistrationNotes>();
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.Add(abusEmbassyRegistrationNotes);
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes = ibusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.OrderByDescending(x => x.idoBase.embassy_registration_notes_id).ToList();
                    SendMailtoEmpolyerandContact();
                }
                    
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void validationEmbassyRegistrationNotes(busEmbassyRegistrationNotes abusEmbassyRegistrationNotes)
        {
            try
            {
                if (abusEmbassyRegistrationNotes.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Rejected || abusEmbassyRegistrationNotes.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.recommond_for_refusal)
                {
                    if (abusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason != null && abusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason.Count > 0 && abusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason.Any(x => x.idoBase.is_checked == MasterConstants.YesConst))
                    {

                    }
                    else
                    {
                        if (ibusEmbassyRegistration.errorMsgList == null)
                            ibusEmbassyRegistration.errorMsgList = new List<uMessage>();

                        ibusEmbassyRegistration.errorMsgList.Add(new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2524), errorMsgType = messageType.Error });
                    }
                }
                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument.Count > 0)
                {
                    if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument == null || 
    ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument.Any(x => 
        string.IsNullOrEmpty(x.idoBase.document_status_value)))
                    {
                        if (ibusEmbassyRegistration.errorMsgList == null)
                            ibusEmbassyRegistration.errorMsgList = new List<uMessage>();

                        ibusEmbassyRegistration.errorMsgList.Add(new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3527), errorMsgType = messageType.Error });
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
                if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Approved || ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Rejected)
                {
                    Thread SecondThread = null;
                    SecondThread = new Thread(
                   new ThreadStart(() => SendEmailToEmbassyForApplicationEndStatus(ibusEmbassyRegistration.userInfo, ibusEmbassyRegistration)));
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
                        luMessage.errorMsg = "Embassy Registration Status can only be moved to Recommend for Approval from Pending Verification.";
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
                        luMessage.errorMsg = "Embassy Registration Status can only be moved to Approved  or Rejected from Recommend for Approval.";
                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                    }
                    //“EmbassyRegistration Status cannot be changed from Approved.”
                    else if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Approved
                      && movestatus != EmbassyRegistrationConstants.ApplicationStatus.Approved)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Embassy Registration Status can only be moved to Approved  or Rejected from Recommend for Approval.";

                        ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                    }

                    //“EmbassyRegistration Status cannot be changed from Rejected.”
                    else if (ibusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Rejected
                      && movestatus != EmbassyRegistrationConstants.ApplicationStatus.Rejected)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5739);
                        luMessage.errorMsgType = messageType.Error;
                        luMessage.errorMsg = "Embassy Registration Status cannot be changed from Rejected.";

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

        #region SendEmailToEmbassyForApplicationEndStatus

        private void SendEmailToEmbassyForApplicationEndStatus(UserInfo aUserInfo, busEmbassyRegistration abusEmbassyRegistration)
        {
            try
            {
                if (abusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Approved)
                {
                    SendEmailToEmbassyForApproved(aUserInfo, abusEmbassyRegistration);
                    SendEmailToEmbassyContactForApproved(aUserInfo, abusEmbassyRegistration);
                }
                else if (abusEmbassyRegistration.idoBase.status_value == EmbassyRegistrationConstants.ApplicationStatus.Rejected)
                {
                    SendEmailToEmbassyForRejected(aUserInfo, abusEmbassyRegistration);
                    SendEmailToEmbassyPrimaryContactForRejected(aUserInfo, abusEmbassyRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SendEmailToEmbassyForRejected(UserInfo aUserInfo, busEmbassyRegistration abusEmbassyRegistration)
        {
            try
            {

                List<string> paramerters = GetParametersForEmailToEmbassyForRejected(abusEmbassyRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusEmbassyRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.EmbassyApplicationRejectedMail, aUserInfo);
                InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmbassyRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(cdoCommunicationTracking acdoCommunicationTracking, UserInfo aUserInfo, busEmbassyRegistration abusEmbassyRegistration)
        {
            try
            {
                if (acdoCommunicationTracking != null&& acdoCommunicationTracking.communication_tracking_id>0)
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

                    if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory == null)
                        ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory = new List<busEmbassyRegistrationEmailHistory>();

                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory.Add(lbusEmbassyRegistrationEmailHistory);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailToEmbassyForRejected(busEmbassyRegistration abusEmbassyRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusEmbassyRegistration.idoBase.organization_name);
                if (abusEmbassyRegistration != null && abusEmbassyRegistration.ilstbusEmbassyRegistrationNotes != null && abusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.Count > 0)
                {
                    busEmbassyRegistrationNotes lbusEmbassyRegistrationNotes = abusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.OrderByDescending(x => x.idoBase.embassy_registration_notes_id).ToList()[0];
                    if (lbusEmbassyRegistrationNotes != null && lbusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason != null && lbusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason.Count > 0)
                    {
                        string rejected_reason = string.Empty;
                        foreach (busEmbassyRegistrationNotesRejectionReason lbusEmbassyRegistrationNotesRejectionReason in lbusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason)
                        {
                            if (lbusEmbassyRegistrationNotesRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                            {
                                if (lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusEmbassyRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusEmbassyRegistrationNotesRejectionReason.idoBase.other_reason;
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
                if (abusEmbassyRegistration != null && abusEmbassyRegistration.ilstbusEmbassyRegistrationDocument != null && abusEmbassyRegistration.ilstbusEmbassyRegistrationDocument.Count > 0)
                {
                    string dcoument_reject_reason = string.Empty;
                    foreach (busEmbassyRegistrationDocument lbusEmbassyRegistrationDocument in abusEmbassyRegistration.ilstbusEmbassyRegistrationDocument)
                    {
                        if (lbusEmbassyRegistrationDocument != null && lbusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason != null && lbusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason.Count > 0)
                        {
                            if (lbusEmbassyRegistrationDocument.idoBase.document_status_value == MasterConstants.rejected_constant_value)
                            {
                                if (string.IsNullOrEmpty(dcoument_reject_reason))
                                {
                                    dcoument_reject_reason = lbusEmbassyRegistrationDocument.idoBase.document_type_description + ":-" + "\r\n" + "";
                                }
                                else
                                {
                                    dcoument_reject_reason = dcoument_reject_reason + "\r\n\r\n" + lbusEmbassyRegistrationDocument.idoBase.document_type_description + ":-" + "\r\n" + "";
                                }

                                foreach (busEmbassyRegistrationDocumentRejectionReason lbusEmbassyRegistrationDocumentRejectionReason in lbusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason)
                                {
                                    if (lbusEmbassyRegistrationDocumentRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                                    {
                                        if (lbusEmbassyRegistrationDocumentRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                        {
                                            dcoument_reject_reason = dcoument_reject_reason + "\r\n" + lbusEmbassyRegistrationDocumentRejectionReason.idoBase.reason_description;
                                        }
                                        else
                                        {
                                            dcoument_reject_reason = dcoument_reject_reason + "\r\n" + lbusEmbassyRegistrationDocumentRejectionReason.idoBase.other_reason;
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
        private List<string> GetParametersForEmailToEmbassyPrimaryConatctForRejected(busEmbassyRegistration abusEmbassyRegistration , busEmbassyRegistrationContacts abusEmbassyRegistrationContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusEmbassyRegistrationContacts.idoBase.contact_first_name + " " + abusEmbassyRegistrationContacts.idoBase.contact_sur_name);               
                if (abusEmbassyRegistration != null && abusEmbassyRegistration.ilstbusEmbassyRegistrationNotes != null && abusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.Count > 0)
                {
                    busEmbassyRegistrationNotes lbusEmbassyRegistrationNotes = abusEmbassyRegistration.ilstbusEmbassyRegistrationNotes.OrderByDescending(x => x.idoBase.embassy_registration_notes_id).ToList()[0];
                    if (lbusEmbassyRegistrationNotes != null && lbusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason != null && lbusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason.Count > 0)
                    {
                        string rejected_reason = string.Empty;
                        foreach (busEmbassyRegistrationNotesRejectionReason lbusEmbassyRegistrationNotesRejectionReason in lbusEmbassyRegistrationNotes.ilstbusEmbassyRegistrationNotesRejectionReason)
                        {
                            if (lbusEmbassyRegistrationNotesRejectionReason.idoBase.is_checked == MasterConstants.YesConst)
                            {
                                if (lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_value != MasterConstants.other_constant_value)
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusEmbassyRegistrationNotesRejectionReason.idoBase.reason_description;
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(rejected_reason))
                                    {
                                        rejected_reason = lbusEmbassyRegistrationNotesRejectionReason.idoBase.other_reason;
                                    }
                                    else
                                    {
                                        rejected_reason = rejected_reason + "\r\n" + lbusEmbassyRegistrationNotesRejectionReason.idoBase.other_reason;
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
               // lstparamerters.Add("Embassy");
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private void SendEmailToEmbassyContactForApproved(UserInfo aUserInfo, busEmbassyRegistration abusEmbassyRegistration)
        {
            try
            {
                busEmbassyContacts lbusEmbassyContacts = GenerateOTPAndSaveinEmbassyContact(abusEmbassyRegistration);
                string email_id = string.Empty;
                if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase != null)
                {
                    email_id = lbusEmbassyContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmbassyContactForApproved(abusEmbassyRegistration, lbusEmbassyContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.EmbassyPrimaryContactInternalApprovedMail, aUserInfo);
                    InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmbassyRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SendEmailToEmbassyPrimaryContactForRejected(UserInfo aUserInfo, busEmbassyRegistration abusEmbassyRegistration)
        {
            try
            { 
                busEmbassyRegistrationContacts lbusEmbassyRegistrationContacts = new busEmbassyRegistrationContacts();
                lbusEmbassyRegistrationContacts = dlBase.Select<busEmbassyRegistrationContacts>("select EPC.* from APP_EMBASSY_REGISTRATION_CONTACTS EPC with(nolock) where EPC.EMBASSY_REGISTRATION_ID = @EMBASSY_REGISTRATION_ID", new string[] { "@EMBASSY_REGISTRATION_ID" }, new object[] { abusEmbassyRegistration.idoBase.embassy_registration_id }).FirstOrDefault();
                string email_id = string.Empty;
                if (lbusEmbassyRegistrationContacts != null && lbusEmbassyRegistrationContacts.idoBase != null)
                {
                    email_id = lbusEmbassyRegistrationContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmbassyPrimaryConatctForRejected(abusEmbassyRegistration, lbusEmbassyRegistrationContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.EmbassyApplicationRejectedMailToPrmiaryContact, aUserInfo);
                    InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmbassyRegistration);
                }
               
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        private busEmbassyContacts GenerateOTPAndSaveinEmbassyContact(busEmbassyRegistration abusEmbassyRegistration)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                lbusEmbassyContacts = dlBase.Select<busEmbassyContacts>("select EPC.* from APP_EMBASSY_CONTACTS EPC with(nolock) left join APP_EMBASSY EMP with(nolock) on EMP.EMBASSY_ID = EPC.EMBASSY_ID where EMP.EMBASSY_REGISTRATION_ID = @EMBASSY_REGISTRATION_ID", new string[] { "@EMBASSY_REGISTRATION_ID" }, new object[] { abusEmbassyRegistration.idoBase.embassy_registration_id }).FirstOrDefault();
                if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    lbusEmbassyContacts.idoBase.otp = Convert.ToInt64(otp);
                    lbusEmbassyContacts.idoBase.url_sent_datetime = DateTime.Now;
                    lbusEmbassyContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusEmbassyContacts;
        }

        private List<string> GetParametersForEmailToEmbassyContactForApproved(busEmbassyRegistration abusEmbassyRegistration, busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {              
                void AddConfigParameter(string param, List<string> lstparamerters)
                {
                    lstparamerters.Add(string.IsNullOrEmpty(param) ? " " : param);
                }               
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmbassyRegistration.idoBase.organization_name);
                    lstparamerters.Add(abusEmbassyRegistration.idoBase.embassy_no);
                    lstparamerters.Add(abusEmbassyContacts.idoBase.otp.ToString());                   
                    lstparamerters.Add(GeneratePasswordCreationLinkForEmbassyContact(abusEmbassyRegistration, abusEmbassyContacts));                                     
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

        private string GeneratePasswordCreationLinkForEmbassyContact(busEmbassyRegistration abusEmbassyRegistration, busEmbassyContacts abusEmbassyContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateEmbassyOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(abusEmbassyRegistration.idoBase.organization_name);
                    string encrypted_embassy_contact_id = string.Empty;
                    string encrypted_embassy_mail_id = string.Empty;
                    if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                    {
                        encrypted_embassy_contact_id = AESEncryption.AESEncrypt22(abusEmbassyContacts.idoBase.embassy_contact_id.ToString());
                        encrypted_embassy_mail_id = AESEncryption.AESEncrypt22(abusEmbassyContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("ReferenceType", encrypted_organization_name);
                    query.Add("ContactId", encrypted_embassy_contact_id);
                    query.Add("MailId", encrypted_embassy_mail_id);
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

        private void SendEmailToEmbassyForApproved(UserInfo aUserInfo, busEmbassyRegistration abusEmbassyRegistration)
        {
            try
            {

                List<string> paramerters = GetParametersForEmailToEmbassyForApproved(abusEmbassyRegistration);
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(abusEmbassyRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.EmbassyApplicationApprovedMail, aUserInfo);
                InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmbassyRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailToEmbassyForApproved(busEmbassyRegistration abusEmbassyRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                lstparamerters.Add(abusEmbassyRegistration.idoBase.organization_name);
                lstparamerters.Add(abusEmbassyRegistration.idoBase.embassy_no);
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

        private void SaveEmbassyRegistration()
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

        private void InsertEmbassyRegistrationEmailHistory(busWorkflowElementStepEmailHistory lbusWorkflowElementStepEmailHistory)
        {
            try
            {
                if (lbusWorkflowElementStepEmailHistory != null)
                {
                    if (lbusWorkflowElementStepEmailHistory.icdoCommunicationTracking != null)
                    {
                        busEmbassyRegistrationEmailHistory lbusEmbassyRegistrationEmailHistory = new busEmbassyRegistrationEmailHistory();
                        lbusEmbassyRegistrationEmailHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusEmbassyRegistrationEmailHistory.idoBase.embassy_registration_id = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                        lbusEmbassyRegistrationEmailHistory.idoBase.email_tracking_id = lbusWorkflowElementStepEmailHistory.icdoCommunicationTracking.communication_tracking_id;
                        lbusEmbassyRegistrationEmailHistory.idoBase.sent_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusEmbassyRegistrationEmailHistory.idoBase.sent_date = DateTime.Now;
                        lbusEmbassyRegistrationEmailHistory.idoBase.status_value = ibusEmbassyRegistration.idoBase.status_value;
                        blEmbassyRegistrationEmailHistory lblEmbassyRegistrationEmailHistory = new blEmbassyRegistrationEmailHistory(lbusEmbassyRegistrationEmailHistory);
                        lblEmbassyRegistrationEmailHistory.SaveEmbassyRegistrationEmailHistory();

                        if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory == null)
                            ibusEmbassyRegistration.ilstbusEmbassyRegistrationEmailHistory = new List<busEmbassyRegistrationEmailHistory>();                      
                            lbusEmbassyRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(lbusEmbassyRegistrationEmailHistory.idoBase.email_tracking_id);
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

        private void InsertEmbassyRegistrationAssignOfficer(busWorkflowElementStep abusWorkflowElementStep, decimal actual_tat_in_minutes)
        {
            try
            {
                if (ibusEmbassyRegistration.ibusWorkflow != null && ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep != null)
                {
                    busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = new busEmbassyRegistrationAssignedOfficerHistory();
                    if (abusWorkflowElementStep.idoBase.element_type_value == "STEP")
                    {
                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to = abusWorkflowElementStep.idoBase.assigned_to;
                        lbusEmbassyRegistrationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;

                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.embassy_registration_id = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.status_value = ibusEmbassyRegistration.idoBase.status_value;
                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_date = abusWorkflowElementStep.idoBase.assigned_date_time;

                        blEmbassyRegistrationAssignedOfficerHistory lblEmbassyRegistrationAssignedOfficerHistory = new blEmbassyRegistrationAssignedOfficerHistory(lbusEmbassyRegistrationAssignedOfficerHistory);
                        lblEmbassyRegistrationAssignedOfficerHistory.SaveAssignedOfficerHistory();
                        //AssignAndSendMailNotification();
                    }

                    UpdateAssignOfficerInList(lbusEmbassyRegistrationAssignedOfficerHistory, actual_tat_in_minutes);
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
                lbusWorkflowParams.workflow_id = ibusEmbassyRegistration.idoBase.work_flow_id;
                lbusWorkflowParams.workflow_step_id = ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                lbusWorkflowParams.ibusBaseApplication = ibusEmbassyRegistration;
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
                    ibusEmbassyRegistration.idoBase.approved_date = DateTime.Now;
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
                                new string[] { "DOCUMENT_TYPE_VALUE", "EMBASSY_ID" }, new string[] { "=", "=" },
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
                                lbusEmbassyDocuments.idoBase.expiry_date = lbusEmbassyRegistrationDocument.idoBase.expiry_date;
                                lbusEmbassyDocuments.idoBase.document_ref_no = lbusEmbassyRegistrationDocument.idoBase.document_ref_no;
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
                        lbusEmbassyContacts.idoBase.contact_desingation = obj.idoBase.contact_designation;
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
                        lblEmbassyContacts.SaveEmbassyContact();

                       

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
                    lbusEmbassy.idoBase.embassy_registration_id = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                    lbusEmbassy.idoBase.organization_name = ibusEmbassyRegistration.idoBase.organization_name;
                    lbusEmbassy.idoBase.organization_type_value = ibusEmbassyRegistration.idoBase.organization_type_value;
                    lbusEmbassy.idoBase.industry_type_value = ibusEmbassyRegistration.idoBase.industry_type_value;
                    lbusEmbassy.idoBase.email_id = ibusEmbassyRegistration.idoBase.email_id;
                    lbusEmbassy.idoBase.contact_number = ibusEmbassyRegistration.idoBase.contact_number;
                    lbusEmbassy.idoBase.has_foreign_shareholder = ibusEmbassyRegistration.idoBase.has_foreign_shareholder;
                    lbusEmbassy.idoBase.registration_date = ibusEmbassyRegistration.idoBase.registration_date;
                    lbusEmbassy.idoBase.embassy_no = lblEmbassy.GenerateEmbassyNo();
                    lbusEmbassy.idoBase.status_value = MasterConstants.common.ActiveStatus;
                    lbusEmbassy.idoBase.nationality_value = ibusEmbassyRegistration.idoBase.nationality_value;
                    lbusEmbassy.idoBase.embassy_type_value = ibusEmbassyRegistration.idoBase.embassy_type_value;
                    lbusEmbassy.idoBase.other_embassy_type = ibusEmbassyRegistration.idoBase.other_embassy_type;
                    lbusEmbassy.idoBase.is_listed_embassy = ibusEmbassyRegistration.idoBase.is_listed_embassy;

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

        public void CreateNewEmbassyRegistration()
        {
            if (ibusEmbassyRegistration != null)
            {
                ibusEmbassyRegistration.idoBase.status_value = EmbassyRegistrationConstants.ApplicationStatus.Pending_Submission;
                ibusEmbassyRegistration.idoBase.has_foreign_shareholder = MasterConstants.NoConst;
                ibusEmbassyRegistration.idoBase.registration_printed = MasterConstants.NoConst;
                iDLBase.UpdateConfigValueDescription();
            }
        }

        public void SaveEmbassyRegistrationBasicInfo()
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

        private void CheckEnderedEmbassydetailAlreadyinSystem()
        {
            try
            {
                if (ibusEmbassyRegistration.errorMsgList == null || ibusEmbassyRegistration.errorMsgList.Count == 0)
                {
                    CheckIfOrganizationNameAlreadyExists();

                    CheckIfEmbassyEmailAlreadyExists();

                    CheckIfEmbassyMobileAlreadyExists();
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


                //cdoEmbassyRegistration cdoEmbassyRegistration = dlBase.Select<cdoEmbassyRegistration>(
                //        new string[] { "CONTACT_NUMBER", "EMBASSY_REGISTRATION_ID" },
                //        new string[] { "=", "!=" },
                //        new object[] { ibusEmbassyRegistration.idoBase.contact_number, ibusEmbassyRegistration.idoBase.embassy_registration_id }
                //        ).FirstOrDefault();

                string Qruery = @"select * from APP_EMBASSY_REGISTRATION with(nolock) where CONTACT_NUMBER = @CONTACT_NUMBER and EMBASSY_REGISTRATION_ID != @EMBASSY_REGISTRATION_ID
                                        and STATUS_VALUE not in ('REJEC')";


                busEmbassyRegistration lbusEmbassyRegistration = dlBase.Select<busEmbassyRegistration>(Qruery,
                    new string[] { "@CONTACT_NUMBER", "@EMBASSY_REGISTRATION_ID" },
                    new object[] { ibusEmbassyRegistration.idoBase.contact_number, ibusEmbassyRegistration.idoBase.embassy_registration_id }
                    ).FirstOrDefault();

                if (lbusEmbassyRegistration != null && lbusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistration.errorMsgList == null)
                        ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4501);// Entered Contact Number already used by another embassy.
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

        public void CheckIfEmbassyEmailAlreadyExists()
        {
            try
            {
                //cdoEmbassyRegistration cdoEmbassyRegistration = dlBase.Select<cdoEmbassyRegistration>(
                //    new string[] { "EMAIL_ID", "EMBASSY_REGISTRATION_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmbassyRegistration.idoBase.email_id, ibusEmbassyRegistration.idoBase.embassy_registration_id }
                //    ).FirstOrDefault();

                string Qruery = @"select * from APP_EMBASSY_REGISTRATION with(nolock) where EMAIL_ID = @EMAIL_ID and EMBASSY_REGISTRATION_ID != @EMBASSY_REGISTRATION_ID
                                        and STATUS_VALUE not in ('REJEC')";


                busEmbassyRegistration lbusEmbassyRegistration = dlBase.Select<busEmbassyRegistration>(Qruery,
                    new string[] { "@EMAIL_ID", "@EMBASSY_REGISTRATION_ID" },
                    new object[] { ibusEmbassyRegistration.idoBase.email_id, ibusEmbassyRegistration.idoBase.embassy_registration_id }
                    ).FirstOrDefault();

                if (lbusEmbassyRegistration != null && lbusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistration.errorMsgList == null)
                        ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4502);// Entered Email already used by another embassy.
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
                //    new string[] { "ORGANIZATION_NAME", "EMBASSY_REGISTRATION_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmbassyRegistration.idoBase.organization_name, ibusEmbassyRegistration.idoBase.embassy_registration_id }
                //    ).FirstOrDefault() ;

                string Qruery = @"select * from APP_EMBASSY_REGISTRATION with(nolock) where LOWER(TRIM(ORGANIZATION_NAME)) = @ORGANIZATION_NAME 
                                    and EMBASSY_REGISTRATION_ID != @EMBASSY_REGISTRATION_ID";

                cdoEmbassyRegistration cdoEmbassyRegistration = dlBase.Select<cdoEmbassyRegistration>(
                    Qruery, new string[] { "@ORGANIZATION_NAME", "@EMBASSY_REGISTRATION_ID" },
                    new object[] { ibusEmbassyRegistration.idoBase.organization_name.ToLower().Trim(), ibusEmbassyRegistration.idoBase.embassy_registration_id }
                    ).FirstOrDefault();

                if (cdoEmbassyRegistration != null && cdoEmbassyRegistration.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistration.errorMsgList == null)
                        ibusEmbassyRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4503);//Organization Name already Exists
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
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusEmbassyRegistration.ientAddress = lInternalServiceLogic.SavePortalAddress(ibusEmbassyRegistration.ientAddress);

                }

                return ibusEmbassyRegistration.ientAddress;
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
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4504);//Organization Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4505);//Organization Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.organization_type_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4506);//Industry Type can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }
                else if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.other_industry_type) &&
                    ibusEmbassyRegistration.idoBase.organization_type_value == EmbassyRegistrationConstants.IndustryTypeConstatnt.Other_Industry)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4507);//Other Type Description can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.email_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4508);// Email can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistration.idoBase.contact_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4509);// Contact Number can not be empty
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
                ibusEmbassyRegistration.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusEmbassyRegistration.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusEmbassyRegistration.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusEmbassyRegistration.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusEmbassyRegistration.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusEmbassyRegistration.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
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

                    blEmbassyRegistrationContacts lblEmbassyRegistrationContacts = new blEmbassyRegistrationContacts(lbusEmbassyRegistrationContacts);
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

        private void LoadandSaveEmbassyRegistrationDocument()
        {
            try
            {
                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument == null || ibusEmbassyRegistration.ilstbusEmbassyRegistrationDocument.Count == 0)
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

        private void UpdateAssignOfficerInList(busEmbassyRegistrationAssignedOfficerHistory abusEmbassyRegistrationAssignedOfficerHistory, decimal actual_tat_in_minutes)
        {
            try
            {
                if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory != null && ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Count > 0)
                {
                    busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.embassy_registration_assigned_officer_history_id).FirstOrDefault();

                    int index = ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.IndexOf(lbusEmbassyRegistrationAssignedOfficerHistory);

                    lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.tat = Convert.ToString(actual_tat_in_minutes); 
                    int days = 0;
                    int hours = 0;
                    int minutes = 0;
                    blWorkflow.ConvertMinutesToWorkingTime(Convert.ToInt32(actual_tat_in_minutes), out days, out hours, out minutes);
                    lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_days = days;
                    lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_hours = hours;
                    lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.worked_tat_in_minutes = minutes;
                    blEmbassyRegistrationAssignedOfficerHistory lblEmbassyRegistrationAssignedOfficerHistory = new blEmbassyRegistrationAssignedOfficerHistory(lbusEmbassyRegistrationAssignedOfficerHistory);
                    lblEmbassyRegistrationAssignedOfficerHistory.Save();
                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory[index] = lbusEmbassyRegistrationAssignedOfficerHistory;
                }
                if (!string.IsNullOrWhiteSpace(abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to))
                {
                    abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_by);

                    abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(abusEmbassyRegistrationAssignedOfficerHistory.idoBase.assigned_to);

                    if (ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory == null)
                        ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory = new List<busEmbassyRegistrationAssignedOfficerHistory>();

                    ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.Add(abusEmbassyRegistrationAssignedOfficerHistory);
                }
                ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory = ibusEmbassyRegistration.ilstbusEmbassyRegistrationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.embassy_registration_assigned_officer_history_id).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw;
            }
        }

        #region SubmitEmbassyRegistration
        public long SumbitandEmbassyRegistration()
        {
            try
            {
                string DMSFOlderId = "";
                ///1. Save Embassybasinc infor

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

                            ibusEmbassyRegistration.errorMsgList.AddRange(ibusEmbassyRegistration.ibusEmbassyRegistrationPrimaryContact.errorMsgList);
                            return 0;
                        }

                        ibusEmbassyRegistration.idoBase.Folder_Id = CreateDMSFolderforEmbassyRegistration();

                        Save();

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

        private long CreateDMSFolderforEmbassyRegistration()
        {
            try
            {
                long FolderId = blDMS.CreateDMSFolderforRegistration(MasterConstants.ReferenceType.Embassy_Registration, ibusEmbassyRegistration.idoBase.registration_ref_no);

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
                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase != null && ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    ibusEmbassyRegistration.idoBase.status_value = EmbassyRegistrationConstants.ApplicationStatus.Pending_Verification;
                    Save();
                    InitiateWorkflow();
                    SendEmailToEmbassy();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToEmbassy()
        {
            try
            {
                List<string> paramerters = GetParametersForEmail();
                UserInfo lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(ibusEmbassyRegistration.idoBase.email_id, paramerters, EmailTemplatesConstants.EmbassyApplicationSubmittedMail, lUserInfo);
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
                lstparamerters.Add(ibusEmbassyRegistration.idoBase.organization_name);
                lstparamerters.Add(ibusEmbassyRegistration.idoBase.registration_ref_no);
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
                if (ibusEmbassyRegistration.idoBase.work_flow_id == 0)
                {
                    busWorkflow lbusWorkflow = new busWorkflow();
                    busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                    blWorkflow lblWorkflow = new blWorkflow(lbusWorkflow);
                    lbusWorkflowParams.workflow_template_guid = AdminWrapper.GetMetadataValueBasedOnMetadataName(EmbassyRegistrationConstants.Workflow_Configuration.Config_Id, EmbassyRegistrationConstants.Workflow_Configuration.Constant, EmbassyRegistrationConstants.Workflow_Configuration.Workflow_Template_MetadataName);
                    //lbusWorkflowParams.workflow_template_guid = "1dbaf218-deef-49a9-a018-246814d54a51";
                    lbusWorkflowParams.source_ref_value = EmbassyRegistrationConstants.Workflow_Configuration.Constant;
                    lbusWorkflowParams.source_ref_id = EmbassyRegistrationConstants.Workflow_Configuration.Config_Id;
                    lbusWorkflowParams.source_primary_key = ibusEmbassyRegistration.idoBase.embassy_registration_id;
                    lbusWorkflowParams.source_ref_no = ibusEmbassyRegistration.idoBase.registration_ref_no;
                    lbusWorkflowParams.assignToInitiator = false;
                    lbusWorkflowParams.assignByWorkLoad = true;
                    ibusEmbassyRegistration.ibusWorkflow = lblWorkflow.InitiateWorkflow(lbusWorkflowParams);
                    ibusEmbassyRegistration.idoBase.work_flow_id = lbusWorkflow.idoBase.workflow_id;
                    new blBase(ibusEmbassyRegistration).Save();

                    InsertEmbassyRegistrationAssignOfficer(ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep, ibusEmbassyRegistration.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.actual_tat_in_minutes);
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


        #endregion

        public byte[] PrintSumbittedEmbassyRegistrationApplication()
        {
            byte[] byteResult = null;
            try
            {
                if (ibusEmbassyRegistration != null && ibusEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    Open();
                    LoadEmbassyRegistrationChildDetails();
                    using (ExternalTemplateService lExternalTemplateService = new ExternalTemplateService())
                    {
                        //byteResult = lExternalTemplateService.PrintAppliedEmbassyRegisteredApplication(ibusEmbassyRegistration);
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
