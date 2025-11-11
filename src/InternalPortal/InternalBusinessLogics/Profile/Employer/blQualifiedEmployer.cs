using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    public class blQualifiedEmployer :blBase
    {
        public busQualifiedEmployer ibusQualifiedEmployer {  get; set; }

        public blQualifiedEmployer (busQualifiedEmployer abusQualifiedEmployer):base (abusQualifiedEmployer)
        {
            ibusQualifiedEmployer = abusQualifiedEmployer;
            iDLBase = new dlBase(abusQualifiedEmployer.idoBase);

        }

        public void CreateNewQualifiedEmployer()
        {
            try
            {
                ibusQualifiedEmployer.idoBase.status_value = EmployerConstants.QualifiedEmployer.active_status_value;
            }
            catch (Exception ex) 
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public override busBase BeforeSave()
        {
            return base.BeforeSave();
        }
        public void SaveQualifiedEmployer()
        {
            ibusQualifiedEmployer.errorMsgList = new List<uMessage>();
            try
            {
                if(ibusQualifiedEmployer.idoBase != null)
                {
                    MandatoryQualifiedEmployer();
                    if(ibusQualifiedEmployer.errorMsgList.Count ==0 && ibusQualifiedEmployer.errorMsgList != null)
                    {
                        if(ibusQualifiedEmployer.idoBase.qualified_employer_id==0)
                        {
                            ValidateBNRnumber();
                        }
                        if (ibusQualifiedEmployer.errorMsgList.Count == 0 && ibusQualifiedEmployer.errorMsgList != null)
                        {
                            if(ibusQualifiedEmployer.idoBase.status_value==EmployerConstants.QualifiedEmployer.inactive_status_value && ibusQualifiedEmployer.idoBase.to_date == null )
                            {
                                ibusQualifiedEmployer.idoBase.to_date = DateTime.Now;
                            }
                            Save();
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateBNRnumber()
        {
            try
            {
                List<cdoQualifiedEmployer> lstcdoQualifiedEmployer = dlBase.Select<cdoQualifiedEmployer>(
                                new string[] { "BRN_NUMBER", "QUALIFIED_EMPLOYER_ID" }, new string[] { "=", "!=" },
                                new object[] { ibusQualifiedEmployer.idoBase.brn_number, ibusQualifiedEmployer.idoBase.qualified_employer_id }).ToList();
                if(lstcdoQualifiedEmployer != null && lstcdoQualifiedEmployer.Count >0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2021);
                    luMessage.errorMsgType = messageType.Error;
                    ibusQualifiedEmployer.errorMsgList.Add(luMessage);
                    
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void MandatoryQualifiedEmployer()
        {
            uMessage luMessage = new uMessage();
            luMessage.errorMsgType = messageType.Error;

            if (string.IsNullOrEmpty(ibusQualifiedEmployer.idoBase.brn_number))
            {
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1529);
                ibusQualifiedEmployer.errorMsgList.Add(luMessage);
            }
            if (string.IsNullOrEmpty(ibusQualifiedEmployer.idoBase.employer_name))
            {
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1530);
                ibusQualifiedEmployer.errorMsgList.Add(luMessage);
            }
            //if (ibusQualifiedEmployer.idoBase.to_date != null && ibusQualifiedEmployer.idoBase.to_date < DateTime.Now)
            //{
            //    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1531);
            //    ibusQualifiedEmployer.errorMsgList.Add(luMessage);
            //}
        }

        public void OpenQualifiedEmployer()
        {
            try
            {
                if(ibusQualifiedEmployer.idoBase.qualified_employer_id >0)
                {
                    Open();
                }
            }
            catch (Exception ex) 
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void DeleteQualifiedEmployer()
        {
            try
            {
                if (ibusQualifiedEmployer.idoBase.qualified_employer_id > 0)
                {
                    Open();
                    HardDelete();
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
