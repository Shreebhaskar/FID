using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using DMSRestAPIIntegration;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.SecurityServices;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.ServiceLogic;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Master.BusinessLogic
{
    public static class MasterUtility
    {
        public static entDDL LoadAllEnaledDocumentfromConfig(long ConfigId)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                if (ConfigId>0)
                {
                    DataSet lDataSet = dlBase.SelectSP("APP_SP_GetAllEnabledDocumentfromConfig", new string[] { "@Confid_Id" }, new object[] { ConfigId });

                    if(lDataSet != null && lDataSet.Tables.Count>0)
                    {
                        if (lDataSet.Tables[0]!= null && lDataSet.Tables[0].Rows.Count>0)
                        {
                            foreach(DataRow rw in lDataSet.Tables[0].Rows)
                            {
                                entDDLClass lentDDLClass = new entDDLClass();

                                if (rw["CONFIG_ID"] != DBNull.Value)
                                {
                                    lentDDLClass.Id = Convert.ToInt64(rw["CONFIG_ID"]);
                                }
                                if (rw["CONFIG_CONSTANT"] != DBNull.Value)
                                {
                                    lentDDLClass.Constant = Convert.ToString(rw["CONFIG_CONSTANT"]);
                                }
                                if (rw["CONFIG_CONST_DESCRIPTION"] != DBNull.Value)
                                {
                                    lentDDLClass.Description = Convert.ToString(rw["CONFIG_CONST_DESCRIPTION"]);
                                }

                                if (rw["Is_Manadatory"] != DBNull.Value)
                                {
                                    lentDDLClass.Code = Convert.ToString(rw["Is_Manadatory"]);
                                }

                                if (rw["ForForeignShareHolder"] != DBNull.Value)
                                {
                                    lentDDLClass.Stritemtype = Convert.ToString(rw["ForForeignShareHolder"]);
                                }

                                if (rw["ToolTip"] != DBNull.Value)
                                {
                                    lentDDLClass.Name = Convert.ToString(rw["ToolTip"]);
                                }

                                lentDDL.Value.Add(lentDDLClass);
                            }
                        }
                    }
                }
                return lentDDL;
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static entStringData3 GetDataFromURLforOTPandPassword(entStringData3 aEncodeString3)
        {
            try
            {
                entStringData3 lDecodedString3 = new entStringData3();
                if (aEncodeString3 != null)
                {
                    if(!string.IsNullOrWhiteSpace( aEncodeString3.Data1))
                    {
                        string data = HttpUtility.UrlDecode(aEncodeString3.Data1);
                        lDecodedString3.Data1 = AESEncryption.AESDecrypt22(data);
                    }

                    if (!string.IsNullOrWhiteSpace(aEncodeString3.Data2))
                    {
                        string data = HttpUtility.UrlDecode(aEncodeString3.Data2);
                        lDecodedString3.Data2 = AESEncryption.AESDecrypt22(data);
                    }

                    if (!string.IsNullOrWhiteSpace(aEncodeString3.Data3))
                    {
                        string data = HttpUtility.UrlDecode(aEncodeString3.Data3);
                        lDecodedString3.Data3 = AESEncryption.AESDecrypt22(data);
                    }
                }

                return lDecodedString3;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static  string ValidateGoogleCaptcha(string Response)
        {
            string Res = string.Empty;
            try
            {
                srvMasterService lsrvMasterService = new srvMasterService();
                 // bool ibbolRes =   lsrvMasterService.ValidateRecaptcha(Response);
                  //bool ibbolRes =  await lsrvMasterService.ValidateRecaptchaHTTP(Response);
                  bool ibbolRes =  lsrvMasterService.ValidateRecaptcha(Response);

                if(!ibbolRes)
                {
                    Res = "reCAPTCHA verification failed.";
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return Res;
        }

        public static DataSet LoadConfigsandMetadataListfromConfigId(int ConfidId)
        {
            try
            {
                DataSet ldtset = dlBase.SelectSP("APP_ITG_SP_LOADCONFIGSANDMETADATALISTFROMCONFIG", new string[] { "@ConfidId" }, new object[] { ConfidId });

                return ldtset;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static bool ValidateDocumentExpiryDate(DateTime ExpriryDate, string ExpiryDaysConig)
        {
            try
            {
                int Expirydays = 0;
                int.TryParse(ExpiryDaysConig, out Expirydays);

                if(Expirydays==0)
                {
                    return true;
                }

                DateTime EligileExpiryDate = DateTime.Today.AddDays(Expirydays);
                if (ExpriryDate.Date < EligileExpiryDate.Date)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return false;
        }
    }
}



