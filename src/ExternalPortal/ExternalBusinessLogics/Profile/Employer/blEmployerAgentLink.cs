using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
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
    public class blEmployerAgentLink : blBase
    {
        public blEmployerAgentLink(busEmployerAgentLink abusEmployerAgentLink) : base(abusEmployerAgentLink)
        {
            ibusEmployerAgentLink = abusEmployerAgentLink;
            iDLBase = new dlBase(abusEmployerAgentLink.idoBase);
        }

        [DataMember]
        public busEmployerAgentLink ibusEmployerAgentLink { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void CreateNewEmployerAgentLink()
        {
            try
            {
                ibusEmployerAgentLink.idoBase.linked_by_full_name = GetFullNameOfEmployerContactByLinkedId();
                ibusEmployerAgentLink.idoBase.linked_date = DateTime.Now;
                ibusEmployerAgentLink.idoBase.start_date = DateTime.Now;
                ibusEmployerAgentLink.idoBase.status_value = MasterConstants.common.ActiveStatus;

                LoadEmployerAgentLinkPermitType();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadEmployerAgentLinkPermitType()
        {
            try
            {
                if (ibusEmployerAgentLink != null && ibusEmployerAgentLink.idoBase != null && ibusEmployerAgentLink.idoBase.employer_agent_link_id > 0)
                {
                    List<busEmployerAgentLinkPermitType> ilstbusEmployerAgentLinkPermitType = dlBase.Select<busEmployerAgentLinkPermitType>(new string[] { "EMPLOYER_AGENT_LINK_ID" }, new string[] { "=" }, new object[] { ibusEmployerAgentLink.idoBase.employer_agent_link_id });
                    if (ilstbusEmployerAgentLinkPermitType != null && ilstbusEmployerAgentLinkPermitType.Count > 0)
                    {
                        ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType = ilstbusEmployerAgentLinkPermitType;
                    }
                }
                LoadInitialEmployerAgentLinkPermitType(ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialEmployerAgentLinkPermitType(List<busEmployerAgentLinkPermitType> ilstbusEmployerAgentLinkPermitType)
        {
            try
            {


                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmployerConstants.Employer.contact_permit_type);

                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    
                  
                    if (ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType == null)
                    {
                        ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType = new List<busEmployerAgentLinkPermitType>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        if (!CheckPermitTypeAlreadyExists(ilstbusEmployerAgentLinkPermitType, lentConfigValue.ConfigConstant))
                        {
                            busEmployerAgentLinkPermitType lbusEmployerAgentLinkPermitType = new busEmployerAgentLinkPermitType();
                            lbusEmployerAgentLinkPermitType.idoBase.contact_permit_type_value = lentConfigValue.ConfigConstant;
                            lbusEmployerAgentLinkPermitType.idoBase.contact_permit_type_description = lentConfigValue.ConfigConstDescription;
                            lbusEmployerAgentLinkPermitType.idoBase.employer_agent_link_id = ibusEmployerAgentLink.idoBase.employer_agent_link_id;
                            ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType.Add(lbusEmployerAgentLinkPermitType);
                        }

                    }
                    var itemsToRemove = ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType
                                  .Where(x => x.idoBase.contact_permit_type_value == PermitApplicationConstants.PermitApplication.exemption_category)
                                     .ToList();

                    foreach (var item in itemsToRemove)
                    {
                        ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType.Remove(item);
                    }                  
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private bool CheckPermitTypeAlreadyExists(List<busEmployerAgentLinkPermitType> ilstbusEmployerAgentLinkPermitType, string configConstant)
        {
            try
            {
                bool Result = false;
                if (ilstbusEmployerAgentLinkPermitType != null && ilstbusEmployerAgentLinkPermitType.Count > 0)
                {
                    busEmployerAgentLinkPermitType lbusEmployerAgentLinkPermitType = ilstbusEmployerAgentLinkPermitType.Where(x => x.
                    idoBase.contact_permit_type_value == configConstant).FirstOrDefault();
                    if (lbusEmployerAgentLinkPermitType != null)
                    {
                        Result = true;
                    }

                }
                return Result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void OpenEmployerAgentLink()
        {
            try
            {
                if (ibusEmployerAgentLink != null && ibusEmployerAgentLink.idoBase != null && ibusEmployerAgentLink.idoBase.employer_agent_link_id > 0)
                {
                    Open();
                    GetAllChildsOfEmployerAgentLink();
                    ibusEmployerAgentLink.idoBase.linked_by_full_name = GetFullNameOfEmployerContactByLinkedId();
                    LoadEmployerAgentLinkPermitType();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveEmployerAgentLink()
        {
            try
            {
                bool ismailsend = false;

                if (ibusEmployerAgentLink != null && ibusEmployerAgentLink.idoBase != null)
                {
                    ValidateEmployerAgentLinkSave();
                    if (ibusEmployerAgentLink.errorMsgList == null || ibusEmployerAgentLink.errorMsgList.Count == 0)
                    {
                        if(ibusEmployerAgentLink.idoBase.employer_agent_link_id==0)
                        {
                            ismailsend = true;
                        }
                        Save();

                        if (ibusEmployerAgentLink != null && ibusEmployerAgentLink.idoBase.employer_agent_link_id > 0)
                        {
                            if (ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType != null && ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType.Count > 0)
                            {
                                foreach (var obj in ibusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType)
                                {
                                    obj.idoBase.employer_agent_link_id = ibusEmployerAgentLink.idoBase.employer_agent_link_id;
                                    obj.idoBase.agent_id = ibusEmployerAgentLink.idoBase.agent_id;
                                    blEmployerAgentLinkPermitType lblEmployerAgentLinkPermitType = new blEmployerAgentLinkPermitType(obj);
                                    lblEmployerAgentLinkPermitType.SaveEmployerAgentLinkPermitType();

                                }

                            }
                        }
                        if (ismailsend)
                        {
                            SendEmailForEmployerlinkingAnAgent();
                        }
                    }
                }
                //SetEmployerAgentLinkSearchResult();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void SendEmailForEmployerlinkingAnAgent()
        {
            try
            {
                string email_id = string.Empty;
                DataSet ldataset = dlBase.SelectSP("APP_SP_GetAgentMailId", new string[] { "@AgentID", "@ContactTypeValue" }, new object[]
                         { ibusEmployerAgentLink.idoBase.agent_id, "ADMIN" });

                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(
                    new string[] {  "EMPLOYER_ID" },
                    new string[] { "="},
                    new object[] { ibusEmployerAgentLink.idoBase.employer_id }).FirstOrDefault();

                if (ldataset.Tables != null  && ldataset.Tables.Count >0)
                {
                    if (ldataset.Tables.Count > 0 && ldataset.Tables[0].Rows.Count > 0)
                    {
                        email_id = Convert.ToString(ldataset.Tables[0].Rows[0][0]);
                        string EmployerName = Convert.ToString(ldataset.Tables[0].Rows[0][1]);
                        string AgentName = Convert.ToString(ldataset.Tables[0].Rows[0][2]);
                        if(lcdoEmployer!=null)
                        {
                            EmployerName = lcdoEmployer.organization_name;
                        }

                        if (!string.IsNullOrEmpty(email_id))
                        {
                            if (ibusEmployerAgentLink != null && ibusEmployerAgentLink.idoBase != null)
                            {
                                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                                List<string> paramerters = GetParametersForForEmployerlinkingAnAgent(EmployerName, AgentName);
                                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.MailForEmployerlinkingAnAgent, aUserInfo);
                                //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusAgentRegistration);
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
        private List<string> GetParametersForForEmployerlinkingAnAgent(string EmployerName,string AgentName)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusEmployerAgentLink != null && ibusEmployerAgentLink.idoBase != null)
                {
                 
                    //0 Agent Name
                    if(!string.IsNullOrWhiteSpace(AgentName))
                    {
                        lstparamerters.Add(AgentName);
                    }
                    //1 Employer Name
                    if (!string.IsNullOrWhiteSpace(EmployerName))
                    {
                        lstparamerters.Add(EmployerName);

                    }
                    //lstparamerters.Add(Convert.ToString(DateTime.Now));
                    //string url = ConfigurationManager.AppSettings["ImmiHubURL"];
                    //if (!string.IsNullOrEmpty(url))
                    //{
                    //    lstparamerters.Add(url.ToString());
                    //}
                    //else
                    //{
                    //    lstparamerters.Add(" ");
                    //}
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private void ValidateEmployerAgentLinkSave()
        {
            try
            {
                if (ibusEmployerAgentLink.errorMsgList == null)
                {
                    ibusEmployerAgentLink.errorMsgList = new List<uMessage>();
                }
                //CheckIfAgentAlreadyLinkedToEmployer();
                DataSet lDataSet = dlBase.SelectSP(EmployerConstants.EmployerSP.APP_SP_ValidateEmployerAgentLinkSave,
                    new string[] { "@AGENT_ID", "@EMPLOYER_ID", "@EMPLOYER_AGENT_LINK_ID", "@START_DATE", "@END_DATE", "@STATUS_VALUE" },
                    new object[] { ibusEmployerAgentLink.idoBase.agent_id, ibusEmployerAgentLink.idoBase.employer_id, ibusEmployerAgentLink.idoBase.employer_agent_link_id, ibusEmployerAgentLink.idoBase.start_date, ibusEmployerAgentLink.idoBase.end_date, MasterConstants.common.ActiveStatus });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow lDataRow in lDataSet.Tables[0].Rows)
                    {
                        ibusEmployerAgentLink.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = lDataRow["ERROR_MSG"].ToString() });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfAgentAlreadyLinkedToEmployer()
        {
            try
            {
                cdoEmployerAgentLink lcdoEmployerAgentLink = dlBase.Select<cdoEmployerAgentLink>(
                    new string[] { "AGENT_ID", "EMPLOYER_ID", "EMPLOYER_AGENT_LINK_ID" },
                    new string[] { "=", "=", "!=" },
                    new object[] { ibusEmployerAgentLink.idoBase.agent_id, ibusEmployerAgentLink.idoBase.employer_id, ibusEmployerAgentLink.idoBase.employer_agent_link_id }).ToList().FirstOrDefault();
                if (lcdoEmployerAgentLink != null)
                {
                    ibusEmployerAgentLink.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2018) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SetEmployerAgentLinkSearchResult()
        {
            try
            {
                busEmployerAgentLinkSearch lbusEmployerAgentLinkSearch = new busEmployerAgentLinkSearch();
                lbusEmployerAgentLinkSearch.employer_id = ibusEmployerAgentLink.idoBase.employer_id;
                lbusEmployerAgentLinkSearch.PageNumber = 1;
                lbusEmployerAgentLinkSearch.PageSize = 10;
                lbusEmployerAgentLinkSearch.OrderByColumnName = "EAL.EMPLOYER_AGENT_LINK_ID";
                ibusEmployerAgentLink.ibusEmployerAgentLinkSearchResultSet = blBase.SearchResultSetByPage<busEmployerAgentLinkSearchSet, busEmployerAgentLinkSearch>(lbusEmployerAgentLinkSearch);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void GetAllChildsOfEmployerAgentLink()
        {
            try
            {
                if (ibusEmployerAgentLink != null && ibusEmployerAgentLink.idoBase != null && ibusEmployerAgentLink.idoBase.employer_agent_link_id > 0)
                {
                    if (ibusEmployerAgentLink.idoBase.agent_id > 0)
                    {
                        ibusEmployerAgentLink.ibusAgent = dlBase.Select<busAgent>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { ibusEmployerAgentLink.idoBase.agent_id }).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private string GetFullNameOfEmployerContactByLinkedId()
        {
            string employer_contact_name = string.Empty;
            try
            {
                if (ibusEmployerAgentLink.idoBase.linked_by > 0)
                {
                    busEmployerContacts lbusEmployerContacts = dlBase.Select<busEmployerContacts>(new string[] { "EMPLOYER_CONTACT_ID" }, new string[] { "=" }, new object[] { ibusEmployerAgentLink.idoBase.linked_by }).FirstOrDefault();
                    if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase != null)
                    {
                        employer_contact_name = lbusEmployerContacts.idoBase.contact_first_name + " " + lbusEmployerContacts.idoBase.contact_sur_name;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return employer_contact_name;
        }

        public void DeleteEmployerAgentLink()
        {
            try
            {
                if (ibusEmployerAgentLink != null && ibusEmployerAgentLink.idoBase != null && ibusEmployerAgentLink.idoBase.employer_agent_link_id > 0)
                {
                    Open();
                    HardDelete();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
