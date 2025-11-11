using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using static ApplicationConstants.MasterConstants;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgent : blBase
    {
        public blAgent(busAgent abusAgent) : base(abusAgent)
        {
            ibusAgent = abusAgent;
            iDLBase = new dlBase(abusAgent.idoBase);
        }

        [DataMember]
        public busAgent ibusAgent { get; private set; }

        static object _RefNoNoLock = new object();
        public string GenerateAgentNo()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusAgent.idoBase.agent_no))
                {
                    DataSet dt = dlBase.SelectSP(AgentConstants.AgentSP.APP_SP_GenerateAgentRefNo, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { AgentConstants.ReferenceNoConst.RefNo_Config_ID, AgentConstants.ReferenceNoConst.RefNo_Config_Constatnt, AgentConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusAgent.idoBase.agent_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusAgent.idoBase.agent_no;
            }
        }

        
        public void OpenAgentWithChilds()
        {
            try
            {
                if (ibusAgent?.idoBase?.agent_id > 0)
                {
                    Open();
                    LoadAllAgentChilds();
                    CalculateDocumentExpiryDays();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CalculateDocumentExpiryDays()
        {
            try
            {
                if (ibusAgent.ilstbusAgentDocuments != null && ibusAgent.ilstbusAgentDocuments.Count > 0)
                {
                    foreach (var obj in ibusAgent.ilstbusAgentDocuments)
                    {
                        if (obj?.idoBase?.expiry_date != null)
                        {
                            long expiryday = ((long)(obj.idoBase.expiry_date.Value - ibusAgent.idoBase.registration_date).TotalDays);

                            if (expiryday > 0)
                            {
                                obj.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", expiryday);
                            }
                            else
                            {
                                obj.idoBase.str_expiry_comment = string.Format("Expired");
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

        public void LoadAllAgentChilds()
        {
            try
            {
                if (ibusAgent?.idoBase?.agent_id > 0)
                {
                    DataSet ds = dlBase.SelectSP(AgentConstants.AgentSP.APP_INT_SP_GetAllChildsOfAgent, new string[] { "@Agent_ID" }, new object[] { ibusAgent.idoBase.agent_id });
                    if (ds?.Tables?.Count > 0)
                    {
                        if (ds.Tables[0]?.Rows?.Count > 0)
                        {
                            ibusAgent.ilstbusAgentContact = blBase.GetList<busAgentContact>(ds.Tables[0]);
                            foreach (busAgentContact lbusAgentContact in ibusAgent.ilstbusAgentContact)
                            {
                                lbusAgentContact.ientAddress = LoadAddress(lbusAgentContact.idoBase.address_id);
                            }
                        }
                        if (ds.Tables[1]?.Rows?.Count > 0)
                        {
                            ibusAgent.ilstbusAgentDocuments = blBase.GetList<busAgentDocuments>(ds.Tables[1]);
                            foreach (busAgentDocuments doc in ibusAgent.ilstbusAgentDocuments)
                            {
                                blAgentDocuments lblAgentDocuments = new blAgentDocuments(doc);
                                lblAgentDocuments.LoadAgentDocumentFile();
                            }
                        }
                        //if (ds.Tables[2]?.Rows?.Count > 0)
                        //{
                        //    ibusAgent.ilstbusAgentAgentLink = blBase.GetList<busAgentAgentLink>(ds.Tables[2]);
                        //    if (ds.Tables[3]?.Rows?.Count > 0)
                        //    {
                        //        List<busAgent> lstbusAgent = blBase.GetList<busAgent>(ds.Tables[3]);
                        //        foreach (busAgentAgentLink lbusAgentAgentLink in ibusAgent.ilstbusAgentAgentLink)
                        //        {
                        //            lbusAgentAgentLink.ibusAgent = lstbusAgent.Where(x => x.idoBase.agent_id == lbusAgentAgentLink.idoBase.agent_id).ToList().FirstOrDefault();
                        //        }
                        //    }
                        //}
                        if (ds.Tables[3]?.Rows?.Count > 0)
                        {
                            ibusAgent.ilstbusEmployer = blBase.GetList<busEmployer>(ds.Tables[3]);
                        }

                        if (ds.Tables[4]?.Rows?.Count > 0)
                        {
                            DataTable ApplicationCount = ds.Tables[4];

                            if (ApplicationCount != null && ApplicationCount.Rows.Count > 0)
                            {
                                DataRow rw = ds.Tables[4].Rows[0];

                                double Total_application = 0;
                                double Total_approved = 0;
                                double Total_rejected = 0;
                                double Total_pending = 0;

                                if (rw["TOTAL_APPLIED"] != DBNull.Value)
                                {
                                    double.TryParse(Convert.ToString(rw["TOTAL_APPLIED"]), out Total_application);

                                }

                                if (rw["TOTAL_PENDING"] != DBNull.Value)
                                {
                                    double.TryParse(Convert.ToString(rw["TOTAL_PENDING"]), out Total_pending);

                                }

                                if (rw["TOTAL_REJECTED"] != DBNull.Value)
                                {
                                    double.TryParse(Convert.ToString(rw["TOTAL_REJECTED"]), out Total_rejected);

                                }

                                if (rw["TOTAL_APPROVED"] != DBNull.Value)
                                {
                                    double.TryParse(Convert.ToString(rw["TOTAL_APPROVED"]), out Total_approved);

                                }

                                ibusAgent.idoBase.total_application_count = Convert.ToInt64(Total_application);
                                ibusAgent.idoBase.total_approved_count = Convert.ToInt64(Total_approved);
                                ibusAgent.idoBase.total_rejected_count = Convert.ToInt64(Total_rejected);
                                if (Total_application > 0 && Total_approved > 0)
                                {
                                    ibusAgent.idoBase.approved_Percentage = Convert.ToInt64((Total_approved / Total_application) * 100);

                                }
                                if (Total_application > 0 && Total_rejected > 0)
                                {
                                    ibusAgent.idoBase.reject_Percentage = Convert.ToInt64((Total_rejected / Total_application) * 100);
                                }

                                if (Total_application > 0 && Total_pending > 0)
                                {
                                    ibusAgent.idoBase.pending_Percentage = Convert.ToInt64((Total_pending / Total_application) * 100);
                                }

                            }
                        }
                    }
                    if (ibusAgent.idoBase.address_id > 0)
                    {
                        ibusAgent.ientAddress = LoadAddress(ibusAgent.idoBase.address_id);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private entAddress LoadAddress(long address_id)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (address_id > 0)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentAddress = lInternalServiceLogic.OpenAddress(address_id);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadAgentWithChildsByRefNo()
        {
            try
            {
                if (ibusAgent?.idoBase?.agent_no != null)
                {

                    cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(
                               new string[] { "AGENT_NO" }, new string[] { "=" },
                               new object[] { ibusAgent.idoBase.agent_no }).FirstOrDefault();

                    if (lcdoAgent != null)
                    {
                        ibusAgent.idoBase = lcdoAgent;
                        LoadAllAgentChilds();
                        CalculateDocumentExpiryDays();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveAgentStatus(string status_value)
        {
            try
            {
                if (ibusAgent != null && ibusAgent.idoBase != null && ibusAgent.idoBase.agent_id > 0)
                {
                    CheckIfUserCanChangeStatus();
                    if (ibusAgent.errorMsgList == null || ibusAgent.errorMsgList.Count == 0)
                    {
                        Open();
                        ibusAgent.idoBase.status_value = status_value;
                        Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfUserCanChangeStatus()
        {
            try
            {
                if (ibusAgent.errorMsgList == null)
                {
                    ibusAgent.errorMsgList = new List<uMessage>();
                }
                if (ibusAgent.userInfo != null && !string.IsNullOrWhiteSpace(ibusAgent.userInfo.userLoginID))
                {
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusAgent.userInfo.userLoginID);
                    if (lentAdmGroupList == null || lentAdmGroupList.IlstentGroup == null || !lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == MasterConstants.GroupName.senior_immigration_officer_group_name))
                    {
                        ibusAgent.errorMsgList.Add(new uMessage { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2525) });
                    }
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
