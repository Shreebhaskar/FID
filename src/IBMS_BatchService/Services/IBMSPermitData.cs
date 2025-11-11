using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using Google.Protobuf.Collections;
using IBMSIntegrationEntity;
using IBMSPermitEntity;
using System.Data;
using System.Runtime.Serialization;

namespace IBMS_BatchService
{
    internal static class IBMSPermitData
    {
        internal static busPermitRequestList GetPermitAndApplicationDetails()
        {
            busPermitRequestList lbusPermitRequestList = new busPermitRequestList();
            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_SP_GetPermitDetailsForIBMSbatch", new string[] { }, new object[] { });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0)
                {
                    if (ldataset.Tables[0] is not null && ldataset.Tables[0].Rows is not null && ldataset.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in ldataset.Tables[0].Rows)
                        {
                            try
                            {
                                busPermitRequestData lbusPermitRequestData = GetPermitRequestData(row);
                                if (lbusPermitRequestData != null && !string.IsNullOrWhiteSpace(lbusPermitRequestData.end_point))
                                {
                                    if (lbusPermitRequestData.end_point == IBMSBatchConstants.IBMSBatchConfig.Create_Permit_Application) // for permit application
                                    {
                                        lbusPermitRequestList.ilstPermitApplicationData.Add(lbusPermitRequestData);
                                    }
                                }
                            }
                            catch(Exception e)
                            {
                                ErrorLog.Instance.WriteErrorLog(e);
                            }
                        }
                    }
                    if (ldataset.Tables[1] is not null && ldataset.Tables[1].Rows is not null && ldataset.Tables[1].Rows.Count > 0)
                    {
                        foreach (DataRow row in ldataset.Tables[1].Rows)
                        {
                            try
                            {
                                busPermitRequestData lbusPermitRequestData = GetPermitRequestData(row);
                                if (lbusPermitRequestData != null && !string.IsNullOrWhiteSpace(lbusPermitRequestData.end_point))
                                {
                                    if (lbusPermitRequestData.end_point == IBMSBatchConstants.IBMSBatchConfig.Create_Or_Update_Permit) // for permit
                                    {
                                        lbusPermitRequestList.ilstPermitData.Add(lbusPermitRequestData);
                                    }
                                }
                            }
                            catch(Exception e)
                            {
                                ErrorLog.Instance.WriteErrorLog(e);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }

            return lbusPermitRequestList;
        }

        private static busPermitRequestData GetPermitRequestData(DataRow dr)
        {
            if (dr != null)
            {
                busPermitRequestData lbusPermitRequestData = new busPermitRequestData();
                if (dr["PERMIT_ID"] != DBNull.Value)
                {
                    lbusPermitRequestData.permit_id = Convert.ToInt64(dr["PERMIT_ID"]);
                }
                if (dr["PERMIT_APPLICATION_ID"] != DBNull.Value)
                {
                    lbusPermitRequestData.permit_application_id = Convert.ToInt64(dr["PERMIT_APPLICATION_ID"]);
                }
                if (dr["PERMIT_APPLICATION_NO"] != DBNull.Value)
                {
                    lbusPermitRequestData.permit_application_no = Convert.ToString(dr["PERMIT_APPLICATION_NO"]);
                }
                if (dr["PASSPORT_NO"] != DBNull.Value)
                {
                    lbusPermitRequestData.passport_no = Convert.ToString(dr["PASSPORT_NO"]);
                }
                if (dr["NATIONALITY"] != DBNull.Value)
                {
                    lbusPermitRequestData.nationality = Convert.ToString(dr["NATIONALITY"]);
                }
                if (dr["PASSPORT_EXPIRY_DATE"] != DBNull.Value)
                {
                    lbusPermitRequestData.passport_expiry_date = IBMSBatchUtility.GetIBMSDateFormat(
                       Convert.ToDateTime(dr["PASSPORT_EXPIRY_DATE"]).Date.ToString());
                }
                if (dr["FIRST_NAME"] != DBNull.Value)
                {
                    lbusPermitRequestData.first_name = Convert.ToString(dr["FIRST_NAME"]);
                }
                if (dr["LAST_NAME"] != DBNull.Value)
                {
                    lbusPermitRequestData.last_name = Convert.ToString(dr["LAST_NAME"]);
                }
                if (dr["DATE_OF_BIRTH"] != DBNull.Value)
                {
                    lbusPermitRequestData.date_of_birth = IBMSBatchUtility.GetIBMSDateFormat(
                        Convert.ToDateTime(dr["DATE_OF_BIRTH"]).Date.ToString());
                }
                if (dr["GENDER"] != DBNull.Value)
                {
                    lbusPermitRequestData.gender = Convert.ToString(dr["GENDER"]);
                }
                if (dr["TRANSACTION_TYPE"] != DBNull.Value)
                {
                    lbusPermitRequestData.transaction_type = Convert.ToString(dr["TRANSACTION_TYPE"]);
                }
                if (dr["PERMIT_TYPE"] != DBNull.Value)
                {
                    lbusPermitRequestData.permit_type = Convert.ToString(dr["PERMIT_TYPE"]);
                }
                if (dr["PERMIT_CATEGORY"] != DBNull.Value)
                {
                    lbusPermitRequestData.permit_category = Convert.ToString(dr["PERMIT_CATEGORY"]);
                }
                if (dr["LOCATION_CODE"] != DBNull.Value)
                {
                    lbusPermitRequestData.location_code = Convert.ToString(dr["LOCATION_CODE"]);
                }
                if (dr["START_DATE"] != DBNull.Value)
                {
                    lbusPermitRequestData.start_date = IBMSBatchUtility.GetIBMSDateFormat(
                        Convert.ToDateTime(dr["START_DATE"]).Date.ToString());
                }
                if (dr["END_DATE"] != DBNull.Value)
                {
                    lbusPermitRequestData.end_date = IBMSBatchUtility.GetIBMSDateFormat(
                        Convert.ToDateTime(dr["END_DATE"]).Date.ToString());
                }
                if (dr["STATUS"] != DBNull.Value)
                {
                    lbusPermitRequestData.status = Convert.ToString(dr["STATUS"]);
                }
                if (dr["APPLICANT_TYPE"] != DBNull.Value)
                {
                    lbusPermitRequestData.applicant_type = Convert.ToString(dr["APPLICANT_TYPE"]);
                }
                if (dr["END_POINT"] != DBNull.Value)
                {
                    lbusPermitRequestData.end_point = Convert.ToString(dr["END_POINT"]);
                }
                if (dr["IBMS_PERMIT_REF_NO"] != DBNull.Value)
                {
                    lbusPermitRequestData.ibms_permit_ref_no = Convert.ToString(dr["IBMS_PERMIT_REF_NO"]);
                }
                return lbusPermitRequestData;
            }

            return null;
        }

        internal static busPermitRequestList GetPermitAndApplicationDetailsForExemption()
        {
            busPermitRequestList lbusPermitRequestList = new busPermitRequestList();
            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_SP_GetPermitDetailsForIBMSbatchForExemption", new string[] { }, new object[] { });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0)
                {
                    if (ldataset.Tables[0] is not null && ldataset.Tables[0].Rows is not null && ldataset.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in ldataset.Tables[0].Rows)
                        {
                            try
                            {
                                busPermitRequestData lbusPermitRequestData = GetPermitRequestData(row);
                                if (lbusPermitRequestData != null && !string.IsNullOrWhiteSpace(lbusPermitRequestData.end_point))
                                {
                                    if (lbusPermitRequestData.end_point == IBMSBatchConstants.IBMSBatchConfig.Create_Permit_Application) // for permit application
                                    {
                                        lbusPermitRequestList.ilstPermitApplicationData.Add(lbusPermitRequestData);
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                ErrorLog.Instance.WriteErrorLog(e);
                            }
                        }
                    }
                    if (ldataset.Tables[1] is not null && ldataset.Tables[1].Rows is not null && ldataset.Tables[1].Rows.Count > 0)
                    {
                        foreach (DataRow row in ldataset.Tables[1].Rows)
                        {
                            try
                            {
                                busPermitRequestData lbusPermitRequestData = GetPermitRequestData(row);
                                if (lbusPermitRequestData != null && !string.IsNullOrWhiteSpace(lbusPermitRequestData.end_point))
                                {
                                    if (lbusPermitRequestData.end_point == IBMSBatchConstants.IBMSBatchConfig.Create_Or_Update_Permit) // for permit
                                    {
                                        lbusPermitRequestList.ilstPermitData.Add(lbusPermitRequestData);
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                ErrorLog.Instance.WriteErrorLog(e);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }

            return lbusPermitRequestList;
        }
        //private static RepeatedField<entCreatePermitApplication> GetCreatePermitApplicationData(DataTable dt)
        //{
        //    RepeatedField<entCreatePermitApplication> lstentCreatePermitApplication = new RepeatedField<entCreatePermitApplication>();
        //    if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
        //    {
        //        // Permit application data
        //        foreach (DataRow ldatarow in dt.Rows)
        //        {
        //            entCreatePermitApplication lentCreatePermitApplication = new entCreatePermitApplication();
        //            entCreatePermitInput lentCreatePermitInput = new entCreatePermitInput();
        //            if (ldatarow["DATE_OF_BIRTH"] != DBNull.Value)
        //            {
        //                lentCreatePermitInput.DateOfBirth = IBMSBatchUtility.GetIBMSDateFormat(ldatarow["DATE_OF_BIRTH"].ToString());
        //            }
        //            if (ldatarow["END_DATE"] != DBNull.Value)
        //            {
        //                lentCreatePermitInput.EndDate = IBMSBatchUtility.GetIBMSDateFormat(ldatarow["END_DATE"].ToString());
        //            }
        //            if (ldatarow["FIRST_NAME"] != DBNull.Value)
        //                lentCreatePermitInput.FirstName = Convert.ToString(ldatarow["FIRST_NAME"]);
        //            if (ldatarow["GENDER_VALUE"] != DBNull.Value)
        //                lentCreatePermitInput.Gender = Convert.ToString(ldatarow["GENDER_VALUE"]);
        //            if (ldatarow["LAST_NAME"] != DBNull.Value)
        //                lentCreatePermitInput.LastName = Convert.ToString(ldatarow["LAST_NAME"]);
        //            if (ldatarow["LOCATION_CODE"] != DBNull.Value)
        //                lentCreatePermitInput.LocationCode = Convert.ToString(ldatarow["LOCATION_CODE"]);
        //            if (ldatarow["NATIONALITY_VALUE"] != DBNull.Value)
        //                lentCreatePermitInput.Nationality = Convert.ToString(ldatarow["NATIONALITY_VALUE"]);

        //            if (ldatarow["PASSPORT_EXPIRY_DATE"] != DBNull.Value)
        //            {
        //                lentCreatePermitInput.PassportExpiryDate = IBMSBatchUtility.GetIBMSDateFormat(ldatarow["PASSPORT_EXPIRY_DATE"].ToString());
        //            }

        //            if (ldatarow["PASSPORT_NUMBER"] != DBNull.Value)
        //                lentCreatePermitInput.PassportNo = Convert.ToString(ldatarow["PASSPORT_NUMBER"]);
        //            if (ldatarow["PERMIT_TYPE_VALUE"] != DBNull.Value)
        //                lentCreatePermitInput.PermitType = Convert.ToString(ldatarow["PERMIT_TYPE_VALUE"]);
        //            if (ldatarow["PERMIT_CATEGORY_VALUE"] != DBNull.Value)
        //                lentCreatePermitInput.PermitCategory = Convert.ToString(ldatarow["PERMIT_CATEGORY_VALUE"]);

        //            if (ldatarow["START_DATE"] != DBNull.Value)
        //            {
        //                lentCreatePermitInput.StartDate = IBMSBatchUtility.GetIBMSDateFormat(ldatarow["START_DATE"].ToString());
        //                if (ldatarow["APPLYING_PERIOD"] != DBNull.Value)
        //                {
        //                    lentCreatePermitApplication.ApplyingPeriod = Convert.ToInt32(ldatarow["APPLYING_PERIOD"]);
        //                }
        //                if (lentCreatePermitApplication.ApplyingPeriod <= 0)
        //                {
        //                    lentCreatePermitApplication.ApplyingPeriod = 1;
        //                }

        //                DateTime startDate = Convert.ToDateTime(ldatarow["START_DATE"]);

        //                DateTime endDate = startDate.AddYears(lentCreatePermitApplication.ApplyingPeriod).AddMilliseconds(-1);
        //                lentCreatePermitInput.EndDate = IBMSBatchUtility.GetIBMSDateFormat(endDate.ToString());
        //            }

        //            if (ldatarow["STATUS"] != DBNull.Value)
        //                lentCreatePermitInput.Status = Convert.ToString(ldatarow["STATUS"]);
        //            if (ldatarow["TRANSACTION_TYPE"] != DBNull.Value)
        //                lentCreatePermitInput.TransactionType = Convert.ToString(ldatarow["TRANSACTION_TYPE"]);

        //            if (ldatarow["PERMIT_APPLICATION_ID"] != DBNull.Value)
        //                lentCreatePermitApplication.PermitApplicationId = Convert.ToInt64(ldatarow["PERMIT_APPLICATION_ID"]);

        //            lentCreatePermitApplication.IentCreatePermitInput = lentCreatePermitInput;

        //            lstentCreatePermitApplication.Add(lentCreatePermitApplication);
        //        }
        //    }
        //    return lstentCreatePermitApplication;
        //}
        //private static RepeatedField<entCreateOrUpdatePermit> GetPermitData(DataTable dt)
        //{
        //    RepeatedField<entCreateOrUpdatePermit> lstentCreateOrUpdatePermit = new RepeatedField<entCreateOrUpdatePermit>();
        //    if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
        //    {
        //        // Permit data
        //        foreach (DataRow ldatarow in dt.Rows)
        //        {
        //            entCreateOrUpdatePermit lentCreateOrUpdatePermit = new entCreateOrUpdatePermit();
        //            entUpdatePermit lentUpdatePermit = new entUpdatePermit();

        //            if (ldatarow["DATE_OF_BIRTH"] != DBNull.Value)
        //            {
        //                lentUpdatePermit.DateOfBirth = IBMSBatchUtility.GetIBMSDateFormat(ldatarow["DATE_OF_BIRTH"].ToString());
        //            }

        //            if (ldatarow["END_DATE"] != DBNull.Value)
        //            {
        //                lentUpdatePermit.EndDate = IBMSBatchUtility.GetIBMSDateFormat(ldatarow["END_DATE"].ToString());
        //            }

        //            if (ldatarow["FIRST_NAME"] != DBNull.Value)
        //                lentUpdatePermit.FirstName = Convert.ToString(ldatarow["FIRST_NAME"]);
        //            if (ldatarow["GENDER_VALUE"] != DBNull.Value)
        //                lentUpdatePermit.Gender = Convert.ToString(ldatarow["GENDER_VALUE"]);
        //            if (ldatarow["LAST_NAME"] != DBNull.Value)
        //                lentUpdatePermit.LastName = Convert.ToString(ldatarow["LAST_NAME"]);
        //            if (ldatarow["NATIONALITY_VALUE"] != DBNull.Value)
        //                lentUpdatePermit.Nationality = Convert.ToString(ldatarow["NATIONALITY_VALUE"]);
        //            if (ldatarow["PASSPORT_EXPIRY_DATE"] != DBNull.Value)
        //            {
        //                lentUpdatePermit.PassportExpiryDate = IBMSBatchUtility.GetIBMSDateFormat(ldatarow["PASSPORT_EXPIRY_DATE"].ToString());
        //            }

        //            if (ldatarow["PASSPORT_NUMBER"] != DBNull.Value)
        //                lentUpdatePermit.PassportNo = Convert.ToString(ldatarow["PASSPORT_NUMBER"]);
        //            if (ldatarow["PERMIT_NUMBER"] != DBNull.Value)
        //                lentUpdatePermit.PermitNo = Convert.ToString(ldatarow["PERMIT_NUMBER"]);
        //            if (ldatarow["PERMIT_TYPE_VALUE"] != DBNull.Value)
        //                lentUpdatePermit.PermitType = Convert.ToString(ldatarow["PERMIT_TYPE_VALUE"]);
        //            if (ldatarow["START_DATE"] != DBNull.Value)
        //            {
        //                lentUpdatePermit.StartDate = IBMSBatchUtility.GetIBMSDateFormat(ldatarow["START_DATE"].ToString());
        //            }

        //            if (ldatarow["STATUS"] != DBNull.Value)
        //                lentUpdatePermit.Status = Convert.ToString(ldatarow["STATUS"]);

        //            if (ldatarow["PERMIT_ID"] != DBNull.Value)
        //                lentCreateOrUpdatePermit.PermitId = Convert.ToInt64(ldatarow["PERMIT_ID"]);

        //            lentCreateOrUpdatePermit.IentUpdatePermit = lentUpdatePermit;

        //            lstentCreateOrUpdatePermit.Add(lentCreateOrUpdatePermit);
        //        }
        //    }

        //    return lstentCreateOrUpdatePermit;
        //}

        internal static void UpdateIBMSDataIntoPermitAndPermitApplication(long pId, long pAppId, string endPointName, string ibmsPermitRefNo, string ibmsResponse, string hasError,string ibmsRequestData)
        {
            if (pId <= 0 || string.IsNullOrWhiteSpace(endPointName) || string.IsNullOrWhiteSpace(ibmsResponse))
                return;

            try
            {
                if (string.IsNullOrWhiteSpace(ibmsRequestData))
                    ibmsRequestData = string.Empty;

                DBInfo.iDBInfo.BeginTransaction();

                dlBase.SelectSP(IBMSBatchConstants.Const_Sp_Name.App_Sp_UpdateIBMSDataIntoPermitAndPermitApplication,
                    new string[] { "@pId", "@pAppId", "@endPointName", "@ibmsPermitRefNo", "@ibmsResponse", "@hasError", "@ibmsRequest" },
                    new object[] { pId, pAppId, endPointName, ibmsPermitRefNo, ibmsResponse, hasError, ibmsRequestData });

                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                DBInfo.iDBInfo.RollbackTransaction();

                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        internal static void UpdateIBMSDataIntoPermitAndPermitApplicationForExemption(long pId, long pAppId, string endPointName, string ibmsPermitRefNo, string ibmsResponse, string hasError, string ibmsRequestData)
        {
            if (pId <= 0 || string.IsNullOrWhiteSpace(endPointName) || string.IsNullOrWhiteSpace(ibmsResponse))
                return;

            try
            {
                if (string.IsNullOrWhiteSpace(ibmsRequestData))
                    ibmsRequestData = string.Empty;

                DBInfo.iDBInfo.BeginTransaction();

                dlBase.SelectSP(IBMSBatchConstants.Const_Sp_Name.App_Sp_UpdateIBMSDataIntoPermitAndPermitApplicationForExemption,
                    new string[] { "@pId", "@pAppId", "@endPointName", "@ibmsPermitRefNo", "@ibmsResponse", "@hasError", "@ibmsRequest" },
                    new object[] { pId, pAppId, endPointName, ibmsPermitRefNo, ibmsResponse, hasError, ibmsRequestData });

                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                DBInfo.iDBInfo.RollbackTransaction();

                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        internal static void UpdateIBMSDataIntoPermitAndPermitApplicationForExemptionstatusChange(long pId, long pAppId, string endPointName, string ibmsPermitRefNo, string ibmsResponse, string hasError, string ibmsRequestData,string statusvalue)
        {
            if (pId <= 0 || string.IsNullOrWhiteSpace(endPointName) || string.IsNullOrWhiteSpace(ibmsResponse))
                return;

            try
            {
                if (string.IsNullOrWhiteSpace(ibmsRequestData))
                    ibmsRequestData = string.Empty;

                DBInfo.iDBInfo.BeginTransaction();

                dlBase.SelectSP(IBMSBatchConstants.Const_Sp_Name.App_Sp_UpdateIBMSDataIntoPermitAndPermitApplicationForExemptionStatuschanges,
                    new string[] { "@pId", "@pAppId", "@endPointName", "@ibmsPermitRefNo", "@ibmsResponse", "@hasError", "@ibmsRequest", "@statusvalue" },
                    new object[] { pId, pAppId, endPointName, ibmsPermitRefNo, ibmsResponse, hasError, ibmsRequestData, statusvalue });

                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                DBInfo.iDBInfo.RollbackTransaction();

                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        internal static busPermitRequestList GetExemptionAndApplicationDetails()
        {
            busPermitRequestList lbusPermitRequestList = new busPermitRequestList();
            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_SP_GetPermitDetailsForIBMSbatchToChangeStatus", new string[] { }, new object[] { });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0)
                {
                    if (ldataset.Tables[0] is not null && ldataset.Tables[0].Rows is not null && ldataset.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in ldataset.Tables[0].Rows)
                        {
                            try
                            {
                                busPermitRequestData lbusPermitRequestData = GetPermitRequestData(row);
                                if (lbusPermitRequestData != null && !string.IsNullOrWhiteSpace(lbusPermitRequestData.end_point))
                                {
                                    if (lbusPermitRequestData.end_point == IBMSBatchConstants.IBMSBatchConfig.Create_Or_Update_Permit) // for permit
                                    {
                                        lbusPermitRequestList.ilstPermitData.Add(lbusPermitRequestData);
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                ErrorLog.Instance.WriteErrorLog(e);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }

            return lbusPermitRequestList;
        }

    }

    internal class busPermitRequestData
    {
        [DataMember]
        public long permit_id { get; set; }
        [DataMember]
        public long permit_application_id { get; set; }
        [DataMember]
        public string permit_application_no { get; set; }
        [DataMember]
        public string passport_no { get; set; }
        [DataMember]
        public string nationality { get; set; }
        [DataMember]
        public string passport_expiry_date { get; set; }
        [DataMember]
        public string first_name { get; set; }
        [DataMember]
        public string last_name { get; set; }

        [DataMember]
        public string date_of_birth { get; set; }
        [DataMember]
        public string gender { get; set; }
        [DataMember]
        public string transaction_type { get; set; }
        [DataMember]
        public string permit_type { get; set; }

        [DataMember]
        public string permit_category { get; set; }
        [DataMember]
        public string location_code { get; set; }
        [DataMember]
        public string start_date { get; set; }
        [DataMember]
        public string end_date { get; set; }

        [DataMember]
        public string status { get; set; }
        [DataMember]
        public string applicant_type { get; set; }
        [DataMember]
        public string end_point { get; set; }
        [DataMember]
        public string ibms_permit_ref_no { get; set; }
    }
    internal class busPermitRequestList
    {
        public busPermitRequestList()
        {
            ilstPermitApplicationData = new List<busPermitRequestData>();
            ilstPermitData = new List<busPermitRequestData>();
        }
        [DataMember]
        public List<busPermitRequestData> ilstPermitApplicationData { get; set; }
        [DataMember]
        public List<busPermitRequestData> ilstPermitData { get; set; }
    }

}
