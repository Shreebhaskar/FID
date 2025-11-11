using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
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
    public class blWorkPermitApplicationEmployeeContractDetail : blBase
    {
        public blWorkPermitApplicationEmployeeContractDetail(busWorkPermitApplicationEmployeeContractDetail abusWorkPermitApplicationEmployeeContractDetail) : base(abusWorkPermitApplicationEmployeeContractDetail)
        {
            ibusWorkPermitApplicationEmployeeContractDetail = abusWorkPermitApplicationEmployeeContractDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployeeContractDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployeeContractDetail ibusWorkPermitApplicationEmployeeContractDetail { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void LoadContractBenifitDetail()
        {
            busWorkPermitApplicationEmployeeContractBenefitDetail lbusWorkPermitApplicationEmployeeContractBenefitDetail = new busWorkPermitApplicationEmployeeContractBenefitDetail();
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.allowance_id);
                if (ibusWorkPermitApplicationEmployeeContractDetail.idoBase.work_permit_application_employee_contract_detail_id > 0)
                {
                    lbusWorkPermitApplicationEmployeeContractBenefitDetail.idoBase.work_permit_application_employee_contract_detail_id = ibusWorkPermitApplicationEmployeeContractDetail.idoBase.work_permit_application_employee_contract_detail_id;
                    blWorkPermitApplicationEmployeeContractBenefitDetail lblWorkPermitApplicationEmployeeContractBenefitDetail = new blWorkPermitApplicationEmployeeContractBenefitDetail(lbusWorkPermitApplicationEmployeeContractBenefitDetail);
                    ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail = lblWorkPermitApplicationEmployeeContractBenefitDetail.LoadContractBenifitDetail();

                    if (ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail == null || ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail.Count == 0)
                    {
                        if (lentconfigValueList != null)
                        {
                            foreach (var configvalue in lentconfigValueList.IlistConfigValue)
                            {
                                busWorkPermitApplicationEmployeeContractBenefitDetail WorkPermitApplicationEmployeeContractBenefitDetail = new busWorkPermitApplicationEmployeeContractBenefitDetail();

                                WorkPermitApplicationEmployeeContractBenefitDetail.idoBase.benefit_id = configvalue.ConfigId;
                                WorkPermitApplicationEmployeeContractBenefitDetail.idoBase.benefit_value = configvalue.ConfigConstant;
                                WorkPermitApplicationEmployeeContractBenefitDetail.idoBase.benefit_description = configvalue.ConfigConstDescription;
                                ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail.Add(WorkPermitApplicationEmployeeContractBenefitDetail);
                            }
                        }
                    }
                }
                else
                {
                    if (ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail == null || ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail.Count == 0)
                    {
                        if (lentconfigValueList != null)
                        {
                            foreach (var configvalue in lentconfigValueList.IlistConfigValue)
                            {
                                busWorkPermitApplicationEmployeeContractBenefitDetail WorkPermitApplicationEmployeeContractBenefitDetail = new busWorkPermitApplicationEmployeeContractBenefitDetail();

                                WorkPermitApplicationEmployeeContractBenefitDetail.idoBase.benefit_id = configvalue.ConfigId;
                                WorkPermitApplicationEmployeeContractBenefitDetail.idoBase.benefit_value = configvalue.ConfigConstant;
                                WorkPermitApplicationEmployeeContractBenefitDetail.idoBase.benefit_description = configvalue.ConfigConstDescription;
                                ibusWorkPermitApplicationEmployeeContractDetail.ilstbusWorkPermitApplicationEmployeeContractBenefitDetail.Add(WorkPermitApplicationEmployeeContractBenefitDetail);
                            }
                        }
                    }

                }




            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SavePermitApplicationEmployeeContractDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationEmployeeContractDetail != null && ibusWorkPermitApplicationEmployeeContractDetail.idoBase != null)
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
