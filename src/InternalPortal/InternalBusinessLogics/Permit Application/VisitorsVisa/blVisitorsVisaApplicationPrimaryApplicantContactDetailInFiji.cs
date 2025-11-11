using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji : blBase
    {
        public blVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji(busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji abusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji) : base(abusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji)
        {
            ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = abusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji;
            iDLBase = new dlBase(abusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase);
        }
        public busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji { get; private set; }

        private void AddVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiSetErrorMsg(int aMessageNo, string ParameterValue = null)
        {
            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                luMessage.errorMsgType = messageType.Error;
                if (ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.errorMsgList == null)
                    ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.errorMsgList = new List<uMessage>();
                if (!string.IsNullOrEmpty(ParameterValue))
                {
                    if (luMessage.errorMsg.Contains("{0}"))
                    {
                        luMessage.errorMsg = string.Format(luMessage.errorMsg, ParameterValue);
                    }
                }
                ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        private void ValidateMandatoryFields()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.name))
                {
                    AddVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiSetErrorMsg(1523, PermitApplicationConstants.MandatoryValidationName.full_name);
                }
                if (string.IsNullOrWhiteSpace(ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.relationship_type_value))
                {
                    AddVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiSetErrorMsg(1523, PermitApplicationConstants.MandatoryValidationName.relationship_name);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }



        public List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> SaveVisitorsVisaApplicantContactPersonDetailsInFiji()
        {
            ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.errorMsgList = new List<uMessage>();
            List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = new List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>();
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji != null && ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase != null)
                {
                    ValidateMandatoryFields();
                    if (ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.errorMsgList != null || ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.errorMsgList.Count == 0)
                    {
                        ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.icontact_person_residential_address = SavePrimaryApplicantAddress(ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.icontact_person_residential_address);

                        if (ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.icontact_person_residential_address.AddressId > 0)
                        {
                            ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id = ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.icontact_person_residential_address.AddressId;
                            Save();

                            if (ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.visitors_visa_application_primary_applicant_contact_detail_in_fiji_id > 0 || ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.errorMsgList.Count == 0)
                            {
                                ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = LoadVisitorsVisaApplicantContactPersonDetailsInFiji(ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.visitors_visa_application_primary_applicant_detail_id);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis;
        }

        public List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> LoadVisitorsVisaApplicantContactPersonDetailsInFiji(long visitors_visa_application_primary_applicant_detail_id)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> llistbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = new List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>();
            List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = new List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>();
            try
            {
                lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis = dlBase.Select<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>(new string[] { "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                   new string[] { "=" }, new object[] { visitors_visa_application_primary_applicant_detail_id }).ToList();

                if (lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis != null && lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis.Count > 0)
                {
                    foreach (var obj in lstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis)
                    {
                        if (obj.idoBase.contact_person_residential_address_id > 0)
                        {
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            obj.icontact_person_residential_address = lExternalServiceLogics.OpenAddress(obj.idoBase.contact_person_residential_address_id);
                        }
                        llistbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis.Add(obj);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return llistbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFijis;
        }

        internal entAddress SavePrimaryApplicantAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    aentAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                    aentAddress = SaveAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
            return aentAddress;
        }

        private entAddress SaveAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    aentAddress = lExternalServiceLogics.SavePortalAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return aentAddress;
        }

        public List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> DeleteVisitorsVisaApplicantContactPersonDetailsInFiji()
        {
            List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>();
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji != null && ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase != null && ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.visitors_visa_application_primary_applicant_contact_detail_in_fiji_id > 0)
                {
                    Open();
                    long VisitorvisaPrimaryApplicantId = ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.visitors_visa_application_primary_applicant_detail_id;
                    long Addressid = ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id;


                    HardDelete();

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    lExternalServiceLogics.DeleteAddress(Addressid);

                    ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = LoadVisitorsVisaApplicantContactPersonDetailsInFiji(VisitorvisaPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji;
        }

        public void OpenVisitorsVisaApplicantContactPersonDetailsInFiji()
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase != null && ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.visitors_visa_application_primary_applicant_contact_detail_in_fiji_id > 0)
                {
                    Open();

                    if (ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id > 0)
                    {
                        PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                        lentAddress = lExternalServiceLogics.OpenAddress(ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id);

                        if (lentAddress.AddressId > 0)
                        {
                            ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.icontact_person_residential_address = lentAddress;
                        }
                        else
                        {
                            ibusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji.icontact_person_residential_address = new entAddress();
                        }
                    }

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
