using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Spreadsheet;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
using ITGAdminServiceContract;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationInterviewSchedule : blBase
    {
        public blPermitApplicationRecommendationInterviewSchedule(busPermitApplicationRecommendationInterviewSchedule abusPermitApplicationRecommendationInterviewSchedule) : base(abusPermitApplicationRecommendationInterviewSchedule)
        {
            ibusPermitApplicationRecommendationInterviewSchedule = abusPermitApplicationRecommendationInterviewSchedule;
            iDLBase = new dlBase(abusPermitApplicationRecommendationInterviewSchedule.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationInterviewSchedule ibusPermitApplicationRecommendationInterviewSchedule { get; private set; }


        public busPermitApplication SaveInterviewScheduleCustomerResponse(busPermitApplicationRecommendation abusPermitApplicationRecommendation)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (ibusPermitApplicationRecommendationInterviewSchedule != null && ibusPermitApplicationRecommendationInterviewSchedule.idoBase != null && ibusPermitApplicationRecommendationInterviewSchedule.idoBase.permit_application_recommendation_id > 0)
                {
                    ibusPermitApplicationRecommendationInterviewSchedule.idoBase.is_responded = MasterConstants.YesConst;
                    ibusPermitApplicationRecommendationInterviewSchedule.idoBase.response_date = DateTime.Now;
                    Save();

                }


                if (ibusPermitApplicationRecommendationInterviewSchedule.idoBase.permit_application_recommendation_interview_schedule_id > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = abusPermitApplicationRecommendation.idoBase.permit_application_id;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationforPreview();
                    lbusPermitApplication.idoBase.recommendation_value = abusPermitApplicationRecommendation.idoBase.parent_recommendation_value;

                    if(ibusPermitApplicationRecommendationInterviewSchedule.idoBase.is_reschedule == MasterConstants.YesConst)
                    {
                        lbusPermitApplication.idoBase.status_value = "RESCH";
                        lbusPermitApplication.idoBase.external_status_value = "RESCH";
                    }
                    lblPermitApplication.Save();

                    ChangeWorkFlowStepStatus(ref lbusPermitApplication);

                    SendMailtoAssignedOfficer(lbusPermitApplication.userInfo, lbusPermitApplication, lbusPermitApplication.ibusWorkflow.ibusCurrentWorkflowElementStep);
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusPermitApplication;
        }


        public void ChangeWorkFlowStepStatus(ref busPermitApplication abusPermitApplication)
        {
            try
            {
                busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                blWorkflow lblWorkflow = new blWorkflow(new busWorkflow());
                lbusWorkflowParams.workflow_id = abusPermitApplication.idoBase.work_flow_id;
                LoadWorkflowandStep(ref abusPermitApplication);
                lbusWorkflowParams.workflow_step_id = abusPermitApplication.ibusWorkflow.ibusCurrentWorkflowElementStep.idoBase.workflow_element_step_id;
                lbusWorkflowParams.ibusBaseApplication = abusPermitApplication;
                lbusWorkflowParams.assignByWorkLoad = true;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void LoadWorkflowandStep(ref busPermitApplication abusPermitApplication)
        {
            try
            {
                busWorkflowParams lbusWorkflowParams = new busWorkflowParams();
                busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                blWorkflow lblWorkflow = new blWorkflow(new busWorkflow());
                lbusWorkflowParams.workflow_id = abusPermitApplication.idoBase.work_flow_id;
                blWorkflowElementStep lblWorkflowElementStep = new blWorkflowElementStep(lbusWorkflowElementStep);

                if (abusPermitApplication.ibusWorkflow == null)
                    abusPermitApplication.ibusWorkflow = new busWorkflow();

                string ElapsedDays = lblWorkflow.CalculateRemainingTotalTAT(lbusWorkflowParams.workflow_id);

                if (abusPermitApplication.ibusWorkflow.ibusCurrentWorkflowElementStep == null)
                    abusPermitApplication.ibusWorkflow.ibusCurrentWorkflowElementStep = new busWorkflowElementStep();

                abusPermitApplication.ibusWorkflow.ibusCurrentWorkflowElementStep = blWorkflowElementStep.GetCurrentWorkflowStepByWorkflowId(lbusWorkflowParams.workflow_id);

                
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendMailtoAssignedOfficer(Galaxy.Common.UserInfo userInfo, busPermitApplication aibusPermitApplication, busWorkflowElementStep abusWorkflowElementStep)
        {
            try
            {
                entUser lentuser = new entUser();
                string AssignedOfficerMail = "";
                if (abusWorkflowElementStep.idoBase.assigned_to != null)
                {
                    lentuser = new srvAdminServiceUtility().GetUserByUserLoginId(abusWorkflowElementStep.idoBase.assigned_to);

                    if (lentuser != null)
                    {
                        AssignedOfficerMail = lentuser.EmailId;
                    }
                    if (userInfo == null)
                    {
                        userInfo = new Galaxy.Common.UserInfo();
                        userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    }
                }


                if (aibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                {
                    busEmployerContacts lbusEmployerContacts = new busEmployerContacts()
                    {
                        idoBase = new cdoEmployerContacts()
                        {
                            employer_contact_id = aibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };
                }

                if (!string.IsNullOrWhiteSpace(AssignedOfficerMail))
                {
                    List<string> paramerters = GetParametersForAfterResponceSumbissionEmail  (aibusPermitApplication, lentuser);

                    cdoCommunicationTracking lcdoCommunicationTracking =  EmailWrapper.SendEmail(AssignedOfficerMail, paramerters,   EmailTemplatesConstants.ScheduleInterviewCustomerResponse,  userInfo, null);
                    blWorkPermitApplication lblWorkPermitApplication = new blWorkPermitApplication(aibusPermitApplication);
                    lblWorkPermitApplication.InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, aibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        private List<string> GetParametersForAfterResponceSumbissionEmail(busPermitApplication aibusPermitApplication, entUser aentUser)
        {
            List<string> lststring = new List<string>();
            string fullname = string.Empty;
            try
            {

                DataSet ldtset = dlBase.SelectSP("APP_SP_PRINT_PERMIT_AND_REJECTION_LETTER", new string[] { "@PERMIT_APPLICATION_ID" },
                      new object[] { aibusPermitApplication.idoBase.permit_application_id });

                if (ldtset != null && ldtset.Tables != null)
                {
                    DataTable primaryapplicant = ldtset.Tables[0];

                    if (primaryapplicant != null && primaryapplicant.Rows.Count > 0)
                    {

                        foreach (DataRow rw in primaryapplicant.Rows)
                        {
                            if (rw["APPLICANT_NAME"] != null)
                            {
                                fullname = Convert.ToString(rw["APPLICANT_NAME"]);
                            }
                        }
                    }
                }

                if (aibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                {
                    busIndividualUser lbusIndividualUser = new busIndividualUser()
                    {
                        idoBase = new cdoIndividualUser()
                        {
                            individual_user_id = aibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    if (lbusIndividualUser != null)
                    {
                        new blIndividualUser(lbusIndividualUser).Refresh();
                    }

                    //0 Individual Name
                    lststring.Add(string.Concat(lbusIndividualUser.idoBase.first_name, lbusIndividualUser.idoBase.last_name));
                }
                //1 Applicant Name
                lststring.Add(fullname);

                //2 Application No
                lststring.Add(aibusPermitApplication.idoBase.permit_application_no);

                //3 Responce date
                lststring.Add(ibusPermitApplicationRecommendationInterviewSchedule.idoBase.response_date.Value.ToString("dd MMM yyyy"));

                //4 Responce date
                lststring.Add(ibusPermitApplicationRecommendationInterviewSchedule.idoBase.customer_response);


                if (aentUser != null)
                {
                    //5 Assigned Officer Name
                    lststring.Add(string.Concat(aentUser.FirstName, " ", aentUser.LastName));
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return lststring;
        }
    }
}
