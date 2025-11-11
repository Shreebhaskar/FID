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
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentRegistrationContact : blBase
    {
        public blAgentRegistrationContact(busAgentRegistrationContact abusAgentRegistrationContact) : base(abusAgentRegistrationContact)
        {
            ibusAgentRegistrationContact = abusAgentRegistrationContact;
            iDLBase = new dlBase(abusAgentRegistrationContact.idoBase);
        }

        [DataMember]
        public busAgentRegistrationContact ibusAgentRegistrationContact { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void CheckPrimaryContactContactNumberifAlreadyExists()
        {
            try
            {
                //cdoAgentRegistrationContact lcdoAgentRegistrationContact = dlBase.Select<cdoAgentRegistrationContact>(
                //    new string[] { "CONTACT_PHONE_NUMBER", "AGENT_REGISTRATION_CONTACT_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusAgentRegistrationContact.idoBase.contact_phone_number, ibusAgentRegistrationContact.idoBase.agent_registration_contact_id }
                //    ).FirstOrDefault();
                if(ibusAgentRegistrationContact.errorMsgList == null)
                {
                    ibusAgentRegistrationContact.errorMsgList = new List<uMessage>();
                }

                string quert = @"select ec.* from APP_AGENT_REGISTRATION_CONTACT EC with(nolock)
                                join APP_AGENT_REGISTRATION er with(nolock) on  ec.AGENT_REGISTRATION_ID = er.AGENT_REGISTRATION_ID
                                where ec.CONTACT_PHONE_NUMBER = @CONTACT_PHONE_NUMBER and ec.AGENT_REGISTRATION_CONTACT_ID != @AGENT_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busAgentRegistrationContact lcdoAgentRegistrationContact = dlBase.Select<busAgentRegistrationContact>(
                    quert,
                   new string[] { "@CONTACT_PHONE_NUMBER", "@AGENT_REGISTRATION_CONTACT_ID" },
                    new object[] { ibusAgentRegistrationContact.idoBase.contact_phone_number, ibusAgentRegistrationContact.idoBase.agent_registration_contact_id }
                   ).FirstOrDefault();

                if (lcdoAgentRegistrationContact != null && lcdoAgentRegistrationContact.idoBase.agent_registration_contact_id > 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2510);// Entered Phone Number already used by another Agent Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistrationContact.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckPrimaryContactEmailifAlreadyExists()
        {
            try
            {
                if (ibusAgentRegistrationContact.errorMsgList == null)
                    ibusAgentRegistrationContact.errorMsgList = new List<uMessage>();
                //cdoAgentRegistrationContact lcdoAgentRegistrationContact = dlBase.Select<cdoAgentRegistrationContact>(
                //    new string[] { "CONTACT_MAIL_ID", "AGENT_REGISTRATION_CONTACT_ID" },
                //   new string[] { "=", "!=" },
                //    new object[] { ibusAgentRegistrationContact.idoBase.contact_mail_id, ibusAgentRegistrationContact.idoBase.agent_registration_contact_id }
                //   ).FirstOrDefault();

                string quert = @"select ec.* from APP_AGENT_REGISTRATION_CONTACT EC with(nolock)
                                join APP_AGENT_REGISTRATION er with(nolock) on  ec.AGENT_REGISTRATION_ID = er.AGENT_REGISTRATION_ID
                                where ec.CONTACT_MAIL_ID = @CONTACT_MAIL_ID and ec.AGENT_REGISTRATION_CONTACT_ID != @AGENT_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busAgentRegistrationContact lcdoAgentRegistrationContact = dlBase.Select<busAgentRegistrationContact>(
                    quert,
                   new string[] { "@CONTACT_MAIL_ID", "@AGENT_REGISTRATION_CONTACT_ID" },
                    new object[] { ibusAgentRegistrationContact.idoBase.contact_mail_id, ibusAgentRegistrationContact.idoBase.agent_registration_contact_id }
                   ).FirstOrDefault();

                if (lcdoAgentRegistrationContact != null && lcdoAgentRegistrationContact.idoBase.agent_registration_contact_id > 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2511);// Entered Email already used by another Agent Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistrationContact.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveAgentRegistrationPrimaryContact()
        {
            try
            {
                if (ibusAgentRegistrationContact != null && ibusAgentRegistrationContact.idoBase != null)
                {
                    ValidateEnteredContactdetails();

                  CheckIfEntereddetailsAlreadyintheSystem();

                    if (ibusAgentRegistrationContact.errorMsgList == null || ibusAgentRegistrationContact.errorMsgList.Count == 0)
                    {
                        //if (!string.Equals(ibusAgentRegistrationContact.idoBase.contact_designation, AgentRegistrationConstants.Contacts.Primary_Contact_Description))
                        //{
                        //    ibusAgentRegistrationContact.idoBase.contact_designation = AgentRegistrationConstants.Contacts.Primary_Contact_Description;
                        //}

                        Save();

                        SavePrimaryContactAddress();

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        private void ValidateEnteredContactdetails()
        {
            try
            {
                if (ibusAgentRegistrationContact.errorMsgList == null)
                    ibusAgentRegistrationContact.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusAgentRegistrationContact.idoBase.contact_first_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2512);//Contact First Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusAgentRegistrationContact.idoBase.contact_sur_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2513);//Contact SurName can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusAgentRegistrationContact.idoBase.contact_mail_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2514);//Contact Mail Id can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusAgentRegistrationContact.idoBase.contact_phone_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2515);//Contact Phone Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusAgentRegistrationContact.idoBase.contact_designation))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2516);//Contact Designation can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusAgentRegistrationContact.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entAddress SetDefaultValuesBasedOnAddressType()
        {
            try
            {
                //entAddress lentAddress = new entAddress();

                ibusAgentRegistrationContact.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusAgentRegistrationContact.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusAgentRegistrationContact.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusAgentRegistrationContact.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusAgentRegistrationContact.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusAgentRegistrationContact.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
                //ientAddress.AddressTypeId = MasterConstants.Address.Type.Address_Type_Id;
                //ientAddress.CountryId = MasterConstants.Address.Country_Id;
                //ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                //ientAddress.IslandId = MasterConstants.Address.Island_Id;
                //ientAddress.LocationId = MasterConstants.Address.Location_Id;
                //ientAddress.MunicipalityId = MasterConstants.Address.Municipality_Id;
                //ientAddress.AddressType = MasterConstants.Address.Is_Local_Address;


                //if (string.Equals(ientAddress.IsForeigner,CommonConstants.Common.Is_Foreigner))
                //{
                //    ientAddress.MunicipalityValue = string.Empty;
                //    ientAddress.LocationValue = string.Empty;
                //    ientAddress.IslandValue = string.Empty;
                //    ientAddress.ProvinceValue = string.Empty;
                //}
                //else if (string.Equals(ientAddress.IsForeigner, CommonConstants.Common.Is_Local))
                //{
                //    ientAddress.MunicipalityCity = string.Empty;
                //    ientAddress.LocationCountry = string.Empty;
                //    ientAddress.IslandDistrict = string.Empty;
                //    ientAddress.ProvinceState = string.Empty;
                //    ientAddress.Country = string.Empty;
                //}

                return ibusAgentRegistrationContact.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfEntereddetailsAlreadyintheSystem()
        {
            try
            {
                if (ibusAgentRegistrationContact.errorMsgList == null || ibusAgentRegistrationContact.errorMsgList.Count == 0)
                {
                    CheckPrimaryContactEmailifAlreadyExists();

                    //CheckPrimaryContactContactNumberifAlreadyExists();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SavePrimaryContactAddress()
        {
            try
            {
                if (ibusAgentRegistrationContact.ientAddress != null)
                {
                    ibusAgentRegistrationContact.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusAgentRegistrationContact.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Agent_Registration_Primary_Contact;

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusAgentRegistrationContact.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusAgentRegistrationContact.ientAddress);

                    if (ibusAgentRegistrationContact.ientAddress != null && ibusAgentRegistrationContact.ientAddress.AddressId > 0 &&
                       ibusAgentRegistrationContact.ientAddress.UpdateSeq == 0)
                    {
                        ibusAgentRegistrationContact.idoBase.address_id = ibusAgentRegistrationContact.ientAddress.AddressId;
                        Save();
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
