using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;

namespace ApplicationConstants
{
    public static class ResidentPermitBatchConstants
    {
        public static class ResidentConstants
        {
            public const int report_type_id = 4001;
            public const int uploaded_document_status_id = 5501;
            public const int nationality_id = 1006;

            public static class RequestType
            {
                public const int report_type_id = 4001;
                public const string report_type_normal = "NRML";
                public const string report_type_urgent = "URGNT";
            }

            public static class UploadDocumentStatus
            {
                public const int Upload_Document_Status_id = 5501;
                public const string PENDING = "PNDNG";
                public const string UPLOADED = "UPLOD";
                public const string INCORRECT = "INCRT";
                public const string REUPLOADED = "REUPL";
            }
        }

        public static class ResidentConstantssearch
        {
            public const string APPLICANT_NAME = "applicantName";
            public const string APPLICANT_PASSPORT_NO = "applicantPassportNo";
            public const string APPLICANT_DATE_OF_BIRTH = "applicantDateOfBirth";
            public const string NATIONALITY_VALUE = "nationalityDescription";
            public const string UPLOADED_DOCUMENT_STATUS_VALUE = "documentStatusDescription";
        }

        public static List<T> GetConfigValuesById<T>(long configId = 0)
        {
            if (configId <= 0)
                return null;

            return dlBase.Select<T>(new string[] { "CONFIG_ID" }, new string[] { "=" },
                new object[] { configId }).ToList();
        }

        public static cdoConfigValue GetConfigValueByIdAndConfigConstant(int configId = 0, string configConstant = "")
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant))
                return null;

            return dlBase.Select<cdoConfigValue>(new string[] { "CONFIG_ID", "CONFIG_CONSTANT" }, new string[] { "=", "=" },
                new object[] { configId, configConstant }).FirstOrDefault();
        }
        public static string GetConfigValueDescription(int configId = 0, string configConstant = "")
        {
            if (configId == 0 || string.IsNullOrWhiteSpace(configConstant))
                return string.Empty;

            return (GetConfigValueByIdAndConfigConstant(configId, configConstant)).config_const_description ?? string.Empty;
        }
        //public static string GetConfigValueDescription(string configConstant, List<cdoConfigValue> ilstcdoConfigValue)
        //{
        //    if (string.IsNullOrWhiteSpace(configConstant))
        //        return string.Empty;

        //    if (ilstcdoConfigValue != null && ilstcdoConfigValue.Count > 0)
        //    {
        //        cdoConfigValue lcdoConfigValue = ilstcdoConfigValue.Where(cvd => cvd.config_constant == configConstant).FirstOrDefault();
        //        if (lcdoConfigValue != null && !string.IsNullOrEmpty(lcdoConfigValue.config_const_description))
        //        {
        //            return lcdoConfigValue.config_const_description;
        //        }
        //    }
        //    return string.Empty;
        //}
        //public static long GetConfigValueSerialIdByIdAndConstant(int configId, string configConstant)
        //{
        //    if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant))
        //        return 0;

        //    cdoConfigValue lcdoConfigValue = GetConfigValueByIdAndConfigConstant(configId, configConstant);

        //    if (lcdoConfigValue != null)
        //        return lcdoConfigValue.config_value_serial_id;
        //    else
        //        return 0;
        //}

        public static List<cdoConfigMetaData> GetConfigMetaDatasByConfigValueSerialId(long configValueSerialId = 0)
        {
            if (configValueSerialId <= 0)
                return null;
            return dlBase.Select<cdoConfigMetaData>(new string[] { "CONFIG_VALUE_SERIAL_ID" }, new string[] { "=" },
                new object[] { configValueSerialId }).ToList();
        }
        //public static List<cdoConfigMetaData> GetConfigMetaDatasByConfigIdAndConstant(int configId, string configConstant)
        //{
        //    if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant))
        //        return null;

        //    long configValueSerialId = GetConfigValueSerialIdByIdAndConstant(configId, configConstant);
        //    if (configValueSerialId > 0)
        //    {
        //        return GetConfigMetaDatasByConfigValueSerialId(configValueSerialId);
        //    }

        //    return null;
        //}
        //public static string GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(int configId, string configConstant, string metaDataName)
        //{
        //    if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant) || string.IsNullOrWhiteSpace(metaDataName))
        //        return string.Empty;

        //    List<cdoConfigMetaData> lstcdoConfigMetaData = GetConfigMetaDatasByConfigIdAndConstant(configId, configConstant);
        //    if (lstcdoConfigMetaData != null && lstcdoConfigMetaData.Count > 0)
        //    {
        //        cdoConfigMetaData lcdoConfigMetaData = lstcdoConfigMetaData.Where(cvd => cvd.meta_data_name == metaDataName).FirstOrDefault();
        //        if (lcdoConfigMetaData != null && !string.IsNullOrEmpty(lcdoConfigMetaData.meta_data_value))
        //        {
        //            return lcdoConfigMetaData.meta_data_value;
        //        }
        //    }
        //    return string.Empty;
        //}

        //public static string GetMetadataValueBasedOnMetadataName(string metaDataName, List<cdoConfigMetaData> lstcdoConfigMetaData)
        //{
        //    if (string.IsNullOrWhiteSpace(metaDataName))
        //        return string.Empty;

        //    if (lstcdoConfigMetaData != null && lstcdoConfigMetaData.Count > 0)
        //    {
        //        cdoConfigMetaData lcdoConfigMetaData = lstcdoConfigMetaData.Where(cvd => cvd.meta_data_name == metaDataName).FirstOrDefault();
        //        if (lcdoConfigMetaData != null && !string.IsNullOrEmpty(lcdoConfigMetaData.meta_data_value))
        //        {
        //            return lcdoConfigMetaData.meta_data_value;
        //        }
        //    }
        //    return string.Empty;
        //}
    }
}
