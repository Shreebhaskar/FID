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
    public class blEmbassyRegistrationAssignedOfficerHistory : blBase
    {
        public blEmbassyRegistrationAssignedOfficerHistory(busEmbassyRegistrationAssignedOfficerHistory abusEmbassyRegistrationAssignedOfficerHistory) : base(abusEmbassyRegistrationAssignedOfficerHistory)
        {
            ibusEmbassyRegistrationAssignedOfficerHistory = abusEmbassyRegistrationAssignedOfficerHistory;
            iDLBase = new dlBase(abusEmbassyRegistrationAssignedOfficerHistory.idoBase);
        }
        public override busBase BeforeSave()
        {
         
            
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        [DataMember]
        public busEmbassyRegistrationAssignedOfficerHistory ibusEmbassyRegistrationAssignedOfficerHistory { get; private set; }

        public entEmbassyRegistrationAssignedOfficerHistoryList GetAllEmbassyRegistrationAssignOfficerHistory()
        {
            try
            {
                entEmbassyRegistrationAssignedOfficerHistoryList lentPlanAssignedOfficerHistoryList = new entEmbassyRegistrationAssignedOfficerHistoryList();
                List<busEmbassyRegistrationAssignedOfficerHistory> lstbusPlanAssignedOfficerHistory = new List<busEmbassyRegistrationAssignedOfficerHistory>();
                if (ibusEmbassyRegistrationAssignedOfficerHistory != null && ibusEmbassyRegistrationAssignedOfficerHistory.idoBase != null &&
                    ibusEmbassyRegistrationAssignedOfficerHistory.idoBase.embassy_registration_id > 0)
                {

                    lstbusPlanAssignedOfficerHistory = dlBase.Select<busEmbassyRegistrationAssignedOfficerHistory>(
                                new string[] { "AGENT_REGISTRATION_ID" }, new string[] { "=" },
                                new object[] { ibusEmbassyRegistrationAssignedOfficerHistory.idoBase.embassy_registration_id }).OrderByDescending(x => x.idoBase.created_date).ToList();

                    if (lstbusPlanAssignedOfficerHistory != null && lstbusPlanAssignedOfficerHistory.Count > 0)
                    {
                        foreach (busEmbassyRegistrationAssignedOfficerHistory AssignedOfficerHistory in lstbusPlanAssignedOfficerHistory)
                        {
                            dlBase ldlBase = new dlBase(AssignedOfficerHistory.idoBase);
                            AssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_by);
                            AssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_to);
                            ldlBase.UpdateConfigValueDescription();
                            lentPlanAssignedOfficerHistoryList.PlstentEmbassyRegistrationAssignedOfficerHistory.Add(AssignedOfficerHistory.GetProto());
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
                //ibuslEmbassyRegistrationAssignOfficerHistory.idoBase.application_status_id = MemberConstants.Member.ApplicationStatus.Status_Id;
                //ibuslEmbassyRegistrationAssignOfficerHistory.idoBase.branch_id= MemberConstants.Member.Company_Branch_Id;
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
                lbusEmbassyRegistration.idoBase.embassy_registration_id = ibusEmbassyRegistrationAssignedOfficerHistory.idoBase.embassy_registration_id;
                blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                lblEmbassyRegistration.Open();
                entUserList lentUserList = AdminWrapper.
                    GetUserListByConfiguredGroup(
                    EmbassyRegistrationConstants.ApplicationStatus.Status_Id,
                    lbusEmbassyRegistration.idoBase.status_value,
                    EmbassyRegistrationConstants.ApplicationGroups.EmbassyRegistrationGroup
                    );
                //if (ibuslEmbassyRegistrationAssignOfficerHistory.ilstentUserList == null)
                ibusEmbassyRegistrationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusEmbassyRegistrationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
                //    entUserList lentUserList = new entUserList();
                //    entUserList llentUserList = new entUserList();

                //    lentUserList = AdminUtility.AdminWrapper.GetAllUsers();
                //    return lentUserList;
                return ibusEmbassyRegistrationAssignedOfficerHistory.ilstentUserList;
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
