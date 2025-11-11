using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationEmployeeContractBenefitDetail : blBase
    {
        public blWorkPermitApplicationEmployeeContractBenefitDetail(busWorkPermitApplicationEmployeeContractBenefitDetail abusWorkPermitApplicationEmployeeContractBenefitDetail) : base(abusWorkPermitApplicationEmployeeContractBenefitDetail)
        {
            ibusWorkPermitApplicationEmployeeContractBenefitDetail = abusWorkPermitApplicationEmployeeContractBenefitDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployeeContractBenefitDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployeeContractBenefitDetail ibusWorkPermitApplicationEmployeeContractBenefitDetail { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public List<busWorkPermitApplicationEmployeeContractBenefitDetail> LoadContractBenifitDetail()
        {
            List<busWorkPermitApplicationEmployeeContractBenefitDetail> lstbusWorkPermitApplicationEmployeeContractBenefitDetail = new List<busWorkPermitApplicationEmployeeContractBenefitDetail>();
            try
            {
                lstbusWorkPermitApplicationEmployeeContractBenefitDetail = dlBase.Select<busWorkPermitApplicationEmployeeContractBenefitDetail>(
                              new string[] { "WORK_PERMIT_APPLICATION_EMPLOYEE_CONTRACT_DETAIL_ID" }, new string[] { "=" },
                              new object[] { ibusWorkPermitApplicationEmployeeContractBenefitDetail.idoBase.work_permit_application_employee_contract_detail_id }).ToList();

                if (lstbusWorkPermitApplicationEmployeeContractBenefitDetail != null && lstbusWorkPermitApplicationEmployeeContractBenefitDetail.Count > 0)
                    return lstbusWorkPermitApplicationEmployeeContractBenefitDetail;
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return lstbusWorkPermitApplicationEmployeeContractBenefitDetail;
        }

        public void SavePermitApplicationEmployeeContractBenefitDetail()
        {
            try
            {
                if(ibusWorkPermitApplicationEmployeeContractBenefitDetail != null && ibusWorkPermitApplicationEmployeeContractBenefitDetail.idoBase != null)
                {
                    Save();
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
