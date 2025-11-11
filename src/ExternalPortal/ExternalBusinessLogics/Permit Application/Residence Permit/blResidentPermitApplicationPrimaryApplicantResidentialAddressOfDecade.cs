using ApplicationConstants;
using ApplicationObjects;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Master.Entity;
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
    public class blResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade(busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade abusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade) : base(abusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
        {
            ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = abusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade { get; private set; }
        public List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> SaveResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade()
        {
            ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList = new List<uMessage>();
            List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade != null && ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList != null || ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList.Count == 0)
                    {
                        if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress != null && ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.from_date != null)
                        {
                            ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = SavePrimaryApplicantAddress(ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress);

                            if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress.AddressId > 0)
                            {
                                ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id = ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress.AddressId;
                            }
                        }
                        else
                        {
                            ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = new entAddress();
                        }
                        if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress != null && ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_from_date != null)
                        {
                            ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = SavePrimaryApplicantAddress(ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress);

                            if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress.AddressId > 0)
                            {
                                ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id = ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress.AddressId;
                            }
                        }
                        else
                        {
                            ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = new entAddress();
                        }
                        if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList == null || ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList.Count == 0)
                        {
                            Save();
                        }
                        if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = LoadResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade(ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.resident_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
        }
        internal entAddress SavePrimaryApplicantAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(new busPermitApplication());
                    aentAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                   aentAddress = lblResidentPermitApplication.SaveAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
            return aentAddress;
        }
        private List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> LoadResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade(long RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID)
        {
            List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            try
            {
                lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = dlBase.Select<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID }).ToList();

                if (lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade != null && lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.Count > 0)
                {
                    foreach (var obj in lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
                    {
                        if (obj.idoBase.residential_address_id > 0)
                        {
                            obj.ientResidentialAddress = OpenAddress(obj.idoBase.residential_address_id);
                        }
                        else
                        {
                            obj.ientResidentialAddress = new entAddress();
                        }
                        if (obj.idoBase.spouse_address_id > 0)
                        {
                            obj.ientSpouseAddress = OpenAddress(obj.idoBase.spouse_address_id);
                        }
                        else
                        {
                            obj.ientSpouseAddress = new entAddress();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
        }
        public void OpenResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.resident_permit_application_primary_applicant_residential_address_of_decade_id > 0)
                {
                    Open();

                    if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id > 0)
                    {
                        ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = OpenAddress(ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id);
                    }
                    else
                    {
                        ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = new entAddress();
                    }

                    if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id > 0)
                    {
                        ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = OpenAddress(ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id);
                    }
                    else
                    {
                        ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = new entAddress();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public entAddress OpenAddress(long addressid)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (addressid > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentAddress = lPortalRegistrationLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> DeleteResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade()
        {
            List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.resident_permit_application_primary_applicant_residential_address_of_decade_id > 0)
                {
                    Open();
                    long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.resident_permit_application_primary_applicant_detail_id;

                    //if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id > 0)
                    //{
                    //    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    //    lExternalServiceLogics.DeleteAddress(ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id);
                    //}
                    //if (ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id > 0)
                    //{
                    //    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    //    lExternalServiceLogics.DeleteAddress(ibusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id);
                    //}

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = LoadResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade(ResidentPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
        }



    }
}
