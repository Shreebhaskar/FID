using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using ITGAdminServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployerRegistrationAssignedOfficerHistory : blBase
    {
        public blEmployerRegistrationAssignedOfficerHistory(busEmployerRegistrationAssignedOfficerHistory abusEmployerRegistrationAssignedOfficerHistory) : base(abusEmployerRegistrationAssignedOfficerHistory)
        {
            ibusEmployerRegistrationAssignedOfficerHistory = abusEmployerRegistrationAssignedOfficerHistory;
            iDLBase = new dlBase(abusEmployerRegistrationAssignedOfficerHistory.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationAssignedOfficerHistory ibusEmployerRegistrationAssignedOfficerHistory { get; private set; }

        public entEmployerRegistrationAssignedOfficerHistoryList GetAllEmployerRegistrationAssignOfficerHistory()
        {
            try
            {
                entEmployerRegistrationAssignedOfficerHistoryList lentPlanAssignedOfficerHistoryList = new entEmployerRegistrationAssignedOfficerHistoryList();
                List<busEmployerRegistrationAssignedOfficerHistory> lstbusPlanAssignedOfficerHistory = new List<busEmployerRegistrationAssignedOfficerHistory>();
                if (ibusEmployerRegistrationAssignedOfficerHistory != null && ibusEmployerRegistrationAssignedOfficerHistory.idoBase != null &&
                    ibusEmployerRegistrationAssignedOfficerHistory.idoBase.employer_registration_id > 0)
                {

                    lstbusPlanAssignedOfficerHistory = dlBase.Select<busEmployerRegistrationAssignedOfficerHistory>(
                                new string[] { "EMPLOYER_REGISTRATION_ID" }, new string[] { "=" },
                                new object[] { ibusEmployerRegistrationAssignedOfficerHistory.idoBase.employer_registration_id }).OrderByDescending(x => x.idoBase.created_date).ToList();

                    if (lstbusPlanAssignedOfficerHistory != null && lstbusPlanAssignedOfficerHistory.Count > 0)
                    {
                        foreach (busEmployerRegistrationAssignedOfficerHistory AssignedOfficerHistory in lstbusPlanAssignedOfficerHistory)
                        {
                            dlBase ldlBase = new dlBase(AssignedOfficerHistory.idoBase);
                            AssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_by);
                            AssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_to);

                           if(string.IsNullOrWhiteSpace(AssignedOfficerHistory.idoBase.assigned_by_full_name))
                                AssignedOfficerHistory.idoBase.assigned_by_full_name = AssignedOfficerHistory.idoBase.assigned_by;

                            ldlBase.UpdateConfigValueDescription();
                            lentPlanAssignedOfficerHistoryList.PlstentEmployerRegistrationAssignedOfficerHistory.Add(AssignedOfficerHistory.GetProto());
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
                //ibuslEmployerRegistrationAssignOfficerHistory.idoBase.application_status_id = MemberConstants.Member.ApplicationStatus.Status_Id;
                //ibuslEmployerRegistrationAssignOfficerHistory.idoBase.branch_id= MemberConstants.Member.Company_Branch_Id;
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
                lbusEmployerRegistration.idoBase.employer_registration_id = ibusEmployerRegistrationAssignedOfficerHistory.idoBase.employer_registration_id;
                blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                lblEmployerRegistration.Open();
                entUserList lentUserList = AdminWrapper.
                    GetUserListByConfiguredGroup(
                    EmployerRegistrationConstants.ApplicationStatus.Status_Id,
                    lbusEmployerRegistration.idoBase.status_value,
                    EmployerRegistrationConstants.ApplicationGroups.EmployerRegistrationGroup
                    );
                //if (ibuslEmployerRegistrationAssignOfficerHistory.ilstentUserList == null)
                ibusEmployerRegistrationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusEmployerRegistrationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
                //    entUserList lentUserList = new entUserList();
                //    entUserList llentUserList = new entUserList();

                //    lentUserList = AdminUtility.AdminWrapper.GetAllUsers();
                //    return lentUserList;
                return ibusEmployerRegistrationAssignedOfficerHistory.ilstentUserList;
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
