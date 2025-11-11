using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blVisitorsVisaApplicationGroup : blBase
    {
        public blVisitorsVisaApplicationGroup(busVisitorsVisaApplicationGroup abusVisitorsVisaApplicationGroup) : base(abusVisitorsVisaApplicationGroup)
        {
            ibusVisitorsVisaApplicationGroup = abusVisitorsVisaApplicationGroup;
            iDLBase = new dlBase(abusVisitorsVisaApplicationGroup.idoBase);
        }

        [DataMember]
        public busVisitorsVisaApplicationGroup ibusVisitorsVisaApplicationGroup { get; private set; }

        private void AddVisitorsVisaApplicationGroupSetErrorMsg(int aMessageNo, string ParameterValue = null)
        {
            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                luMessage.errorMsgType = messageType.Error;
                if (ibusVisitorsVisaApplicationGroup.errorMsgList == null)
                    ibusVisitorsVisaApplicationGroup.errorMsgList = new List<uMessage>();
                if (!string.IsNullOrEmpty(ParameterValue))
                {
                    if (luMessage.errorMsg.Contains("{0}"))
                    {
                        luMessage.errorMsg = string.Format(luMessage.errorMsg, ParameterValue);
                    }
                }
                ibusVisitorsVisaApplicationGroup.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void LoadVisitorsVisaGroup()
        {
            try
            {
                cdoVisitorsVisaApplicationGroup lcdoVisitorsVisaApplicationGroup = dlBase.Select<cdoVisitorsVisaApplicationGroup>(new string[]
                { "VISITORS_VISA_GROUP_REF_NO" }, new string[] { "=" }, new object[] { ibusVisitorsVisaApplicationGroup.idoBase.visitors_visa_group_ref_no }).FirstOrDefault() ;

                if(lcdoVisitorsVisaApplicationGroup != null)
                {
                    ibusVisitorsVisaApplicationGroup.idoBase = lcdoVisitorsVisaApplicationGroup;
                }
                else
                {
                    AddVisitorsVisaApplicationGroupSetErrorMsg(3540);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveVisitorsVisaGroup()
        {
            try
            {
                if(ibusVisitorsVisaApplicationGroup != null && ibusVisitorsVisaApplicationGroup.idoBase != null)
                {
                    if (string.IsNullOrEmpty(ibusVisitorsVisaApplicationGroup.idoBase.visitors_visa_group_ref_no))
                    {
                        ibusVisitorsVisaApplicationGroup.idoBase.visitors_visa_group_ref_no = GenerateVisitorsVisaApplicationGroupRefNO();
                        ibusVisitorsVisaApplicationGroup.idoBase.status_value = "ACTIV";
                    }                    
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        static object _RefNoNoLocks = new object();
        private string GenerateVisitorsVisaApplicationGroupRefNO()
        {
            _RefNoNoLocks = new object();
            string ref_no = string.Empty;
            try
            {
                lock (_RefNoNoLocks)
                {
                    DataSet dt = dlBase.SelectSP("APP_SP_GenerateVisitorsVisaGroupRefNo", new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                                  new object[] { PaymentConstants.Receipt.Config.RefNo_Config_ID, "GREFN", "VisitorsVisaGroupRefNo" });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ref_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ref_no;
        }
    }
}
