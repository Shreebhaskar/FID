using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using System;
using ITGAdminServiceContract;
using ITGCommonServiceContract;


namespace AdminUtility
{
    public static class AdminWrapper
    {

        #region Message 

        public static string GetMessageBasedOnMessageNo(int aMessageNo, bool aIncludeCode = false)
        {
            string aMessage = string.Empty;
            try
            {
                entStringData lentStringData = new srvAdminServiceUtility().Getmessagebasedonmessagenumber(aMessageNo, aIncludeCode);
                if (lentStringData != null)
                    aMessage = lentStringData.Data;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return aMessage;
        }

        public static entMessage LoadMessageByMessageNo(long alngMessageNo)
        {
            try
            {
                entMessage lentMessage = new srvAdminServiceUtility().LoadMessageByMessageNo(alngMessageNo);
                return lentMessage;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static entMessageList GetMessageListByMessageNoList(string aerrMsgList)
        {
            try
            {
                entMessageList lentMessageList = new srvAdminServiceUtility().GetMessageList(aerrMsgList);
                return lentMessageList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region User

        public static entUser GetUserByUserLoginId(string astrUserLoginId)
        {
            try
            {
                entUser lentUser = new entUser();
                lentUser = new srvAdminServiceUtility().GetUserByUserLoginId(astrUserLoginId);
                return lentUser;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public static string GetUserBranchByUserLoginId(string astrUserLoginId)
        {
            string UserBranch = string.Empty;
            try
            {
                entUser lentUser = new entUser();
                lentUser = GetUserByUserLoginId(astrUserLoginId);
                if (lentUser != null && !string.IsNullOrEmpty(lentUser.BranchValue))
                {
                    UserBranch = lentUser.BranchValue;
                }
                return UserBranch;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static entUserList LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(int aConfig_Id, string aConfig_Constant, string aMetaData_Name, string aBranch = "", string aTeam = "", string aDepartment = "")
        {
            entUserList lentUserList = new entUserList();
            try
            {
                if (aConfig_Id > 0 && !string.IsNullOrEmpty(aConfig_Constant) && !string.IsNullOrEmpty(aMetaData_Name))
                {
                    lentUserList = new srvAdminServiceUtility().LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(aConfig_Id, aConfig_Constant, aMetaData_Name, aBranch, aTeam, aDepartment);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return lentUserList;
        }

        public static bool ValidateIfUserInBranchOrDepartmentOrTeam(string user_login_id, string aBranch = "", string aTeam = "", string aDepartment = "")
        {
            bool is_ampped = false;
            try
            {
                if(!string.IsNullOrEmpty(user_login_id))
                {
                    is_ampped = new srvAdminServiceUtility().ValidateIfUserInBranchOrDepartmentOrTeam(user_login_id, aBranch, aDepartment, aTeam).Data;
                }               
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return is_ampped;
        }

        public static entAdmGroupList GetListOfGroupByUserLoginId(string user_login_id)
        {
            entAdmGroupList lentAdmGroupList = new entAdmGroupList();
            try
            {
                if(!string.IsNullOrEmpty(user_login_id))
                {
                    lentAdmGroupList = new srvAdminServiceUtility().GetListOfGroupByUserLoginId(user_login_id);
                }               
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return lentAdmGroupList;
        }

        public static string GetUserFullNameByUserLoginId(string userloginid)
        {
            string user_full_name = string.Empty;
            try
            {
                user_full_name = new srvAdminServiceUtility().GetUserFullName(userloginid);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return user_full_name;
        }
        public static entUserList GetAllUsersListByBranch(string astrBranch)
        {
            entUserList lentUserList = new entUserList();
            try
            {
                lentUserList = new srvAdminServiceUtility().GetAllUsers();
                if (lentUserList != null && lentUserList.IlstUser != null &&
                    lentUserList.IlstUser.Count > 0)
                {
                    lentUserList.IlstUser.Where(x => x.BranchValue == astrBranch).ToList();

                }
                return lentUserList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentUserList;
        }
        public static entUserList GetAllUsersList()
        {
            entUserList lentUserList = new entUserList();
            try
            {
                lentUserList = new srvAdminServiceUtility().GetAllUsers();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentUserList;
        }

        public static entUser GetUserByUserSerialId(long alongData)
        {
            try
            {
                entUser lentUser = new srvAdminServiceUtility().LoadUserByUserSerialId(alongData);
                return lentUser;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
         

        public static entUserList GetUsersByConfiguredGroup(int aintConfigId, string astrConfigConst, string astrMetadataName)
        {
            try
            {
                entUserList lentUserList = new entUserList();
                lentUserList = new srvAdminServiceUtility().GetUserListByConfiguredGroup(aintConfigId, astrConfigConst, astrMetadataName);
                return lentUserList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static entUserList GetAllUsers()
        {
            try
            {
                entUserList lentUserList = new entUserList();
                lentUserList = new srvAdminServiceUtility().GetAllUsers();
                return lentUserList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public static entUserList GetListOfUserByUserLoginId(string auserloginid)
        {
            try
            {
                entUserList lentUserList = new srvAdminServiceUtility().GetListOfUserByUserName(auserloginid);
                return lentUserList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static string GetUserFullNameByUserSerialId(long UserSerialId)
        {
            string user_full_name = string.Empty;
            try
            {
                user_full_name = new srvAdminServiceUtility().GetUserFullNameByUserSerialId(UserSerialId);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return user_full_name;
        }

        public static string GetUserEmailIdByUserLoginId(string userLoginID)
        {
            string aEmail = string.Empty;
            try
            {
                entUser lentUser = new entUser();
                lentUser = AdminWrapper.GetUserByUserLoginId(userLoginID);
                if (lentUser != null && !string.IsNullOrEmpty(lentUser.EmailId))
                {
                    aEmail = lentUser.EmailId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return aEmail;
        }


        public static entUserList GetUserListByConfiguredGroup(int aintConfigId, string astrConfigConst, string astrMetadataName)
        {
            entUserList lentUserList = new entUserList();
            try
            {
                lentUserList = AdminWrapper.GetUsersByConfiguredGroup(aintConfigId, astrConfigConst, astrMetadataName);
                return lentUserList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public static bool IsUserBasedOnConfiguredGroup(int aConfigId, string aConfigConst, string aMetadataName, long aUserSerialId)
        {
            bool IsValidUser = false;

            try
            {
                List<cdoGroup> lstGroup = dlBase.SelectSP<cdoGroup>("APP_SP_GetUserBasedOnConfiguredGroup",
                    new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@META_DATA_NAME", "@USER_SERAIL_ID" },
                    new object[] { aConfigId, aConfigConst, aMetadataName, aUserSerialId });

                if (lstGroup != null && lstGroup.Count > 0)
                {
                    IsValidUser = true;
                }
                return IsValidUser;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                IsValidUser = false;
                return IsValidUser;
            }
        }
        public static entUserList GetUsersBasedOnConfiguredMetaData(int configId, string configConst, string metaList,string groupList)
        {
            try
            {
                entUserList lentUserList = new entUserList();
                lentUserList = new srvAdminServiceUtility().GetUsersBasedOnConfiguredMetaData(configId, configConst, metaList, groupList);
                return lentUserList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Group

        public static string GetGroupNameByGroupId(long group_id)
        {
            string group_name = string.Empty;
            try
            {
                if (group_id > 0)
                {
                    entLongData lentLongData = new entLongData() { Data = group_id };
                    entGroup lentGroup = new srvAdminServiceUtility().GetGroupByGroupId(lentLongData);
                    if (lentGroup != null)
                    {
                        group_name = lentGroup.GroupName;
                    }
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return group_name;
        }

        #endregion

        #region Config

        public static entconfigValueList GetAllConfigValuesByConfigIdAndMetadataNameAndValue(int aintConfigId,
           string astrConfigMetadataName, string astrConfigMetadataValue)
        {
            entconfigValueList lentconfigValueList = new entconfigValueList();
            try
            {
                srvAdminServiceUtility lsrvAdminServiceUtility = new srvAdminServiceUtility();
                lentconfigValueList = lsrvAdminServiceUtility.GetAllConfigValuesByConfigIdAndMetadataNameAndValue(aintConfigId, astrConfigMetadataName, astrConfigMetadataValue);
                return lentconfigValueList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public static entconfigValueList GetAllConfigValuesByConfigId(int aintConfigId)
        {

            try
            {
                entconfigValueList lentConfigValueList = new entconfigValueList();
                lentConfigValueList = new srvAdminServiceUtility().GetAllConfigValuesByConfigId(aintConfigId);
                return lentConfigValueList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static entconfigValueList GetAllConfigValueByConfigIDs(string config_ids)
        {
            try
            {
                entconfigValueList lentConfigValueList = new entconfigValueList();
                lentConfigValueList = new srvAdminServiceUtility().GetAllConfigValuesByConfigId(config_ids);
                return lentConfigValueList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static string GetMetadataValueBasedonMetadataName(int aintConfigId, string astrConfigConst, string astrMetadataName)
        {
            string meta_data = string.Empty;
            try
            {
                entStringData lentStringData = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(aintConfigId, astrConfigConst, astrMetadataName);

                if (lentStringData != null)
                {
                    meta_data = lentStringData.Data;
                }

                return meta_data;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static entConfigMetaDataList GetConfigMetaDataByConfigIdConfigValue(int configid, string configconst)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();

            try
            {
                lentConfigMetaDataList = new srvAdminServiceUtility().GetConfigMetaDataByConfigIdConfigValue(configid, configconst);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentConfigMetaDataList;
        }

        public static entConfigMetaDataList GetConfigMetaDataByConfigId(int configid)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();

            try
            {
                lentConfigMetaDataList = new srvAdminServiceUtility().GetConfigMetaDataByConfigId(configid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentConfigMetaDataList;
        }

        public static entConfigValue GetConfigValueByConfigIdandConfigConst(int configid, string configconst)
        {
            entConfigValue lentConfigValue;
            try
            {
                lentConfigValue = new srvAdminServiceUtility().GetConfigValueByConfigIdandConfigConst(configid, configconst);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentConfigValue ?? new entConfigValue();
        }
      
        public static string GetConfigConstDescriptionByConfigIdandConfigConst(int configid, string configconst)
        {
            string description = string.Empty;
            try
            {
                entConfigValue lentConfigValue = new srvAdminServiceUtility().GetConfigValueByConfigIdandConfigConst(configid, configconst);
                if (lentConfigValue != null)
                {
                    description = lentConfigValue.ConfigConstDescription;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return description;
        }


        #endregion

        #region Communication Tracking
        public static entCommunicationTracking GetCommunicationTrackingInformationbyCommunicationTrackingId(long alongData)
        {
            try
            {
                entCommunicationTracking lentCommunicationTracking = new srvAdminServiceUtility().OpenCommunicationTracking(alongData);
                return lentCommunicationTracking;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static entCommunicationTrackingList GetCommunicationTrackingListByEmailIdList(string aemailtrackingid)
        {
            try
            {
                entCommunicationTrackingList lentCommunicationTrackingList = new srvAdminServiceUtility().GetCommunicationTrackinglist(aemailtrackingid);
                return lentCommunicationTrackingList;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region AttachMent FilePath

        public static string GetAttachmentFolderPath()
        {
            string folderpath = string.Empty;
            try
            {
                entStringData lentStringData = new entStringData();
                lentStringData = new srvAdminServiceUtility().GetAttachmentFolderPath();

                if (lentStringData != null)
                    folderpath = lentStringData.Data += @"\";
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return folderpath;
        }


        public static string GetFileBasePath(int aintConfigId, string astrConfigConst, string astrMetadataName)
        {
            string AttachmentFolderPath = string.Empty;
            try
            {
                string lentStringData = GetMetadataValueBasedonMetadataName(aintConfigId, astrConfigConst, astrMetadataName);

                if (lentStringData != null && !string.IsNullOrEmpty(lentStringData))
                {
                    if (!lentStringData.EndsWith(@"\"))
                    {
                        lentStringData += @"\";
                    }

                    AttachmentFolderPath = lentStringData;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return AttachmentFolderPath;
        }

        public static entUser LoadUserByUserSerialId(long alongData)

        {
            entUser lentUser = new entUser();
            entLongData lentLongData = new entLongData();
            try
            {
                if (alongData > 0)
                {
                    lentUser = new srvAdminServiceUtility().LoadUserByUserSerialId(alongData);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentUser;
        }

        public static entCommunicationTracking OpenCommunicationTracking(long alongData)
        {
            entCommunicationTracking lentCommunicationTracking = new entCommunicationTracking();
            entLongData lentLongData = new entLongData();
            try
            {
                if (alongData > 0)
                {
                    lentCommunicationTracking = new srvAdminServiceUtility().OpenCommunicationTracking(alongData);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentCommunicationTracking;
        }

        public static entUserList GetListOfUsersFullNamesByUserLoginIds(string aUserLoginIds)
        {
            entUserList lentUserList = new entUserList();
            try
            {
                if (!String.IsNullOrEmpty(aUserLoginIds))
                {
                    lentUserList = new srvAdminServiceUtility().GetListOfUserByUserName(aUserLoginIds);
                }
            }
            catch (Exception ex)
            {

                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentUserList ?? new entUserList();
        }

        public static string GetMetadataValueBasedOnMetadataName(int aintConfigId, string astrConfigConst, string astrMetadataName)
        {

            string meta_data = string.Empty;
            try
            {
                entStringData lentStringData = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(aintConfigId, astrConfigConst, astrMetadataName);

                if (lentStringData != null)
                {
                    meta_data = lentStringData.Data;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return meta_data;
        }

        public static entStringData GetMessageBasedonMessageNo(entIntBoolData aentIntBoolData)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                lentStringData = new srvAdminServiceUtility().GetMessageBasedonMessageNo(aentIntBoolData);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentStringData;
        }

        #endregion



        public static List<entDDLClass> GetAllUsersByBranch(string astrBranch)
        {
            try
            {
                List<entDDLClass> lstDDLClass = new List<entDDLClass>();
                entUserList lentUserList = GetAllUsersListByBranch(astrBranch);
                lstDDLClass = ConvertentUserListtoDDLClass(lentUserList);
                return lstDDLClass;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        
        public static List<entDDLClass> GetDDLAllUsers()
        {
            try
            {
                List<entDDLClass> lstDDLClass = new List<entDDLClass>();
                entUserList lentUserList = GetAllUsersList();
                lstDDLClass = ConvertentUserListtoDDLClass(lentUserList);
                return lstDDLClass;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public static List<entDDLClass> ConvertentUserListtoDDLClass(entUserList aentUserList)
        {
            try
            {
                List<entDDLClass> lstDDLClass = new List<entDDLClass>();
                if (aentUserList != null && aentUserList.IlstUser.Count > 0)
                {
                    foreach (var obj in aentUserList.IlstUser)
                    {
                        entDDLClass lDDLClass = new entDDLClass();
                        lDDLClass.Id = obj.UserSerialId;
                        lDDLClass.Constant = obj.UserLoginId;
                        lDDLClass.Name = obj.FirstName + " " + obj.MiddleName + " " + obj.LastName;
                        lDDLClass.Description = obj.FirstName + " " + obj.MiddleName + " " + obj.LastName;
                        lDDLClass.FullName = obj.FirstName + " " + obj.MiddleName + " " + obj.LastName;
                        lstDDLClass.Add(lDDLClass);
                    }
                }
                return lstDDLClass;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string GetLoggedInUserBranch(string aStrUserLoginId)
        {
            string istrUserBranch = string.Empty;
            try
            {
                entUser lentUser = GetUserByUserLoginId(aStrUserLoginId);
                if (lentUser != null && lentUser.UserSerialId > 0 &&
                    !string.IsNullOrEmpty(lentUser.BranchValue))
                {
                    istrUserBranch = lentUser.BranchValue;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

            return istrUserBranch;
        }

        public static entConfigMetaDataList GetMetadatasUsingConfigIdAndConfigConst(entIntStringData aentIntBoolData)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            try
            {
                lentConfigMetaDataList = new srvAdminServiceUtility().GetMetadatasUsingConfigIdAndConfigConst(aentIntBoolData);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentConfigMetaDataList;
        }

        public  static string  GetMetadataValueUsingConfigIdAndConfigConstandMetaDataName(int config_id,string config_value,string metadataName)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            try
            {
                entIntStringData lentIntStringData = new entIntStringData();
                lentIntStringData.Data1 = config_id;
                lentIntStringData.Data2 = config_value;
                lentConfigMetaDataList = new srvAdminServiceUtility().GetMetadatasUsingConfigIdAndConfigConst(lentIntStringData);
                if(lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == metadataName).FirstOrDefault();

                    if (lentConfigMetaData != null)
                    {
                        return lentConfigMetaData.MetaDataValue;
                    }
                    else
                    {
                        return string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return string.Empty;
        }


        public static string GetUserFullName(entUser lentuser)
        {
            try
            {
                if (lentuser != null)
                {
                    if (string.IsNullOrEmpty(lentuser.MiddleName))
                    {
                        return Convert.ToString(lentuser.FirstName) + " " + Convert.ToString(lentuser.LastName);
                    }
                    if (string.IsNullOrEmpty(lentuser.LastName))
                    {
                        return Convert.ToString(lentuser.FirstName) + " " + Convert.ToString(lentuser.MiddleName);
                    }
                    if (string.IsNullOrEmpty(lentuser.LastName) && string.IsNullOrEmpty(lentuser.MiddleName))
                    {
                        return Convert.ToString(lentuser.FirstName);
                    }
                    if (!string.IsNullOrEmpty(lentuser.LastName) && !string.IsNullOrEmpty(lentuser.MiddleName))
                    {
                        return Convert.ToString(lentuser.FirstName) + " " + Convert.ToString(lentuser.MiddleName) + " " + Convert.ToString(lentuser.LastName);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return string.Empty;
        }

        public static List<entDDLClass> LoadMessagefromrange(entLongData2 lentLongData2)
        {
            List<entDDLClass> LstDDLcalss = new List<entDDLClass>();
            try
            {

                LstDDLcalss = new srvAdminServiceUtility().LoadMessageforrange(lentLongData2);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return LstDDLcalss;
        }
    }

}
