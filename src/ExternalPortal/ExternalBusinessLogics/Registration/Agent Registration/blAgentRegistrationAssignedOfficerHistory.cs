using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using ExternalEntity;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentRegistrationAssignedOfficerHistory : blBase
    {
        public blAgentRegistrationAssignedOfficerHistory(busAgentRegistrationAssignedOfficerHistory abusAgentRegistrationAssignedOfficerHistory) : base(abusAgentRegistrationAssignedOfficerHistory)
        {
            ibusAgentRegistrationAssignedOfficerHistory = abusAgentRegistrationAssignedOfficerHistory;
            iDLBase = new dlBase(abusAgentRegistrationAssignedOfficerHistory.idoBase);
        }
        public override busBase BeforeSave()
        {
         
            
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        [DataMember]
        public busAgentRegistrationAssignedOfficerHistory ibusAgentRegistrationAssignedOfficerHistory { get; private set; }

        public entAgentRegistrationAssignedOfficerHistoryList GetAllAgentRegistrationAssignOfficerHistory()
        {
            try
            {
                entAgentRegistrationAssignedOfficerHistoryList lentPlanAssignedOfficerHistoryList = new entAgentRegistrationAssignedOfficerHistoryList();
                List<busAgentRegistrationAssignedOfficerHistory> lstbusPlanAssignedOfficerHistory = new List<busAgentRegistrationAssignedOfficerHistory>();
                if (ibusAgentRegistrationAssignedOfficerHistory != null && ibusAgentRegistrationAssignedOfficerHistory.idoBase != null &&
                    ibusAgentRegistrationAssignedOfficerHistory.idoBase.agent_registration_id > 0)
                {

                    lstbusPlanAssignedOfficerHistory = dlBase.Select<busAgentRegistrationAssignedOfficerHistory>(
                                new string[] { "AGENT_REGISTRATION_ID" }, new string[] { "=" },
                                new object[] { ibusAgentRegistrationAssignedOfficerHistory.idoBase.agent_registration_id }).OrderByDescending(x => x.idoBase.created_date).ToList();

                    if (lstbusPlanAssignedOfficerHistory != null && lstbusPlanAssignedOfficerHistory.Count > 0)
                    {
                        foreach (busAgentRegistrationAssignedOfficerHistory AssignedOfficerHistory in lstbusPlanAssignedOfficerHistory)
                        {
                            dlBase ldlBase = new dlBase(AssignedOfficerHistory.idoBase);
                            AssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_by);
                            AssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_to);
                            ldlBase.UpdateConfigValueDescription();
                            lentPlanAssignedOfficerHistoryList.PlstentAgentRegistrationAssignedOfficerHistory.Add(AssignedOfficerHistory.GetProto());
                        }
                    }
                }

                return lentPlanAssignedOfficerHistoryList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entUserList LoadUserListBasedonStatusFlowandGroup()
        {
            try
            {
                //ibuslAgentRegistrationAssignOfficerHistory.idoBase.application_status_id = MemberConstants.Member.ApplicationStatus.Status_Id;
                //ibuslAgentRegistrationAssignOfficerHistory.idoBase.branch_id= MemberConstants.Member.Company_Branch_Id;
                busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
                lbusAgentRegistration.idoBase.agent_registration_id = ibusAgentRegistrationAssignedOfficerHistory.idoBase.agent_registration_id;
                blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                lblAgentRegistration.Open();
                entUserList lentUserList = AdminWrapper.
                    GetUserListByConfiguredGroup(
                    AgentRegistrationConstants.ApplicationStatus.Status_Id,
                    lbusAgentRegistration.idoBase.status_value,
                    AgentRegistrationConstants.ApplicationGroups.AgentRegistrationGroup
                    );
                //if (ibuslAgentRegistrationAssignOfficerHistory.ilstentUserList == null)
                ibusAgentRegistrationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusAgentRegistrationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
                //    entUserList lentUserList = new entUserList();
                //    entUserList llentUserList = new entUserList();

                //    lentUserList = AdminUtility.AdminWrapper.GetAllUsers();
                //    return lentUserList;
                return ibusAgentRegistrationAssignedOfficerHistory.ilstentUserList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveAssignedOfficerHistory()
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
    }
}
