using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using DocumentFormat.OpenXml.Bibliography;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using ITGAdminServiceContract;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationAssignedOfficerHistory : blBase
    {
        public blPermitApplicationAssignedOfficerHistory(busPermitApplicationAssignedOfficerHistory abusPermitApplicationAssignedOfficerHistory) : base(abusPermitApplicationAssignedOfficerHistory)
        {
            ibusPermitApplicationAssignedOfficerHistory = abusPermitApplicationAssignedOfficerHistory;
            iDLBase = new dlBase(abusPermitApplicationAssignedOfficerHistory.idoBase);
        }

        [DataMember]
        public busPermitApplicationAssignedOfficerHistory ibusPermitApplicationAssignedOfficerHistory { get; private set; }

        public busPermitApplicationAssignedOfficerHistory CheckWhetherLoggedinUserisHigherOfficer()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                string lTeam = GetTeamForPermitApplication(lbusPermitApplication);
                string lBranch = GetBranchForPermitApplication(lbusPermitApplication);
                string lDepartment = GetDepartmentForPermitApplication(lbusPermitApplication);
                entUserList lentUserList = new entUserList();
                if (lbusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                {
                    if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category 
                        //&& /*(lbusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || lbusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value || lbusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value)*/
                        )
                    {
                        lentUserList = AdminWrapper.LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                       PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                       lbusPermitApplication.idoBase.recommendation_value,
                       PermitApplicationConstants.RecommendationGroups.investor_application_group_config_metadata_name);
                    }
                    else
                    {
                        lentUserList = AdminWrapper.LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                       PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                       lbusPermitApplication.idoBase.recommendation_value,
                       PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name);
                    }
                }
                else
                {
                    // New changes

                    if( lbusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value)
                    {
                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name_for_jr, lBranch, lTeam, lDepartment
                        );
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                        );
                    }

                    
                }
                SetIsHigherOfficerForCurrentStatus(lbusPermitApplication, lBranch, lDepartment, lTeam);
                ibusPermitApplicationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusPermitApplicationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ibusPermitApplicationAssignedOfficerHistory;
        }

        private string GetDepartmentForPermitApplication(busPermitApplication lbusPermitApplication)
        {
            string lDepartment = string.Empty;
            try
            {
                
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lDepartment;
        }

        private string GetBranchForPermitApplication(busPermitApplication lbusPermitApplication)
        {
            string lBranch = string.Empty;
            try
            {

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lBranch;
        }

        private string GetTeamForPermitApplication(busPermitApplication lbusPermitApplication)
        {
            string lTeam = string.Empty;
            try
            {

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lTeam;
        }

        private void SetIsHigherOfficerForCurrentStatus(busPermitApplication abusPermitApplication, string aBranch, string aDepartment, string aTeam)
        {
            try
            {
                ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.NoConst;
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0 && ibusPermitApplicationAssignedOfficerHistory.userInfo != null)
                {
                    string current_group_name = string.Empty ;
                    string higher_officer_group_name = string.Empty ;
                    if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.status_flow_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                    }
                    else
                    {
                        if (abusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                        {
                            if (abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category
                                /*&& (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)*/)
                            {
                                current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.investor_status_flow_metadata_name);
                            }
                            else
                            {
                                current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.status_flow_metadata_name);
                            }
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                        }
                        else
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.appeal_status_flow_metadata_name);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                        }
                    }
                    entAdmGroupList lentAdmGroupList  = AdminWrapper.GetListOfGroupByUserLoginId(ibusPermitApplicationAssignedOfficerHistory.userInfo.userLoginID);
                    if (lentAdmGroupList != null && lentAdmGroupList.IlstentGroup != null && lentAdmGroupList.IlstentGroup.Count > 0 && lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == higher_officer_group_name))
                    {
                        ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.YesConst;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entUserList LoadUserListBasedonStatusFlowandGroup()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                entUserList lentUserList = new entUserList();
                if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.work_permit_category)
                {
                    lentUserList = AdminWrapper.
                        GetUserListByConfiguredGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name
                        );
                }
                else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category)
                {
                    lentUserList = AdminWrapper.
                        GetUserListByConfiguredGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name
                        );
                }
                ibusPermitApplicationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList != null && lentUserList.IlstUser != null && lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusPermitApplicationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ibusPermitApplicationAssignedOfficerHistory.ilstentUserList;
        }

        public void SavePermitApplicationAssignedOfficerHistory()
        {
            try
            {
                if (ibusPermitApplicationAssignedOfficerHistory != null && ibusPermitApplicationAssignedOfficerHistory.idoBase != null)
                {
                    Save();
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public busPermitApplicationAssignedOfficerHistory CheckWhetherLoggedinUserisHigherOfficerVisitorsVisa()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                string lTeam = GetTeamForPermitApplication(lbusPermitApplication);
                string lBranch = GetBranchForPermitApplication(lbusPermitApplication);
                string lDepartment = GetDepartmentForPermitApplication(lbusPermitApplication);
                entUserList lentUserList = new entUserList();
                if (lbusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                {
                    if(lbusPermitApplication.idoBase.recommendation_value == "VERIF" || lbusPermitApplication.idoBase.recommendation_value == "RAFVR")
                    {
                        if (lbusPermitApplication.idoBase.application_type_value == "NEW")
                        {
                            lentUserList = AdminWrapper.
                            LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                            PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                            lbusPermitApplication.idoBase.recommendation_value,
                            PermitApplicationConstants.RecommendationGroups.permit_visa_Verfication1_group_config_metadata_name, lBranch, lTeam, lDepartment
                            );
                        }
                        else
                        {
                            lentUserList = AdminWrapper.
                                LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                                PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                                lbusPermitApplication.idoBase.recommendation_value,
                                PermitApplicationConstants.RecommendationGroups.permit_visa_Verfication3_group_config_metadata_name, lBranch, lTeam, lDepartment
                                );
                        }
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                                LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                                PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                                lbusPermitApplication.idoBase.recommendation_value,
                                PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                                );
                    }
                    
                }
                else
                {
                    // New changes

                    if (lbusPermitApplication.idoBase.recommendation_value == "VERIF")
                    {
                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name_for_jr, lBranch, lTeam, lDepartment
                        );
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                        );
                    }
                }

                SetIsHigherOfficerForCurrentStatusVisitorsVisa(lbusPermitApplication, lBranch, lDepartment, lTeam);
                ibusPermitApplicationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusPermitApplicationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ibusPermitApplicationAssignedOfficerHistory;
        }

        private void SetIsHigherOfficerForCurrentStatusVisitorsVisa(busPermitApplication abusPermitApplication, string aBranch, string aDepartment, string aTeam)
        {
            try
            {
                ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.NoConst;
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0 && ibusPermitApplicationAssignedOfficerHistory.userInfo != null)
                {
                    string current_group_name = string.Empty;
                    string higher_officer_group_name = string.Empty;

                    if (abusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                    {
                        if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.status_flow_metadata_name);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                        }
                        else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)
                        {
                            if (abusPermitApplication.idoBase.application_type_value == "NEW")
                            {
                                current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.permit_visa_Verfication1_group_config_metadata_name);
                                higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Visitors_visa_permit_group_config_const, current_group_name);
                            }
                            else
                            {
                                current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.permit_visa_Verfication3_group_config_metadata_name);
                                higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Visitors_visa_permit_group_config_const, current_group_name);
                            }
                        }
                    }
                    else 
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.appeal_status_flow_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                    }
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusPermitApplicationAssignedOfficerHistory.userInfo.userLoginID);

                    string[] higher_officer_group_nameList = higher_officer_group_name.Split(',');
                    foreach (string higher_officer in higher_officer_group_nameList)
                    {
                        if (lentAdmGroupList != null && lentAdmGroupList.IlstentGroup != null && lentAdmGroupList.IlstentGroup.Count > 0 && lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == higher_officer))
                        {
                            ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.YesConst;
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


        public busPermitApplicationAssignedOfficerHistory CheckWhetherLoggedinUserisHigherOfficerstudyPermit()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                string lTeam = GetTeamForPermitApplication(lbusPermitApplication);
                string lBranch = GetBranchForPermitApplication(lbusPermitApplication);
                string lDepartment = GetDepartmentForPermitApplication(lbusPermitApplication);
                entUserList lentUserList = new entUserList();
                if (lbusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                {
                    if (lbusPermitApplication.idoBase.recommendation_value == "VERIF")
                    {

                            lentUserList = AdminWrapper.
                            LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                            PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                            lbusPermitApplication.idoBase.recommendation_value,
                            PermitApplicationConstants.RecommendationGroups.study_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                            );
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                                LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                                PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                                lbusPermitApplication.idoBase.recommendation_value,
                                PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                                );
                    }

                }
                else
                {
                    //lentUserList = AdminWrapper.
                    //        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                    //        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                    //        lbusPermitApplication.idoBase.recommendation_value,
                    //        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                    //        );

                    // New changes

                    if (lbusPermitApplication.idoBase.recommendation_value == "VERIF")
                    {
                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name_for_jr, lBranch, lTeam, lDepartment
                        );
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                        );
                    }
                }

                SetIsHigherOfficerForCurrentStatusStudyPermit(lbusPermitApplication, lBranch, lDepartment, lTeam);
                ibusPermitApplicationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusPermitApplicationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ibusPermitApplicationAssignedOfficerHistory;
        }

        private void SetIsHigherOfficerForCurrentStatusStudyPermit(busPermitApplication abusPermitApplication, string aBranch, string aDepartment, string aTeam)
        {
            try
            {
                ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.NoConst;
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0 && ibusPermitApplicationAssignedOfficerHistory.userInfo != null)
                {
                    string current_group_name = string.Empty;
                    string higher_officer_group_name = string.Empty;
                    if (abusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                    {
                        if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.status_flow_metadata_name);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                        }
                        else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.study_application_group_config_metadata_name);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Study_permit_group_config_const, current_group_name);
                        }
                    }
                    else if (abusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.appeal_application_category)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.appeal_status_flow_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                    }
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusPermitApplicationAssignedOfficerHistory.userInfo.userLoginID);

                    string[] higher_officer_group_nameList = higher_officer_group_name.Split(',');
                    foreach (string higher_officer in higher_officer_group_nameList)
                    {
                        if (lentAdmGroupList != null && lentAdmGroupList.IlstentGroup != null && lentAdmGroupList.IlstentGroup.Count > 0 && lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == higher_officer))
                        {
                            ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.YesConst;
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

        private void SetIsHigherOfficerForCurrentStatusCitizenship(busPermitApplication abusPermitApplication, string aBranch, string aDepartment, string aTeam)
        {
            try
            {
                ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.NoConst;
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0 && ibusPermitApplicationAssignedOfficerHistory.userInfo != null)
                {
                    string current_group_name = string.Empty;
                    string higher_officer_group_name = string.Empty;
                    if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.status_flow_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                    }
                    else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)
                    {
                        if (abusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.ReissueofFijiCitizenshipCertificate)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.ReissuanceofCitizenshipProcessingstatusflow);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                        }
                        else if (abusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.RenunciationofCitizenshipofFiji)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.RenunciationofCitizenshipProcessingstatusflow);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                        }
                        else if (abusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Naturalization)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.CitizenshipNaturalizationProcessingOfficerstatusflow);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                        }
                        else if (abusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.FormerCitizen)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.FormerCitizenshipProcessingOfficerstatusflow);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                        }
                        else if (abusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.SpouseofaFijiCitizen)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.SpouseofaFijiCitizenProcessingOfficerstatusflow);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                        }
                        else
                        {
                            //if (abusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "BELEG")
                            //{
                                current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.CitizenshipApplicationProcessingOfficerBelow18statusflow);
                                higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                            //}
                            //else if (abusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                            //{
                               // current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.CitizenshipApplicationProcessingOfficerAbove18statusflow);
                               // higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                           // }


                        }
                    }
                    else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.senior_officer_review_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_senior_officer_review_recommendation_value)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.CitizenshipProcessingstatusflow);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                    }
                    else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.manager_review_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.CitizenshipProcessingstatusflow);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                    }
                    else 
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Citizenship_group_config_const, current_group_name);
                    }

                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusPermitApplicationAssignedOfficerHistory.userInfo.userLoginID);

                    string[] higher_officer_group_nameList = higher_officer_group_name.Split(',');
                    foreach (string higher_officer in higher_officer_group_nameList)
                    {
                        if (lentAdmGroupList != null && lentAdmGroupList.IlstentGroup != null && lentAdmGroupList.IlstentGroup.Count > 0 && lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == higher_officer))
                        {
                            ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.YesConst;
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
        public busPermitApplicationAssignedOfficerHistory CheckWhetherLoggedinUserisHigherOfficerResidentPermit()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                string lTeam = GetTeamForPermitApplication(lbusPermitApplication);
                string lBranch = GetBranchForPermitApplication(lbusPermitApplication);
                string lDepartment = GetDepartmentForPermitApplication(lbusPermitApplication);
                entUserList lentUserList = new entUserList();
                if (lbusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                {
                    if (lbusPermitApplication.idoBase.recommendation_value == "VERIF")
                    {

                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.resident_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                        );
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                                LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                                PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                                lbusPermitApplication.idoBase.recommendation_value,
                                PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                                );
                    }

                }
                else
                {
                    //lentUserList = AdminWrapper.
                    //           LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                    //           PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                    //           lbusPermitApplication.idoBase.recommendation_value,
                    //           PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                    //           );


                    // New changes

                    if (lbusPermitApplication.idoBase.recommendation_value == "VERIF")
                    {
                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name_for_jr, lBranch, lTeam, lDepartment
                        );
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.permit_appeal_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                        );
                    }
                }


                SetIsHigherOfficerForCurrentStatusResidentPermit(lbusPermitApplication, lBranch, lDepartment, lTeam);
                ibusPermitApplicationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusPermitApplicationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ibusPermitApplicationAssignedOfficerHistory;
        }
        private void SetIsHigherOfficerForCurrentStatusResidentPermit(busPermitApplication abusPermitApplication, string aBranch, string aDepartment, string aTeam)
        {
            try
            {
                ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.NoConst;
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0 && ibusPermitApplicationAssignedOfficerHistory.userInfo != null)
                {
                    string current_group_name = string.Empty;
                    string higher_officer_group_name = string.Empty;

                    if (abusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                    {
                        if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.status_flow_metadata_name);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                        }
                        else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value)
                        {
                            current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.resident_application_group_config_metadata_name);
                            higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.Resident_permit_group_config_const, current_group_name);
                        }
                    }
                    else if (abusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.appeal_application_category)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.appeal_status_flow_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                    }
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusPermitApplicationAssignedOfficerHistory.userInfo.userLoginID);

                    string[] higher_officer_group_nameList = higher_officer_group_name.Split(',');
                    foreach (string higher_officer in higher_officer_group_nameList)
                    {
                        if (lentAdmGroupList != null && lentAdmGroupList.IlstentGroup != null && lentAdmGroupList.IlstentGroup.Count > 0 && lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == higher_officer))
                        {
                            ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.YesConst;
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

        public busPermitApplicationAssignedOfficerHistory CheckWhetherLoggedinUserisHigherOfficerCitizenship()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                string lTeam = GetTeamForPermitApplication(lbusPermitApplication);
                string lBranch = GetBranchForPermitApplication(lbusPermitApplication);
                string lDepartment = GetDepartmentForPermitApplication(lbusPermitApplication);
                entUserList lentUserList = new entUserList();

                if (lbusPermitApplication.idoBase.recommendation_value == "VERIF" || lbusPermitApplication.idoBase.recommendation_value == "RAFVR")
                {
                    //if(lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.ReissueofFijiCitizenshipCertificate)
                    //{
                    entUserList lentUserListTt = new entUserList();
                    lentUserListTt = AdminWrapper.
                       LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                       PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                       lbusPermitApplication.idoBase.recommendation_value,
                       PermitApplicationConstants.RecommendationGroups.ReissuanceofCitizenshipProcessingstatusflow, lBranch, lTeam, lDepartment
                       );
                    if (lentUserListTt != null && lentUserListTt.IlstUser.Count > 0)
                    {
                        lentUserList.IlstUser.Add(lentUserListTt.IlstUser);
                    }
                    //}
                    //else if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.RenunciationofCitizenshipofFiji)
                    //{

                    entUserList lentUserListTt1 = new entUserList();
                    lentUserListTt1 = AdminWrapper.
                       LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                       PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                       lbusPermitApplication.idoBase.recommendation_value,
                       PermitApplicationConstants.RecommendationGroups.RenunciationofCitizenshipProcessingstatusflow, lBranch, lTeam, lDepartment
                       );
                    if (lentUserListTt1 != null && lentUserListTt1.IlstUser.Count > 0)
                    {
                        lentUserList.IlstUser.Add(lentUserListTt1.IlstUser);
                    }
                    //}
                    //else if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Naturalization)
                    //{
                    entUserList lentUserListTt2 = new entUserList();
                    lentUserListTt2 = AdminWrapper.
                       LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                       PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                       lbusPermitApplication.idoBase.recommendation_value,
                       PermitApplicationConstants.RecommendationGroups.CitizenshipNaturalizationProcessingOfficerstatusflow, lBranch, lTeam, lDepartment
                       );
                    if (lentUserListTt2 != null && lentUserListTt2.IlstUser.Count > 0)
                    {
                        lentUserList.IlstUser.Add(lentUserListTt2.IlstUser);
                    }
                    //}
                    //else if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.FormerCitizen)
                    //{
                    entUserList lentUserListTt3 = new entUserList();
                    lentUserListTt3 = AdminWrapper.
                       LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                       PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                       lbusPermitApplication.idoBase.recommendation_value,
                       PermitApplicationConstants.RecommendationGroups.FormerCitizenshipProcessingOfficerstatusflow, lBranch, lTeam, lDepartment
                       );
                    if (lentUserListTt3 != null && lentUserListTt3.IlstUser.Count > 0)
                    {
                        lentUserList.IlstUser.Add(lentUserListTt3.IlstUser);
                    }
                    //}
                    //else if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.SpouseofaFijiCitizen)
                    //{
                    entUserList lentUserListTt4 = new entUserList();
                    lentUserListTt4 = AdminWrapper.
                       LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                       PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                       lbusPermitApplication.idoBase.recommendation_value,
                       PermitApplicationConstants.RecommendationGroups.SpouseofaFijiCitizenProcessingOfficerstatusflow, lBranch, lTeam, lDepartment
                       );
                    if (lentUserListTt4 != null && lentUserListTt4.IlstUser.Count > 0)
                    {
                        lentUserList.IlstUser.Add(lentUserListTt4.IlstUser);
                    }
                    //}
                    //else
                    //{
                    //lbusPermitApplication.ibusCitizenshipApplication = dlBase.Select<busCitizenshipApplication>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.permit_application_id }).FirstOrDefault();

                    //if(lbusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "BELEG")
                    //{
                    entUserList lentUserListTt5 = new entUserList();
                    lentUserListTt5 = AdminWrapper.
                          LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                          PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                          lbusPermitApplication.idoBase.recommendation_value,
                          PermitApplicationConstants.RecommendationGroups.CitizenshipApplicationProcessingOfficerBelow18statusflow, lBranch, lTeam, lDepartment
                          );
                    if (lentUserListTt5 != null && lentUserListTt5.IlstUser.Count > 0)
                    {
                        lentUserList.IlstUser.Add(lentUserListTt5.IlstUser);
                    }
                    //}
                    //else if (lbusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                    //{
                    entUserList lentUserListTt6 = new entUserList();
                    lentUserListTt6 = AdminWrapper.
                          LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                          PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                          lbusPermitApplication.idoBase.recommendation_value,
                          PermitApplicationConstants.RecommendationGroups.CitizenshipApplicationProcessingOfficerAbove18statusflow, lBranch, lTeam, lDepartment
                          );
                    if (lentUserListTt6 != null && lentUserListTt6.IlstUser.Count > 0)
                    {
                        lentUserList.IlstUser.Add(lentUserListTt6.IlstUser);
                    }
                    // }


                    // }   
                }
                else if (lbusPermitApplication.idoBase.recommendation_value == "SEORE" || lbusPermitApplication.idoBase.recommendation_value == "RESOR")
                {

                    lentUserList = AdminWrapper.
                  LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                  PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                  lbusPermitApplication.idoBase.recommendation_value,
                  PermitApplicationConstants.RecommendationGroups.CitizenshipProcessingstatusflow, lBranch, lTeam, lDepartment
                  );
                }
                else if (lbusPermitApplication.idoBase.recommendation_value == "MANRE" || lbusPermitApplication.idoBase.recommendation_value == "RAFMR")
                {

                    lentUserList = AdminWrapper.
                  LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                  PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                  lbusPermitApplication.idoBase.recommendation_value,
                  PermitApplicationConstants.RecommendationGroups.CitizenshipProcessingstatusflow, lBranch, lTeam, lDepartment
                  );
                }
                else
                {
                    lentUserList = AdminWrapper.
                     LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                     PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                     lbusPermitApplication.idoBase.recommendation_value,
                     PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                     );
                }

                SetIsHigherOfficerForCurrentStatusCitizenship(lbusPermitApplication, lBranch, lDepartment, lTeam);
                ibusPermitApplicationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusPermitApplicationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ibusPermitApplicationAssignedOfficerHistory;
        }

        public busPermitApplicationAssignedOfficerHistory CheckWhetherLoggedinUserisHigherOfficerExemption()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                string lTeam = GetTeamForPermitApplication(lbusPermitApplication);
                string lBranch = GetBranchForPermitApplication(lbusPermitApplication);
                string lDepartment = GetDepartmentForPermitApplication(lbusPermitApplication);
                entUserList lentUserList = new entUserList();
                if (lbusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                {
                    if (lbusPermitApplication.idoBase.recommendation_value == "VERIF" || lbusPermitApplication.idoBase.recommendation_value == "RAFVR")
                    {

                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.exemption_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                        );
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                                LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                                PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                                lbusPermitApplication.idoBase.recommendation_value,
                                PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                                );
                    }

                }
                else
                {
                    lentUserList = AdminWrapper.
                            LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                            PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                            lbusPermitApplication.idoBase.recommendation_value,
                            PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                            );
                }

                SetIsHigherOfficerForCurrentStatusExemption(lbusPermitApplication, lBranch, lDepartment, lTeam);
                ibusPermitApplicationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {

                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusPermitApplicationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ibusPermitApplicationAssignedOfficerHistory;
        }
        private void SetIsHigherOfficerForCurrentStatusExemption(busPermitApplication abusPermitApplication, string aBranch, string aDepartment, string aTeam)
        {
            try
            {
                ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.NoConst;
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0 && ibusPermitApplicationAssignedOfficerHistory.userInfo != null)
                {
                    string current_group_name = string.Empty;
                    string higher_officer_group_name = string.Empty;
                    if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.status_flow_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                    }
                    else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.exemption_application_group_config_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.exemption_permit_group_config_const, current_group_name);
                    }
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusPermitApplicationAssignedOfficerHistory.userInfo.userLoginID);

                    string[] higher_officer_group_nameList = higher_officer_group_name.Split(',');
                    foreach (string higher_officer in higher_officer_group_nameList)
                    {
                        if (lentAdmGroupList != null && lentAdmGroupList.IlstentGroup != null && lentAdmGroupList.IlstentGroup.Count > 0 && lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == higher_officer))
                        {
                            ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.YesConst;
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

        public busPermitApplicationAssignedOfficerHistory CheckWhetherLoggedinUserisHigherOfficerPIUplift()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                string lTeam = GetTeamForPermitApplication(lbusPermitApplication);
                string lBranch = GetBranchForPermitApplication(lbusPermitApplication);
                string lDepartment = GetDepartmentForPermitApplication(lbusPermitApplication);
                entUserList lentUserList = new entUserList();
                if (lbusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                {
                    if (lbusPermitApplication.idoBase.recommendation_value == "VERIF" || lbusPermitApplication.idoBase.recommendation_value == "RAFVR" 
                        || lbusPermitApplication.idoBase.recommendation_value == "RAFMR" || lbusPermitApplication.idoBase.recommendation_value == "MANRE" 
                        || lbusPermitApplication.idoBase.recommendation_value == "SEORE" || lbusPermitApplication.idoBase.recommendation_value == "RESOR")
                    {

                        lentUserList = AdminWrapper.
                        LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                        PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                        lbusPermitApplication.idoBase.recommendation_value,
                        PermitApplicationConstants.RecommendationGroups.PIUpliftProcessingstatusflow, lBranch, lTeam, lDepartment
                        );
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                                LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                                PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                                lbusPermitApplication.idoBase.recommendation_value,
                                PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                                );
                    }

                }
                else
                {
                    lentUserList = AdminWrapper.
                            LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                            PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                            lbusPermitApplication.idoBase.recommendation_value,
                            PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                            );
                }

                SetIsHigherOfficerForCurrentStatusPIUplift(lbusPermitApplication, lBranch, lDepartment, lTeam);
                ibusPermitApplicationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusPermitApplicationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ibusPermitApplicationAssignedOfficerHistory;
        }

        private void SetIsHigherOfficerForCurrentStatusPIUplift(busPermitApplication abusPermitApplication, string aBranch, string aDepartment, string aTeam)
        {
            try
            {
                ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.NoConst;
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0 && ibusPermitApplicationAssignedOfficerHistory.userInfo != null)
                {
                    string current_group_name = string.Empty;
                    string higher_officer_group_name = string.Empty;
                    if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.status_flow_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                    }
                    else
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.PIUpliftProcessingstatusflow);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.PIUplift_group_config_const, current_group_name);
                    }
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusPermitApplicationAssignedOfficerHistory.userInfo.userLoginID);

                    if (!string.IsNullOrWhiteSpace(higher_officer_group_name))
                    {
                        string[] higher_officer_group_nameList = higher_officer_group_name.Split(',').Select(x => x.Trim()).ToArray();
                        foreach (string higher_officer in higher_officer_group_nameList)
                        {
                            if (lentAdmGroupList != null && lentAdmGroupList.IlstentGroup != null && lentAdmGroupList.IlstentGroup.Count > 0 && lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == higher_officer))
                            {
                                ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.YesConst;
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

        public busPermitApplicationAssignedOfficerHistory CheckWhetherLoggedinUserisHigherOfficerImmigrationSearch()
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                string lTeam = GetTeamForPermitApplication(lbusPermitApplication);
                string lBranch = GetBranchForPermitApplication(lbusPermitApplication);
                string lDepartment = GetDepartmentForPermitApplication(lbusPermitApplication);
                entUserList lentUserList = new entUserList();
                if (lbusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                {
                    if (lbusPermitApplication.idoBase.recommendation_value == "VERIF" || lbusPermitApplication.idoBase.recommendation_value == "RAFVR"
                        || lbusPermitApplication.idoBase.recommendation_value == "RAFMR" || lbusPermitApplication.idoBase.recommendation_value == "MANRE"
                        || lbusPermitApplication.idoBase.recommendation_value == "SEORE" || lbusPermitApplication.idoBase.recommendation_value == "RESOR")
                    {

                        if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Immigration_Search.PersonalTravelHistory)
                        {
                            lentUserList = AdminWrapper.
                           LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                           PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                           lbusPermitApplication.idoBase.recommendation_value,
                           PermitApplicationConstants.RecommendationGroups.PersonalTravelHistoryProcessingOfficerstatusflow, lBranch, lTeam, lDepartment
                           );
                        }
                        else if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Immigration_Search.TravelBanInquiries)
                        {
                            lentUserList = AdminWrapper.
                           LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                           PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                           lbusPermitApplication.idoBase.recommendation_value,
                           PermitApplicationConstants.RecommendationGroups.TravelBanInquiriesProcessingstatusflow, lBranch, lTeam, lDepartment
                           );
                        }
                        else if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Immigration_Search.PassportDetails)
                        {
                            lentUserList = AdminWrapper.
                           LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                           PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                           lbusPermitApplication.idoBase.recommendation_value,
                           PermitApplicationConstants.RecommendationGroups.PassportDetailsProcessingstatusflow, lBranch, lTeam, lDepartment
                           );
                        }
                        else if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Immigration_Search.PermitHistory)
                        {
                            lentUserList = AdminWrapper.
                           LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                           PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                           lbusPermitApplication.idoBase.recommendation_value,
                           PermitApplicationConstants.RecommendationGroups.PermitHistoryProcessingstatusflow, lBranch, lTeam, lDepartment
                           );
                        }
                        else if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Immigration_Search.PermitLetterAmendment)
                        {
                            lentUserList = AdminWrapper.
                           LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                           PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                           lbusPermitApplication.idoBase.recommendation_value,
                           PermitApplicationConstants.RecommendationGroups.PermitLetterAmendmentProcessingstatusflow, lBranch, lTeam, lDepartment
                           );
                        }
                        else if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Immigration_Search.Others)
                        {
                            lentUserList = AdminWrapper.
                           LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                           PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                           lbusPermitApplication.idoBase.recommendation_value,
                           PermitApplicationConstants.RecommendationGroups.ImmigrationSearchOtherProcessingOfficerstatusflow, lBranch, lTeam, lDepartment
                           );
                        }
                    }
                    else
                    {
                        lentUserList = AdminWrapper.
                                LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                                PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                                lbusPermitApplication.idoBase.recommendation_value,
                                PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                                );
                    }

                }
                else
                {
                    lentUserList = AdminWrapper.
                            LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(
                            PermitApplicationConstants.PermitApplication.permit_application_recommondation_id,
                            lbusPermitApplication.idoBase.recommendation_value,
                            PermitApplicationConstants.RecommendationGroups.permit_application_group_config_metadata_name, lBranch, lTeam, lDepartment
                            );
                }

                SetIsHigherOfficerForCurrentStatusImmigrationSearch(lbusPermitApplication, lBranch, lDepartment, lTeam);
                ibusPermitApplicationAssignedOfficerHistory.ilstentUserList = new entUserList();
                if (lentUserList.IlstUser.Count > 0)
                {
                    foreach (entUser user in lentUserList.IlstUser)
                    {
                        entUser lentUser = new entUser();
                        lentUser = user;
                        lentUser.Fullname = AdminUtility.AdminWrapper.GetUserFullName(user);
                        ibusPermitApplicationAssignedOfficerHistory.ilstentUserList.IlstUser.Add(lentUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ibusPermitApplicationAssignedOfficerHistory;
        }

        private void SetIsHigherOfficerForCurrentStatusImmigrationSearch(busPermitApplication abusPermitApplication, string aBranch, string aDepartment, string aTeam)
        {
            try
            {
                ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.NoConst;
                if (abusPermitApplication != null && abusPermitApplication.idoBase != null && abusPermitApplication.idoBase.permit_application_id > 0 && ibusPermitApplicationAssignedOfficerHistory.userInfo != null)
                {
                    string current_group_name = string.Empty;
                    string higher_officer_group_name = string.Empty;
                    if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.PermitApplication.status_flow_metadata_name);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.work_permit_group_config_const, current_group_name);
                    }
                    else
                    {
                        current_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(abusPermitApplication.idoBase.recommendation_id, abusPermitApplication.idoBase.recommendation_value, PermitApplicationConstants.RecommendationGroups.PIUpliftProcessingstatusflow);
                        higher_officer_group_name = AdminWrapper.GetMetadataValueBasedonMetadataName(PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.PermitApplication.PIUplift_group_config_const, current_group_name);
                    }
                    entAdmGroupList lentAdmGroupList = AdminWrapper.GetListOfGroupByUserLoginId(ibusPermitApplicationAssignedOfficerHistory.userInfo.userLoginID);

                    string[] higher_officer_group_nameList = higher_officer_group_name.Split(',');
                    foreach (string higher_officer in higher_officer_group_nameList)
                    {
                        if (lentAdmGroupList != null && lentAdmGroupList.IlstentGroup != null && lentAdmGroupList.IlstentGroup.Count > 0 && lentAdmGroupList.IlstentGroup.Any(x => x.GroupName == higher_officer))
                        {
                            ibusPermitApplicationAssignedOfficerHistory.idoBase.is_higher_officer = MasterConstants.YesConst;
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
    }
}
