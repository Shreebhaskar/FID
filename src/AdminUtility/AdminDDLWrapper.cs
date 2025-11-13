using ApplicationConstants;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Google.Protobuf.Collections;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.VisualBasic;
using System;
using System.Data;
using System.Runtime.Intrinsics.X86;
using System.Security.AccessControl;
using System.ServiceModel.Channels;
using System.Threading.RateLimiting;

namespace AdminUtility
{
    public static class AdminDDLWrapper
    {

        #region Get Config

        public static entDDL GetConfigValuesfromlist(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesFromList(aintConfigId, lentconfigValueList));
            return lDDL;
        }

        public static entDDL GetConfigValuesorNationalityfromlist(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesForNationalityFromList(aintConfigId, lentconfigValueList));
            return lDDL;
        }

        public static List<entDDLClass> GetConfigValuesFromList(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static List<entDDLClass> GetConfigValuesForNationalityFromList(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId).ToList());
            entConfigMetaDataList lentConfigMetaDataList = AdminWrapper.GetConfigMetaDataByConfigId(aintConfigId);
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                    {
                        foreach (entConfigValue lentConfigValue in aentconfigValueList.IlistConfigValue)
                        {
                            lentConfigValue.ConfigMetaDataList.Add(lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.ConfigValueSerialId == lentConfigValue.ConfigValueSerialId));
                        }
                    }
                    return ConvertentConfigValueForNationalityToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL GetConfigValuesfromlistForIndustryType(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList, entStringData3 IndustryType)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesFromListForIndustryType(aintConfigId, lentconfigValueList, IndustryType));
            return lDDL;
        }

        public static List<entDDLClass> GetConfigValuesFromListForIndustryType(int aintConfigId, entconfigValueList lentconfigValueList, entStringData3 IndustryType)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            // Add Organization Type based on Employer Org type
            if (IndustryType.Data1 != null)
            {
                if (IndustryType.Data1 == EmployerRegistrationConstants.OrganizationTypeConstatnt.Charitable_Trust)
                {
                    aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Charitable
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Filim_industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Fishing_Maritine_Industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Education
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Construction
                     || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Others)).ToList());
                }
                else if (IndustryType.Data1 == EmployerRegistrationConstants.OrganizationTypeConstatnt.Religious_Body)
                {
                    aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Religious
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Filim_industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Fishing_Maritine_Industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Education
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Construction
                     || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Others)).ToList());
                }
                else if (IndustryType.Data1 == EmployerRegistrationConstants.OrganizationTypeConstatnt.Non_Profil)
                {
                    aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Non_Profit
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Filim_industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Fishing_Maritine_Industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Education
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Construction
                     || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Others)).ToList());
                }
                else if (IndustryType.Data1 == EmployerRegistrationConstants.OrganizationTypeConstatnt.Internation)
                {
                    aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.International_Regional
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Filim_industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Fishing_Maritine_Industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Education
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Construction
                     || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Others)).ToList());
                }
                else if (IndustryType.Data1 == EmployerRegistrationConstants.OrganizationTypeConstatnt.Regional)
                {
                    aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.International_Regional
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Filim_industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Fishing_Maritine_Industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Education
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Construction
                     || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Others)).ToList());
                }
                else
                {
                    aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Filim_industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Fishing_Maritine_Industry
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Education
                    || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Construction
                     || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationQuestionaries.Others)).ToList());
                }
            }


            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        private static List<entDDLClass> ConvertentConfigValueToentDDLClass(RepeatedField<entConfigValue> ilistConfigValue)
        {
            List<entDDLClass> llistentDDLClass = new List<entDDLClass>();
            try
            {

                if (ilistConfigValue != null && ilistConfigValue.Count > 0)
                {
                    foreach (entConfigValue lentConfigValue in ilistConfigValue)
                    {
                        entDDLClass lentDDLClass = new entDDLClass();
                        lentDDLClass.Constant = lentConfigValue.ConfigConstant;
                        lentDDLClass.Id = Convert.ToInt64(lentConfigValue.ConfigId);
                        lentDDLClass.Description = lentConfigValue.ConfigConstDescription;
                        llistentDDLClass.Add(lentDDLClass);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return llistentDDLClass;
        }

        private static List<entDDLClass> ConvertentConfigValueForNationalityToentDDLClass(RepeatedField<entConfigValue> ilistConfigValue)
        {
            List<entDDLClass> llistentDDLClass = new List<entDDLClass>();
            try
            {

                if (ilistConfigValue != null && ilistConfigValue.Count > 0)
                {
                    foreach (entConfigValue lentConfigValue in ilistConfigValue)
                    {
                        entDDLClass lentDDLClass = new entDDLClass();
                        lentDDLClass.Constant = lentConfigValue.ConfigConstant;
                        lentDDLClass.Id = Convert.ToInt64(lentConfigValue.ConfigId);
                        string metadata_value = string.Empty;
                        entConfigMetaData lentConfigMetaData = lentConfigValue.ConfigMetaDataList.Where(x => x.MetaDataName == PermitApplicationConstants.IBMSConstants.IBMSIntegrationMetadataName).FirstOrDefault();
                        if (lentConfigMetaData != null)
                        {
                            metadata_value = lentConfigMetaData.MetaDataValue;
                        }
                        lentDDLClass.Description = metadata_value + " - " + lentConfigValue.ConfigConstDescription;
                        llistentDDLClass.Add(lentDDLClass);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return llistentDDLClass;
        }


        public static entDDL GetConfigDDL(this entDDL DDL, string Key, int configID)
        {
            DDL.Key = Key;
            DDL.Value.AddRange(GetAndConvertAllConfigValuesToentDDLClassByConfigId(configID));
            return DDL;
        }

        public static List<entDDLClass> GetAndConvertAllConfigValuesToentDDLClassByConfigId(int aConfigID)
        {
            List<entDDLClass> lstDDLClass = new List<entDDLClass>();
            if (aConfigID > 0)
            {
                entconfigValueList lentconfigValueList = new entconfigValueList();
                lentconfigValueList = new srvAdminServiceUtility().GetAllConfigValuesByConfigId(aConfigID);
                lstDDLClass = ConvertentConfigValueListToentDDLClass(lentconfigValueList);
            }
            return lstDDLClass;
        }


        public static List<entDDLClass> GetAndConvertAllConfigValuesToentDDLClassByConfigIdAndMetadataNameAndValue(int aConfigID, string aMetadataName, string aMetaDataValue)
        {
            List<entDDLClass> lstDDLClass = new List<entDDLClass>();
            if (aConfigID > 0)
            {
                entconfigValueList lentconfigValueList = new entconfigValueList();
                lentconfigValueList = new srvAdminServiceUtility().GetAllConfigValuesByConfigIdAndMetadataNameAndValue(aConfigID,
                    aMetadataName, aMetaDataValue);
                lstDDLClass = ConvertentConfigValueListToentDDLClass(lentconfigValueList);
            }
            return lstDDLClass;
        }

        public static List<entDDLClass> ConvertentConfigValueListToentDDLClass(entconfigValueList aentconfigValueList)
        {
            try
            {
                List<entDDLClass> lstDDLClass = new List<entDDLClass>();
                if (aentconfigValueList != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    foreach (var obj in aentconfigValueList.IlistConfigValue)
                    {
                        entDDLClass lDDLClass = new entDDLClass();
                        lDDLClass.Id = obj.ConfigId;
                        lDDLClass.Code = obj.ConfigConstant;
                        lDDLClass.Constant = obj.ConfigConstant;
                        lDDLClass.Description = obj.ConfigConstDescription;
                        lstDDLClass.Add(lDDLClass);
                    }
                }
                return lstDDLClass;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static entDDL GetConfigValuewithMetadataDDL(this entDDL DDL, string Key, int configID)
        {
            DDL.Key = Key;
            DDL.Value.AddRange(GetAndConvertAlltConfigValuewithMetadataDDLByConfigId(configID));
            return DDL;
        }

        public static List<entDDLClass> GetAndConvertAlltConfigValuewithMetadataDDLByConfigId(int aConfigID)
        {
            List<entDDLClass> lstDDLClass = new List<entDDLClass>();
            if (aConfigID > 0)
            {
                DataTable ltable = LoadCOnfigMetadatawithConfigvaluebyCOnfigId(aConfigID);
                lstDDLClass = ConverteDataTableforConfigToentDDLClass(ltable);
            }
            return lstDDLClass;
        }

        public static DataTable LoadCOnfigMetadatawithConfigvaluebyCOnfigId(int ConfigId)
        {
            try
            {
                if (ConfigId > 0)
                {
                    string quesry = @"select cv.CONFIG_ID,cv.CONFIG_VALUE_SERIAL_ID,cv.CONFIG_CONSTANT,cv.CONFIG_CONST_DESCRIPTION,cm.META_DATA_VALUE from itg_config_value cv with(nolock) 
                                join itg_config_meta_data cm with(nolock) on cm.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID
                                where cv.CONFIG_ID = @CONFIG_ID";

                    DataTable ldttable = dlBase.Select(quesry, new string[] { "@CONFIG_ID" }, new object[] { ConfigId });
                    return ldttable;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return new DataTable();
        }

        public static List<entDDLClass> ConverteDataTableforConfigToentDDLClass(DataTable ltable)
        {
            try
            {
                List<entDDLClass> lstDDLClass = new List<entDDLClass>();
                if (ltable != null && ltable.Rows.Count > 0)
                {
                    foreach (DataRow obj in ltable.Rows)
                    {
                        entDDLClass lDDLClass = new entDDLClass();
                        lDDLClass.Id = Convert.ToInt64(obj["CONFIG_VALUE_SERIAL_ID"]);
                        lDDLClass.Code = obj["CONFIG_CONSTANT"].ToString();
                        lDDLClass.Constant = obj["CONFIG_CONSTANT"].ToString();
                        lDDLClass.Description = obj["CONFIG_CONST_DESCRIPTION"].ToString();
                        lDDLClass.ParentConstant = obj["META_DATA_VALUE"].ToString();
                        lstDDLClass.Add(lDDLClass);
                    }
                }
                return lstDDLClass;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Get User

        public static entDDL GetAllUserDDL(this entDDL DDL, string Key)
        {
            DDL.Key = Key;
            DDL.Value.AddRange(GetAndConvertAllUserToentDDLClass());
            return DDL;
        }
        public static List<entDDLClass> GetAndConvertAllUserToentDDLClass()
        {
            List<entDDLClass> lstDDLClass = new List<entDDLClass>();
            entUserList lentUserList = new entUserList();
            lentUserList = AdminWrapper.GetAllUsers();
            lstDDLClass = ConvertentUserListToentDDLClass(lentUserList);
            return lstDDLClass;
        }


        public static entDDL GetAllUsersDDLByConfiguredGroup(this entDDL DDL, string Key, string aConfigConst, string aMetadataName, int aConfigId)
        {
            DDL.Key = Key;
            DDL.Value.AddRange(GetAndConvertAllUserByConfiguredGroupToentDDLClass(aConfigConst, aMetadataName, aConfigId));
            return DDL;
        }


        public static List<entDDLClass> GetAndConvertAllUserByConfiguredGroupToentDDLClass(string aConfigConst, string aMetadataName, int aConfigId)
        {
            List<entDDLClass> lstDDLClass = new List<entDDLClass>();
            entUserList lentUserList = new entUserList();
            lentUserList = AdminWrapper.GetUsersByConfiguredGroup(aConfigId, aConfigConst, aMetadataName);
            lstDDLClass = ConvertentUserListToentDDLClass(lentUserList);
            return lstDDLClass;
        }

        public static List<entDDLClass> ConvertentUserListToentDDLClass(entUserList aentUserList)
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
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Message

        public static List<entDDLClass> GetAndConvertAllMessgaeToentDDLClass(long FromMessgaNO, long ToMessgae_No)
        {
            List<entDDLClass> lstDDLClass = new List<entDDLClass>();
            entMessageSearchResult lentMessageSearchResult = new entMessageSearchResult();
            entLongData2 lentLongData2 = new entLongData2();
            lentLongData2.Data1 = FromMessgaNO;
            lentLongData2.Data2 = ToMessgae_No;
            lstDDLClass = AdminWrapper.LoadMessagefromrange(lentLongData2);
            return lstDDLClass;
        }

        public static List<entDDLClass> ConvertMessgaesintoDDL(entMessageSearchResult aentMessageSearchResult)
        {
            try
            {
                List<entDDLClass> lstDDLClass = new List<entDDLClass>();
                if (aentMessageSearchResult != null && aentMessageSearchResult.SearchResult.Count > 0)
                {
                    foreach (var obj in aentMessageSearchResult.SearchResult)
                    {
                        entDDLClass lDDLClass = new entDDLClass();
                        lDDLClass.Id = obj.MessageNo;
                        lDDLClass.Description = obj.Message;
                        lstDDLClass.Add(lDDLClass);
                    }
                }
                return lstDDLClass;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static entDDL GetConfigValuesfromlistforMessage(this entDDL lDDL, string Key, long FromMessge_no, long ToMessgae_No)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetAndConvertAllMessgaeToentDDLClass(FromMessge_no, ToMessgae_No));
            return lDDL;
        }

        #endregion


        public static entDDL SetDDLValuefromDataTableForDocument(this entDDL lDDL, string Key, DataTable lDataTable)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(SetDDLValuefromDataTableForDocument(lDataTable));
            return lDDL;
        }

        private static List<entDDLClass> SetDDLValuefromDataTableForDocument(DataTable lDataTable)
        {
            List<entDDLClass> llistentDDLClass = new List<entDDLClass>();

            if (lDataTable != null && lDataTable.Rows.Count > 0)
            {
                foreach (DataRow ldataRow in lDataTable.Rows)
                {
                    entDDLClass lentDDLClass = new entDDLClass();
                    if (ldataRow["PERMIT_MASTER_DOCUMENT_ID"] != DBNull.Value)
                    {
                        lentDDLClass.Id = Convert.ToInt64(ldataRow["PERMIT_MASTER_DOCUMENT_ID"]);
                    }
                    if (ldataRow["DOCUMENT_TYPE_VALUE"] != DBNull.Value)
                    {
                        lentDDLClass.Constant = Convert.ToString(ldataRow["DOCUMENT_TYPE_VALUE"]);
                    }
                    if (ldataRow["DOCUMENT_TYPE"] != DBNull.Value)
                    {
                        lentDDLClass.Description = Convert.ToString(ldataRow["DOCUMENT_TYPE"]);
                    }
                    if (ldataRow["IS_MANDATORY"] != DBNull.Value)
                    {
                        lentDDLClass.Code = Convert.ToString(ldataRow["IS_MANDATORY"]);
                    }
                    if (ldataRow["EXPEMPTED_FOR_QUALIFIED_EMPLOYER"] != DBNull.Value)
                    {
                        lentDDLClass.ParentConstant = Convert.ToString(ldataRow["EXPEMPTED_FOR_QUALIFIED_EMPLOYER"]);
                    }
                    llistentDDLClass.Add(lentDDLClass);
                }
            }
            return llistentDDLClass;
        }


        public static entDDL SetDDLValuefromDataTableForVisitorsVisaEligibility(this entDDL lDDL, string Key, DataTable lDataTable)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(SetDDLValuefromDataTableForVisitorsVisaEligibility(lDataTable));
            return lDDL;
        }

        private static List<entDDLClass> SetDDLValuefromDataTableForVisitorsVisaEligibility(DataTable lDataTable)
        {
            List<entDDLClass> llistentDDLClass = new List<entDDLClass>();

            if (lDataTable != null && lDataTable.Rows.Count > 0)
            {
                foreach (DataRow ldataRow in lDataTable.Rows)
                {
                    entDDLClass lentDDLClass = new entDDLClass();
                    if (ldataRow["PERMIT_MASTER_ELIGIBILITY_ID"] != DBNull.Value)
                    {
                        lentDDLClass.Id = Convert.ToInt64(ldataRow["PERMIT_MASTER_ELIGIBILITY_ID"]);
                    }
                    if (ldataRow["QUESTIONS"] != DBNull.Value)
                    {
                        lentDDLClass.Constant = Convert.ToString(ldataRow["QUESTIONS"]);
                    }
                    if (ldataRow["APPLICATION_TYPE_VALUE"] != DBNull.Value)
                    {
                        lentDDLClass.Description = Convert.ToString(ldataRow["APPLICATION_TYPE_VALUE"]);
                    }
                    if (ldataRow["ELIGIBILITY_FOR_VALUE"] != DBNull.Value)
                    {
                        lentDDLClass.Code = Convert.ToString(ldataRow["ELIGIBILITY_FOR_VALUE"]);
                    }
                    if (ldataRow["EXPEMPTED_FOR_QUALIFIED_EMPLOYER"] != DBNull.Value)
                    {
                        lentDDLClass.ParentConstant = Convert.ToString(ldataRow["EXPEMPTED_FOR_QUALIFIED_EMPLOYER"]);
                    }
                    llistentDDLClass.Add(lentDDLClass);
                }
            }
            return llistentDDLClass;
        }





        public static entDDL GetDDLProofDocumentValue(this entDDL DDL, string Key, int ConfigId)
        {
            DDL.Key = Key;
            string Query = @"select cv.* from itg_config co with(nolock)
                        join itg_config_value cv with(nolock) on  CO.CONFIG_ID = cv.CONFIG_ID
                        join itg_config_meta_data CM with(nolock) on  cv.CONFIG_VALUE_SERIAL_ID = cm.CONFIG_VALUE_SERIAL_ID
                        where co.CONFIG_ID = @CONFIG_ID and 
                        cm.META_DATA_NAME = @META_DATA_NAME and cm.META_DATA_VALUE = @META_DATA_VALUE";
            DDL.Value.AddRange(GetDDLClasses(ConfigId, Query));
            return DDL;
        }
        public static List<entDDLClass> GetDDLClasses(int ConfigId, string query)
        {
            try
            {
                List<entDDLClass> ilst = new List<entDDLClass>();

                string[] Columname = new string[] { "@CONFIG_ID", "@META_DATA_NAME", "@META_DATA_VALUE" };
                object[] parameter = new object[] { ConfigId, PermitApplicationConstants.Proof_Document.Proof_Document_Metadataname, MasterConstants.YesConst };

                DataTable ltable = dlBase.Select(query, Columname, parameter);


                if (ltable != null)
                {
                    foreach (DataRow obj in ltable.Rows)
                    {
                        entDDLClass lDDLClass = new entDDLClass();
                        lDDLClass.Id = Convert.ToInt64(obj["CONFIG_VALUE_SERIAL_ID"]);
                        lDDLClass.Code = obj["CONFIG_CONSTANT"].ToString();
                        lDDLClass.Constant = obj["CONFIG_CONSTANT"].ToString();
                        lDDLClass.Description = obj["CONFIG_CONST_DESCRIPTION"].ToString();
                        ilst.Add(lDDLClass);
                    }
                }
                return ilst;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }



        #region  Document Tooltip

        public static entDDL GetDDLTooltipDocument(this entDDL DDL, string Key, int ConfigId)
        {
            DDL.Key = Key;
            string Query = @"select cv.*,cm.META_DATA_VALUE  from itg_config co with(nolock)
                        join itg_config_value cv with(nolock) on  CO.CONFIG_ID = cv.CONFIG_ID
                        join itg_config_meta_data CM with(nolock) on  cv.CONFIG_VALUE_SERIAL_ID = cm.CONFIG_VALUE_SERIAL_ID
                        where co.CONFIG_ID = @CONFIG_ID and 
                        cm.META_DATA_NAME = @META_DATA_NAME";
            DDL.Value.AddRange(GetDDLTooltipClasses(ConfigId, Query));
            return DDL;
        }
        public static List<entDDLClass> GetDDLTooltipClasses(int ConfigId, string query)
        {
            try
            {
                List<entDDLClass> ilst = new List<entDDLClass>();

                string[] Columname = new string[] { "@CONFIG_ID", "@META_DATA_NAME" };
                object[] parameter = new object[] { ConfigId, PermitApplicationConstants.Document_Tooltip.Document_Tooltip_Metadataname};

                DataTable ltable = dlBase.Select(query, Columname, parameter);


                if (ltable != null)
                {
                    foreach (DataRow obj in ltable.Rows)
                    {
                        entDDLClass lDDLClass = new entDDLClass();
                        lDDLClass.Id = Convert.ToInt64(obj["CONFIG_VALUE_SERIAL_ID"]);
                        lDDLClass.Code = obj["META_DATA_VALUE"].ToString();
                        lDDLClass.Constant = obj["CONFIG_CONSTANT"].ToString();
                        lDDLClass.Description = obj["CONFIG_CONST_DESCRIPTION"].ToString();
                        ilst.Add(lDDLClass);
                    }
                }
                return ilst;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #endregion


        public static entDDL GetConfigValuesfromlistForVisitorsVisa(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForVisitorsVisa(aintConfigId, lentconfigValueList));
            return lDDL;
        }

        public static List<entDDLClass> GetConfigValuesfromlistForVisitorsVisa(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.TransitVisitorsVisa
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.HolidayVisitorsVisa || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.BusinessVisitorsVisa || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.VisitorsVisaPermitExtension)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL GetConfigValuesfromlistForstudyPermit(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForstudyPermit(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static entDDL GetConfigValuesfromlistForrResidentPermit(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForResidentPermit(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForResidentPermit(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.ResidentAssuranceIncome
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.Coextensive || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.SpecialPurpose)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }
        public static entDDL GetConfigValuesfromlistForExemption(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForExemption(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForExemption(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.ChildFijiCitizen
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.SpouseofFijiCitizen 
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.DualCitizenship 
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.VKB 
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.ExemptionbyDescent
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.MembersMilitaryForces
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.CivilServent
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.FamilyExemptedPerson 
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.Gazette
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.DiplomaticConsular
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.officestaffDipolmaticConsular)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }


        public static List<entDDLClass> GetConfigValuesfromlistForstudyPermit(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.ResearchPermit
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.StudentPermit || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.InternshipPermit)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL GetConfigValuesForVisitorsVisaExtensionPermitType(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesForVisitorsVisaExtensionPermitType(aintConfigId, lentconfigValueList));
            return lDDL;
        }

        public static List<entDDLClass> GetConfigValuesForVisitorsVisaExtensionPermitType(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && 
            (configid.ConfigConstant == "HILDY" || configid.ConfigConstant == "CREFI" || configid.ConfigConstant == "MEDCL")).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }


        public static entDDL GetConfigValuesfromlistForVisitorsVisaBussiness(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForVisitorsVisaBussiness(aintConfigId, lentconfigValueList));
            return lDDL;
        }

        public static List<entDDLClass> GetConfigValuesfromlistForVisitorsVisaBussiness(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == "BUSMT"
           || configid.ConfigConstant == "METIN" || configid.ConfigConstant == "CREWM")).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }


        public static entDDL GetConfigValuesfromlistForVisitorsVisaHoliday(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForVisitorsVisaHoliday(aintConfigId, lentconfigValueList));
            return lDDL;
        }

        public static List<entDDLClass> GetConfigValuesfromlistForVisitorsVisaHoliday(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == "TOURS"
            || configid.ConfigConstant == "VISFR" || configid.ConfigConstant == "ACCFM" || configid.ConfigConstant == "CONEV" || configid.ConfigConstant == "INVES" || configid.ConfigConstant == "CREWM" || configid.ConfigConstant == "SPREC")).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL LoadDDLNameOfApplicantNameAndDependentName(this entDDL DDL, string Key, long permit_application)
        {
            DDL.Key = Key;
            DDL.Value.AddRange(LoadDDLNameOfApplicantNameAndDependentName(permit_application));
            return DDL;
        }

        public static List<entDDLClass> LoadDDLNameOfApplicantNameAndDependentName(long permit_application)
        {
            try
            {
                List<entDDLClass> ilistDDLClass = new List<entDDLClass>();
                DataTable lstdataTable = dlBase.Select
                           (@"SELECT distinct top 1 AVD.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID,CONCAT(AVD.GIVEN_NAMES, ' ', AVD.SURNAME) AS FULL_NAME
FROM APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL AVD WITH (NOLOCK)
LEFT JOIN APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL AVPD 
    ON AVPD.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = AVD.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID
WHERE AVD.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = @VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID
UNION ALL
SELECT AVD.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID,CONCAT(AVPD.GIVEN_NAME, ' ', AVPD.SURNAME) AS FULL_NAME
FROM APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL AVD WITH (NOLOCK)
LEFT JOIN APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL AVPD 
    ON AVPD.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = AVD.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID
WHERE AVD.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = @VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID",
                              new string[] { "@VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new object[]
                              { permit_application});
                if (lstdataTable != null && lstdataTable.Rows.Count > 0)
                {
                    foreach (DataRow ldataRow in lstdataTable.Rows)
                    {
                        entDDLClass lentDDLClass = new entDDLClass();
                        if (ldataRow["VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID"] != DBNull.Value)
                        {
                            lentDDLClass.Id = Convert.ToInt64(ldataRow["VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID"]);
                        }
                        if (ldataRow["FULL_NAME"] != DBNull.Value)
                        {
                            lentDDLClass.Description = Convert.ToString(ldataRow["FULL_NAME"]);
                        }
                        ilistDDLClass.Add(lentDDLClass);
                    }
                }

                return ilistDDLClass;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static entDDL GetConfiguredVisitorsVisaFeesAmount(this entDDL DDL, string Key,string permit_type,string application_type,string application_category)
        {
            DDL.Key = Key;
            DDL.Value.AddRange(GetConfiguredVisitorsVisaFeesAmount(permit_type, application_type, application_category));
            return DDL;
        }

        public static List<entDDLClass> GetConfiguredVisitorsVisaFeesAmount(string permit_type, string application_type, string application_category)
        {
            List<entDDLClass> ilistDDLClass = new List<entDDLClass>();
            try
            {
                
                DataTable lstdataTable = dlBase.Select
                           (@"SELECT APMD.PERMIT_MASTER_FEES_DETAIL_ID,FEES_TYPE_VALUE,FEES_AMOUNT,APMF.APPLICATION_TYPE_VALUE FROM APP_PERMIT_MASTER APM WITH(NOLOCK) 
LEFT JOIN APP_PERMIT_MASTER_FEES APMF ON APMF.PERMIT_MASTER_ID = APM.PERMIT_MASTER_ID
LEFT JOIN APP_PERMIT_MASTER_FEES_DETAIL APMD ON APMD.PERMIT_MASTER_FEES_ID = APMF.PERMIT_MASTER_FEES_ID
WHERE APM.PERMIT_TYPE_VALUE=@permit_type AND APMF.APPLICATION_TYPE_VALUE ='NEWRG'",
                              new string[] { "@permit_type" }, new object[]
                              { permit_type});
                if (lstdataTable != null && lstdataTable.Rows.Count > 0)
                {
                    foreach (DataRow ldataRow in lstdataTable.Rows)
                    {
                        entDDLClass lentDDLClass = new entDDLClass();
                        if (ldataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                        {
                            lentDDLClass.Id = Convert.ToInt64(ldataRow["PERMIT_MASTER_FEES_DETAIL_ID"]);
                        }
                        if (ldataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                        {
                            lentDDLClass.Description = Convert.ToString(ldataRow["FEES_TYPE_VALUE"]);
                        }
                        if (ldataRow["FEES_AMOUNT"] != DBNull.Value)
                        {
                            string fees_amount = Convert.ToString(ldataRow["FEES_AMOUNT"]);
                            decimal amount = Convert.ToDecimal(fees_amount);
                            decimal tax = amount * 12.5m / 100;   // 12.5% tax
                            decimal total = amount + tax;
                            lentDDLClass.Constant = total.ToString("0.00");
                        }
                        ilistDDLClass.Add(lentDDLClass);
                    }
                }

                return ilistDDLClass;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static entDDL RemovePermitStatus(this entDDL aentDDl,string key)
        {
            if (aentDDl == null || aentDDl.Value == null)
                return new entDDL() { Key = key };
        

            List<entDDLClass> removeList = aentDDl.Value.Where(x => x.Constant == PermitApplicationConstants.PermitApplication.InProgressStatusForpermit).ToList();

            foreach(var obj in  removeList)
            {
                aentDDl.Value.Remove(obj);
            }
            
            return aentDDl;
        }
        public static entDDL RemoveDocumentBasedOnType(this entDDL aentDDl, string key,entStringData aentStringData)
        {
            if (aentDDl == null || aentDDl.Value == null)
                return new entDDL() { Key = key };
            if (aentStringData != null && aentStringData.Data== "MTAFC")
            {
                List<entDDLClass> removeList = aentDDl.Value
               .Where(x => new[] { "LFAPP", "CDDCD" , "DCFJS" }.Contains(x.Constant))
                .ToList();
                foreach (var obj in removeList)
                {
                    aentDDl.Value.Remove(obj);
                }
            }
            if (aentStringData != null && aentStringData.Data == "WLMTF")
            {
                List<entDDLClass> removeList = aentDDl.Value
               .Where(x => new[] { "LFFSC", "RLFJS" }.Contains(x.Constant))
                .ToList();
                foreach (var obj in removeList)
                {
                    aentDDl.Value.Remove(obj);
                }
            }
            if (aentStringData != null && aentStringData.Data == "GOVAN")
            {
                List<entDDLClass> removeList = aentDDl.Value
               .Where(x => new[] { "PRCZR", "MEDCD" }.Contains(x.Constant))
                .ToList();
                foreach (var obj in removeList)
                {
                    aentDDl.Value.Remove(obj);
                }
            }

            return aentDDl;
        }
   

        public static entDDL RemoveOtherPermitType(this entDDL aentDDl, string key)
        {
            if (aentDDl == null || aentDDl.Value == null)
                return new entDDL() { Key = key };

            List<entDDLClass> removeList = aentDDl.Value.Where(x => x.Constant != PermitApplicationConstants.PermitApplicationType.One_year_Less&&
            x.Constant != PermitApplicationConstants.PermitApplicationType.Non_Government &&
            x.Constant != PermitApplicationConstants.PermitApplicationType.Maritine_Fishing &&
            x.Constant != PermitApplicationConstants.PermitApplicationType.Overseas_Employer_or_Employee &&
            x.Constant != PermitApplicationConstants.PermitApplicationType.Three_Years &&
            x.Constant != PermitApplicationConstants.PermitApplicationType.Secondments).ToList();

            foreach (var obj in removeList)
            {
                aentDDl.Value.Remove(obj);
            }

            return aentDDl;
        }

        //public static List<string> GetFileFormats

        public static entDDL GetConfigValuesfromlistForVisitorsVisaSponsership(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList,entStringData aentStringData)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForVisitorsVisaSponsership(aintConfigId, lentconfigValueList, aentStringData));
            return lDDL;
        }

        public static List<entDDLClass> GetConfigValuesfromlistForVisitorsVisaSponsership(int aintConfigId, entconfigValueList lentconfigValueList, entStringData aentStringData)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            if(aentStringData.Data == "VISFR")
            {
                aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == "SELFS"
                 || configid.ConfigConstant == "SPONF" || configid.ConfigConstant == "SPAGN" || configid.ConfigConstant == "SPOAC")).ToList());
            }
            else if(aentStringData.Data == "TOURS")
            {
                aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == "SELFS"
                 || configid.ConfigConstant == "SPONF" || configid.ConfigConstant == "SPAGN" || configid.ConfigConstant == "SPOAC")).ToList());
            }
            else if (aentStringData.Data == "ACCFM")
            {
                aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == "SELFS"|| configid.ConfigConstant == "SPOAC")).ToList());
            }
            else if (aentStringData.Data == "CREWM")
            {

            }
            else if (aentStringData.Data == "BUSMT")
            {
                aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == "SELFS"
                 || configid.ConfigConstant == "SPONF" || configid.ConfigConstant == "SPORG" || configid.ConfigConstant == "SPOAC")).ToList());
            }
            else if (aentStringData.Data == "CONEV")
            {
                aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == "SELFS"
                   || configid.ConfigConstant == "SPAGN")).ToList());
            }
            else if (aentStringData.Data == "INVES")
            {
                aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == "SELFS"
                ||  configid.ConfigConstant == "SPAGN" )).ToList());
            }
            else if (aentStringData.Data == "SPREC")
            {
                aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == "SELFS"
                        || configid.ConfigConstant == "SPAUV" || configid.ConfigConstant == "OTHER")).ToList());
            }
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL GetConfigValuesfromlistForCitizenship(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForCitizenship(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForCitizenship(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.ChildoftheFijiCitizenBelow18Years
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizen || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizen ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.SpouseofaFijiCitizen || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.FormerCitizen || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.Naturalization ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.ReissueofFijiCitizenshipCertificate || configid.ConfigConstant == PermitApplicationConstants.PermitApplicationType.RenunciationofCitizenshipofFiji)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }


        public static entDDL GetConfigValuesfromlistForPIUpliftPermitstep2(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForPIUpliftPermitstep2(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForPIUpliftPermitstep2(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.ToapplyforStudentPermit ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.ToapplyasaCoExtensiveresidenttoanimmediatefamily || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.SpecialPurposeResidentonMedicalGrounds||
                        configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.SpecialPurposeResidentaccompanyingsomeonewhoonSpecial || 
                        //configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.PurposeResidentonMedicalGrounds ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.VisitorpermitforHolidaypurpose || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.VisitorpermitasaShipCrewMember)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }


        public static entDDL GetConfigValuesfromlistForPIUpliftStudyPermitPurpose(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForPIUpliftStudyPermitPurpose(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForPIUpliftStudyPermitPurpose(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.ToapplyforStudentPermit ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.ResearchPermit || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.InternshipPermit)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL GetConfigValuesfromlistForPIUpliftResidentPurpose(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForPIUpliftResidentPurpose(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForPIUpliftResidentPurpose(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.Study_permit_category || 
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.ToapplyasaCoExtensiveresidenttoanimmediatefamily ||configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.SpecialPurposeResidentonMedicalGrounds ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.AccompanyingmemberfortheSpecialpurposetoresideonmedicalgrounds|| configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.OTHER)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL GetConfigValuesfromlistForPIUpliftResidentPurposeoutsideFiji(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForPIUpliftResidentPurposeoutsideFiji(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForPIUpliftResidentPurposeoutsideFiji(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.ResidentYatchee ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.ToapplyasaCoExtensiveresidenttoanimmediatefamily || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.SpecialPurposeResidentonMedicalGrounds ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.AccompanyingmemberfortheSpecialpurposetoresideonmedicalgrounds || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.ResidentonAssuredIncome)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }


        public static entDDL GetConfigValuesfromlistForPermitCategoryPI(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForPermitCategoryPI(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForPermitCategoryPI(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplication.work_permit_category
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Investor_permit_category || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Visitors_Visa_category ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Study_permit_category || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.resident_permit_category || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.exemption_category)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL GetConfigValuesfromlistForPIUpliftPermitCategory(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForPIUpliftPermitCategory(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForPIUpliftPermitCategory(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.work_permit_category
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.Investor_permit_category || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.Visitors_Visa_category ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.Study_permit_category || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.resident_permit_category || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.PI_Uplift.exemption_category)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }


        public static entDDL LoadInterviewSlotTimeBasedOnDate(this entDDL DDL, string Key, string date)
        {
            DDL.Key = Key;
            DDL.Value.AddRange(LoadInterviewSlotTimeBasedOnDate(date));
            return DDL;
        }

        public static List<entDDLClass> LoadInterviewSlotTimeBasedOnDate(string date)
        {
            try
            {
                List<entDDLClass> ilistDDLClass = new List<entDDLClass>();
                DataTable lstdataTable = dlBase.Select
                           (@"select ICV.CONFIG_VALUE_SERIAL_ID,ICV.CONFIG_CONSTANT,ICV.CONFIG_CONST_DESCRIPTION,
IVM.META_DATA_VALUE-count(AFT.INTERVIEW_SLOT_VALUE) as SLOT_LEFT
from itg_config_value ICV with(nolock) 
outer apply(select * from  APP_PERMIT_APPLICATION_RECOMMENDATION_INTERVIEW_SCHEDULE APR with(nolock) where APR.INTERVIEW_SLOT_VALUE=ICV.CONFIG_CONSTANT 
and INTERVIEW_SCHEDULE_DATE=@INTERVIEW_SCHEDULE_DATE)AFT
  outer apply(select META_DATA_VALUE from  itg_config_meta_data with(nolock) where CONFIG_VALUE_SERIAL_ID  in (select CONFIG_VALUE_SERIAL_ID from itg_config_value with(nolock)
  where CONFIG_ID =4083 and CONFIG_CONSTANT ='INSOL'))IVM
WHERE ICV.CONFIG_ID =4082  group by INTERVIEW_SLOT_VALUE,ICV.config_constant,ICV.CONFIG_CONST_DESCRIPTION,ICV.CONFIG_VALUE_SERIAL_ID,IVM.META_DATA_VALUE
order by ICV.CONFIG_VALUE_SERIAL_ID ASC",
                              new string[] { "@INTERVIEW_SCHEDULE_DATE" }, new object[]
                              { date});
                if (lstdataTable != null && lstdataTable.Rows.Count > 0)
                {
                    foreach (DataRow ldataRow in lstdataTable.Rows)
                    {
                        entDDLClass lentDDLClass = new entDDLClass();
                        if (ldataRow["CONFIG_VALUE_SERIAL_ID"] != DBNull.Value)
                        {
                            lentDDLClass.Id = Convert.ToInt64(ldataRow["CONFIG_VALUE_SERIAL_ID"]);
                        }
                        if (ldataRow["CONFIG_CONSTANT"] != DBNull.Value)
                        {
                            lentDDLClass.Constant = Convert.ToString(ldataRow["CONFIG_CONSTANT"]);
                        }
                        if (ldataRow["CONFIG_CONST_DESCRIPTION"] != DBNull.Value)
                        {
                            lentDDLClass.Description = Convert.ToString(ldataRow["CONFIG_CONST_DESCRIPTION"]);
                        }
                        if (ldataRow["SLOT_LEFT"] != DBNull.Value)
                        {
                            lentDDLClass.Code = Convert.ToString(ldataRow["SLOT_LEFT"]);
                        }
                        ilistDDLClass.Add(lentDDLClass);
                    }
                }

                return ilistDDLClass;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static entDDL GetConfigValuesfromlistForImmigrationSearchType(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForImmigrationSearchType(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForImmigrationSearchType(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.PersonalTravelHistory ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.TravelBanInquiries || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.PassportDetails ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.PermitHistory || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.PermitLetterAmendment
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.Others)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL GetConfigValuesfromlistForImmigrationSearchOtherTypes(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForImmigrationSearchOtherTypes(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForImmigrationSearchOtherTypes(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.ConfirmationofFijiCitizenship ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.CalculationforPeriodofResidence || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.RenewalOfIndianPassport ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.CCNFijiCitizenshipCertificateNumber || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.ExemptionbyDescent
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.DirectQualifyforFijiCitizenshipDQ || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.ChildrenBorninFiji
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.NoObjectionLetter || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.ConfirmationofDualCitizenship
            || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.OCIOverseasCitizenofIndia)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }

        public static entDDL GetConfigValuesfromlistForImmigrationSearchOtherSubTypes(this entDDL lDDL, string Key, int aintConfigId, entconfigValueList lentconfigValueList)
        {
            lDDL.Key = Key;
            lDDL.Value.AddRange(GetConfigValuesfromlistForImmigrationSearchOtherSubTypes(aintConfigId, lentconfigValueList));
            return lDDL;
        }
        public static List<entDDLClass> GetConfigValuesfromlistForImmigrationSearchOtherSubTypes(int aintConfigId, entconfigValueList lentconfigValueList)
        {
            entconfigValueList aentconfigValueList = new entconfigValueList();
            aentconfigValueList.IlistConfigValue.AddRange(lentconfigValueList.IlistConfigValue.Where(configid => configid.ConfigId == aintConfigId && (configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.SpouseofFijiCitizenCalculation ||
            configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.ChildofFijiCitizenabove18LateRegistration || configid.ConfigConstant == PermitApplicationConstants.PermitApplication.Immigration_Search.Naturalization)).ToList());
            try
            {
                if (aentconfigValueList.IlistConfigValue != null && aentconfigValueList.IlistConfigValue.Count > 0)
                {
                    return ConvertentConfigValueToentDDLClass(aentconfigValueList.IlistConfigValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return new List<entDDLClass>();
        }
    }
}
