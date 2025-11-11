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
    public class blWorkPermitApplicationGroup : blBase
    {
        public blWorkPermitApplicationGroup(busWorkPermitApplicationGroup abusWorkPermitApplicationGroup) : base(abusWorkPermitApplicationGroup)
        {
            ibusWorkPermitApplicationGroup = abusWorkPermitApplicationGroup;
            iDLBase = new dlBase(abusWorkPermitApplicationGroup.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationGroup ibusWorkPermitApplicationGroup { get; private set; }

        private void AddWorkPermitApplicationGroupSetErrorMsg(int aMessageNo, string ParameterValue = null)
        {
            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                luMessage.errorMsgType = messageType.Error;
                if (ibusWorkPermitApplicationGroup.errorMsgList == null)
                    ibusWorkPermitApplicationGroup.errorMsgList = new List<uMessage>();
                if (!string.IsNullOrEmpty(ParameterValue))
                {
                    if (luMessage.errorMsg.Contains("{0}"))
                    {
                        luMessage.errorMsg = string.Format(luMessage.errorMsg, ParameterValue);
                    }
                }
                ibusWorkPermitApplicationGroup.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void LoadWorkPermitApplicationGroup()
        {
            try
            {
                cdoWorkPermitApplicationGroup lcdoWorkPermitApplicationGroup = dlBase.Select<cdoWorkPermitApplicationGroup>(new string[]
                { "GROUP_REF_NO" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationGroup.idoBase.group_ref_no }).FirstOrDefault() ;

                if(lcdoWorkPermitApplicationGroup != null)
                {
                    ibusWorkPermitApplicationGroup.idoBase = lcdoWorkPermitApplicationGroup;
                }
                else
                {
                    AddWorkPermitApplicationGroupSetErrorMsg(3540);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveWorkPermitApplicationGroup()
        {
            try
            {
                if(ibusWorkPermitApplicationGroup != null && ibusWorkPermitApplicationGroup.idoBase != null)
                {
                    if (string.IsNullOrEmpty(ibusWorkPermitApplicationGroup.idoBase.group_ref_no))
                    {
                        ibusWorkPermitApplicationGroup.idoBase.group_ref_no = GenerateWorkPermitApplicationGroupRefNO();
                        ibusWorkPermitApplicationGroup.idoBase.status_value = MasterConstants.common.ActiveStatus;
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
        private string GenerateWorkPermitApplicationGroupRefNO()
        {
            _RefNoNoLocks = new object();
            string ref_no = string.Empty;
            try
            {
                lock (_RefNoNoLocks)
                {
                    DataSet dt = dlBase.SelectSP("APP_SP_GenerateWorkPermitGroupRefNo", new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                                  new object[] { PermitApplicationConstants.ReferenceNoConst.RefNo_Config_ID, PermitApplicationConstants.ReferenceNoConst.work_permit_group_refno_config_constatnt, PermitApplicationConstants.ReferenceNoConst.work_permit_group_refno_config_metaData });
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
