using Galaxy.BaseObjectLogics;
using System.Data;
using Galaxy.Common;

namespace ExemptionBatchService
{
    public class ExemptionBatchService
    {
        public void ExecuteExemptionAppicationBatchProcess()
        {
            try
            {

                //ChangeStatusBasedonPrincipleApplicantNoByapplicationNo();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        //internal static busPermitRequestList GetPermitAndApplicationDetails()
        //{
        //    busPermitRequestList lbusPermitRequestList = new busPermitRequestList();
        //    try
        //    {
        //        DataSet ldataset = dlBase.SelectSP("APP_SP_GetPermitDetailsForIBMSbatch", new string[] { }, new object[] { });

        //        if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0)
        //        {
        //            if (ldataset.Tables[0] is not null && ldataset.Tables[0].Rows is not null && ldataset.Tables[0].Rows.Count > 0)
        //            {
        //                foreach (DataRow row in ldataset.Tables[0].Rows)
        //                {
        //                    try
        //                    {
        //                        busPermitRequestData lbusPermitRequestData = GetPermitRequestData(row);
        //                        if (lbusPermitRequestData != null && !string.IsNullOrWhiteSpace(lbusPermitRequestData.end_point))
        //                        {
        //                            if (lbusPermitRequestData.end_point == IBMSBatchConstants.IBMSBatchConfig.Create_Permit_Application) // for permit application
        //                            {
        //                                lbusPermitRequestList.ilstPermitApplicationData.Add(lbusPermitRequestData);
        //                            }
        //                        }
        //                    }
        //                    catch (Exception e)
        //                    {
        //                        ErrorLog.Instance.WriteErrorLog(e);
        //                    }
        //                }
        //            }
        //            if (ldataset.Tables[1] is not null && ldataset.Tables[1].Rows is not null && ldataset.Tables[1].Rows.Count > 0)
        //            {
        //                foreach (DataRow row in ldataset.Tables[1].Rows)
        //                {
        //                    try
        //                    {
        //                        busPermitRequestData lbusPermitRequestData = GetPermitRequestData(row);
        //                        if (lbusPermitRequestData != null && !string.IsNullOrWhiteSpace(lbusPermitRequestData.end_point))
        //                        {
        //                            if (lbusPermitRequestData.end_point == IBMSBatchConstants.IBMSBatchConfig.Create_Or_Update_Permit) // for permit
        //                            {
        //                                lbusPermitRequestList.ilstPermitData.Add(lbusPermitRequestData);
        //                            }
        //                        }
        //                    }
        //                    catch (Exception e)
        //                    {
        //                        ErrorLog.Instance.WriteErrorLog(e);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(e);
        //    }

        //    return lbusPermitRequestList;
        //}

        //private static busPermitRequestData GetPermitRequestData(DataRow dr)
        //{
        //    if (dr != null)
        //    {
        //        busPermitRequestData lbusPermitRequestData = new busPermitRequestData();
        //        if (dr["PERMIT_ID"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.permit_id = Convert.ToInt64(dr["PERMIT_ID"]);
        //        }
        //        if (dr["PERMIT_APPLICATION_ID"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.permit_application_id = Convert.ToInt64(dr["PERMIT_APPLICATION_ID"]);
        //        }
        //        if (dr["PERMIT_APPLICATION_NO"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.permit_application_no = Convert.ToString(dr["PERMIT_APPLICATION_NO"]);
        //        }
        //        if (dr["PASSPORT_NO"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.passport_no = Convert.ToString(dr["PASSPORT_NO"]);
        //        }
        //        if (dr["NATIONALITY"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.nationality = Convert.ToString(dr["NATIONALITY"]);
        //        }
        //        if (dr["PASSPORT_EXPIRY_DATE"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.passport_expiry_date =  Convert.ToDateTime(dr["PASSPORT_EXPIRY_DATE"]).Date.ToString();
        //        }
        //        if (dr["FIRST_NAME"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.first_name = Convert.ToString(dr["FIRST_NAME"]);
        //        }
        //        if (dr["LAST_NAME"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.last_name = Convert.ToString(dr["LAST_NAME"]);
        //        }
        //        if (dr["DATE_OF_BIRTH"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.date_of_birth =Convert.ToDateTime(dr["DATE_OF_BIRTH"]).Date.ToString();
        //        }
        //        if (dr["GENDER"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.gender = Convert.ToString(dr["GENDER"]);
        //        }
        //        if (dr["TRANSACTION_TYPE"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.transaction_type = Convert.ToString(dr["TRANSACTION_TYPE"]);
        //        }
        //        if (dr["PERMIT_TYPE"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.permit_type = Convert.ToString(dr["PERMIT_TYPE"]);
        //        }
        //        if (dr["PERMIT_CATEGORY"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.permit_category = Convert.ToString(dr["PERMIT_CATEGORY"]);
        //        }
        //        if (dr["LOCATION_CODE"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.location_code = Convert.ToString(dr["LOCATION_CODE"]);
        //        }
        //        if (dr["START_DATE"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.start_date = Convert.ToDateTime(dr["START_DATE"]).Date.ToString();
        //        }
        //        if (dr["END_DATE"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.end_date =  Convert.ToDateTime(dr["END_DATE"]).Date.ToString();
        //        }
        //        if (dr["STATUS"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.status = Convert.ToString(dr["STATUS"]);
        //        }
        //        if (dr["APPLICANT_TYPE"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.applicant_type = Convert.ToString(dr["APPLICANT_TYPE"]);
        //        }
        //        if (dr["END_POINT"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.end_point = Convert.ToString(dr["END_POINT"]);
        //        }
        //        if (dr["IBMS_PERMIT_REF_NO"] != DBNull.Value)
        //        {
        //            lbusPermitRequestData.ibms_permit_ref_no = Convert.ToString(dr["IBMS_PERMIT_REF_NO"]);
        //        }
        //        return lbusPermitRequestData;
        //    }

        //    return null;
        //}

    }
}
