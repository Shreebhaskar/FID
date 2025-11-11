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
    public class blInstitutionRegistrationAssignedOfficerHistory : blBase
    {
        public blInstitutionRegistrationAssignedOfficerHistory(busInstitutionRegistrationAssignedOfficerHistory abusInstitutionRegistrationAssignedOfficerHistory) : base(abusInstitutionRegistrationAssignedOfficerHistory)
        {
            ibusInstitutionRegistrationAssignedOfficerHistory = abusInstitutionRegistrationAssignedOfficerHistory;
            iDLBase = new dlBase(abusInstitutionRegistrationAssignedOfficerHistory.idoBase);
        }
        public override busBase BeforeSave()
        {
         
            
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        [DataMember]
        public busInstitutionRegistrationAssignedOfficerHistory ibusInstitutionRegistrationAssignedOfficerHistory { get; private set; }

        public entInstitutionRegistrationAssignedOfficerHistoryList GetAllInstitutionRegistrationAssignOfficerHistory()
        {
            try
            {
                entInstitutionRegistrationAssignedOfficerHistoryList lentPlanAssignedOfficerHistoryList = new entInstitutionRegistrationAssignedOfficerHistoryList();
                List<busInstitutionRegistrationAssignedOfficerHistory> lstbusPlanAssignedOfficerHistory = new List<busInstitutionRegistrationAssignedOfficerHistory>();
                if (ibusInstitutionRegistrationAssignedOfficerHistory != null && ibusInstitutionRegistrationAssignedOfficerHistory.idoBase != null &&
                    ibusInstitutionRegistrationAssignedOfficerHistory.idoBase.institution_registration_id > 0)
                {

                    lstbusPlanAssignedOfficerHistory = dlBase.Select<busInstitutionRegistrationAssignedOfficerHistory>(
                                new string[] { "INSTITUTION_REGISTRATION_ID" }, new string[] { "=" },
                                new object[] { ibusInstitutionRegistrationAssignedOfficerHistory.idoBase.institution_registration_id }).OrderByDescending(x => x.idoBase.created_date).ToList();

                    if (lstbusPlanAssignedOfficerHistory != null && lstbusPlanAssignedOfficerHistory.Count > 0)
                    {
                        foreach (busInstitutionRegistrationAssignedOfficerHistory AssignedOfficerHistory in lstbusPlanAssignedOfficerHistory)
                        {
                            dlBase ldlBase = new dlBase(AssignedOfficerHistory.idoBase);
                            AssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_by);
                            AssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_to);
                            ldlBase.UpdateConfigValueDescription();
                            lentPlanAssignedOfficerHistoryList.PlstentInstitutionRegistrationAssignedOfficerHistory.Add(AssignedOfficerHistory.GetProto());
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
                //ibuslInstitutionRegistrationAssignOfficerHistory.idoBase.application_status_id = MemberConstants.Member.ApplicationStatus.Status_Id;
                //ibuslInstitutionRegistrationAssignOfficerHistory.idoBase.branch_id= MemberConstants.Member.Company_Branch_Id;
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
                lbusInstitutionRegistration.idoBase.institution_registration_id = ibusInstitutionRegistrationAssignedOfficerHistory.idoBase.institution_registration_id;
                blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                lblInstitutionRegistration.Open();
                entUserList lentUserList = AdminWrapper.
                    GetUserListByConfiguredGroup(
                    InstitutionRegistrationConstants.ApplicationStatus.Status_Id,
                    lbusInstitutionRegistration.idoBase.status_value,
                    InstitutionRegistrationConstants.ApplicationGroups.InstitutionRegistrationGroup
                    );
                //if (ibuslInstitutionRegistrationAssignOfficerHistory.ilstentUserList == null)
                ibusInstitutionRegistrationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusInstitutionRegistrationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
                //    entUserList lentUserList = new entUserList();
                //    entUserList llentUserList = new entUserList();

                //    lentUserList = AdminUtility.AdminWrapper.GetAllUsers();
                //    return lentUserList;
                return ibusInstitutionRegistrationAssignedOfficerHistory.ilstentUserList;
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
