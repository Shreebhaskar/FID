using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudentPermitStatus : blBase
    {
        public blStudentPermitStatus(busStudentPermitStatus abusStudentPermitStatus) : base(abusStudentPermitStatus)
        {
            ibusStudentPermitStatus = abusStudentPermitStatus;
            iDLBase = new dlBase(abusStudentPermitStatus.idoBase);
        }

        [DataMember]
        public busStudentPermitStatus ibusStudentPermitStatus { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void CreateStudyPermitStatus()
        {
            try
            {
                if(!string.IsNullOrWhiteSpace(ibusStudentPermitStatus.idoBase.permit_no))
                {
                    cdoPermit lcdoPermit = dlBase.Select<cdoPermit>(new string[] { "PERMIT_NUMBER" }, new string[] { "=" }, new object[] { ibusStudentPermitStatus.idoBase.permit_no }).FirstOrDefault();
                    if(lcdoPermit!=null)
                    {
                        ibusStudentPermitStatus.ibusPermit.idoBase = lcdoPermit;
                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void OpenStudyPermitStatus()
        {
            try
            {
                Open();

                cdoPermit lcdoPermit = dlBase.Select<cdoPermit>(new string[] { "PERMIT_NUMBER" }, new string[] { "=" }, new object[] { ibusStudentPermitStatus.idoBase.permit_no }).FirstOrDefault();
                if (lcdoPermit != null)
                {
                    ibusStudentPermitStatus.ibusPermit.idoBase = lcdoPermit;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveStudyPermitStatus()
        {
            try
            {
                Save();

                SendEmailForStudentStatusChanged();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SendEmailForStudentStatusChanged()
        {
            try
            {
                JWTUserData userdata=ApplicationUtility.ApplicationWrapper.GetDesrializedJWTUserData();

                if (ibusStudentPermitStatus != null && ibusStudentPermitStatus.idoBase != null)
                {
                    Thread SecondThread = null;
                    SecondThread = new Thread(
                   new ThreadStart(() => SentEmailtoInternalOfficerforStudentStatusChanged(ibusStudentPermitStatus.userInfo, userdata)));
                    SecondThread.IsBackground = true;
                    SecondThread.Start();

                    //SentEmailtoInternalOfficerforStudentStatusChanged(ibusStudentPermitStatus.userInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SentEmailtoInternalOfficerforStudentStatusChanged(Galaxy.Common.UserInfo userInfo, JWTUserData userdata)
        {
            try
            {
                string StudyPermitProcessingMail = string.Empty;
                string SeniorImigrationMail = string.Empty;
                string ManagerMail = string.Empty;
                string ccmailids = string.Empty;

                if (ibusStudentPermitStatus != null && ibusStudentPermitStatus.idoBase != null)
                {
                    StudyPermitProcessingMail = GetUserEmailIds(PermitApplicationConstants.StudentStatusChangeMailSendOfficer.study_processing_officer_group);
                    SeniorImigrationMail = GetUserEmailIds(PermitApplicationConstants.StudentStatusChangeMailSendOfficer.senior_immigration_officer_group);
                    ManagerMail = GetUserEmailIds(PermitApplicationConstants.StudentStatusChangeMailSendOfficer.manager);
                    string ToMail = string.Concat(StudyPermitProcessingMail,
                               string.IsNullOrEmpty(SeniorImigrationMail) ? "" : "," + SeniorImigrationMail,
                               string.IsNullOrEmpty(ManagerMail) ? "" : "," + ManagerMail);

                    List<string> paramerters = GetParametersForStudentStatusChangedEmail(userdata);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(ToMail, paramerters, EmailTemplatesConstants.Student_Status_Changed_Mail, userInfo, null, ccmailids);
                   
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForStudentStatusChangedEmail(JWTUserData userdata)
        {
            List<string> lststring = new List<string>();
            try
            {             

                string StudentName = "";
                string StudentStatus = "";   
                string PermitNumber = "";
                string LoginContactName = "";
                busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                busIndividualUser lbusIndividualUser = new busIndividualUser();
                busPermitApplication lbusPermitApplication = new busPermitApplication();

               if (ibusStudentPermitStatus!=null&&ibusStudentPermitStatus.idoBase!=null)
               {
                    StudentStatus = ibusStudentPermitStatus.idoBase.status_description;
               }
                cdoPermit lcdoPermit = dlBase.Select<cdoPermit>(new string[] { "PERMIT_NUMBER" }, new string[] { "=" }, new object[] { ibusStudentPermitStatus.idoBase.permit_no }).FirstOrDefault();
                if (lcdoPermit != null)
                {
                    StudentName = lcdoPermit.first_name+" "+lcdoPermit.last_name;
                    PermitNumber = lcdoPermit.ibms_permit_ref_no;

                    lbusPermitApplication = new busPermitApplication()
                    {
                        idoBase = new cdoPermitApplication()
                        {
                            permit_application_id = lcdoPermit.permit_application_id
                        }
                    };

                    new blPermitApplication(lbusPermitApplication).Refresh();
                }

                if (userdata.Login_Type == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                {
                    lbusInstitutionContacts = new busInstitutionContacts()
                    {
                        idoBase = new cdoInstitutionContacts()
                        {
                            institution_contact_id = userdata.user_serial_id
                        }
                    };

                    new blInstitutionContacts(lbusInstitutionContacts).Refresh();

                    LoginContactName = lbusInstitutionContacts.idoBase.contact_first_name+" "+lbusInstitutionContacts.idoBase.contact_sur_name;
                }
                //else if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                //{
                //    lbusIndividualUser = new busIndividualUser()
                //    {
                //        idoBase = new cdoIndividualUser()
                //        {
                //            individual_user_id = lbusPermitApplication.idoBase.applied_by_source_id
                //        }
                //    };

                //    new blIndividualUser(lbusIndividualUser).Refresh();

                //    LoginContactName = lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.last_name;
                //}

                //0
                lststring.Add(StudentName);
                //1
                lststring.Add(StudentStatus);
                //2
                lststring.Add(PermitNumber);
                //3
                lststring.Add(LoginContactName);
                

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return lststring;
        }

        private string GetUserEmailIds(string Config_Constant)
        {
            if (Config_Constant == null)
                return string.Empty;

            entConfigValue lentConfigValue = new entConfigValue();
           
            lentConfigValue = new srvAdminServiceUtility().
                GetConfigValueByConfigIdandConfigConst(PermitApplicationConstants.StudentStatusChangeMailSendOfficer.student_status_changed_id,
                Config_Constant);
            string groupName = lentConfigValue.ConfigConstDescription;
            if (!string.IsNullOrWhiteSpace(groupName))
            {
                List<cdoUser> lstcdoUser = ApplicationUtility.ApplicationWrapper.GetListOfUserQueryByGroup(groupName);
                if (lstcdoUser != null && lstcdoUser.Count > 0)
                {
                    return GetUserEmailIds(lstcdoUser);
                }
            }

            return string.Empty;
        }

        private string GetUserEmailIds(List<cdoUser> alstcdoUser)
        {
            if (alstcdoUser == null || alstcdoUser.Count <= 0)
                return string.Empty;

            string emailIds = string.Empty;

            foreach (var user in alstcdoUser)
            {
                if (string.IsNullOrWhiteSpace(emailIds))
                    emailIds = user.email_id;
                else
                    emailIds = emailIds + "," + user.email_id;
            }

            return emailIds;
        }
    }
}
