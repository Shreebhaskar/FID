using AdminUtility;
using ApplicationConstants;
using ApplicationUtility;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using InternalServiceLogics;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmbassyRegistrationContacts : blBase
    {
        public blEmbassyRegistrationContacts(busEmbassyRegistrationContacts abusEmbassyRegistrationContacts) : base(abusEmbassyRegistrationContacts)
        {
            ibusEmbassyRegistrationContacts = abusEmbassyRegistrationContacts;
            iDLBase = new dlBase(abusEmbassyRegistrationContacts.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationContacts ibusEmbassyRegistrationContacts { get; private set; }

        public void SaveEmbassyRegistrationPrimaryContact()
        {
            try
            {
                if (ibusEmbassyRegistrationContacts != null && ibusEmbassyRegistrationContacts.idoBase != null)
                {
                    ValidateEnteredContactdetails();

                    CheckIfEntereddetailsAlreadyintheSystem();

                    if (ibusEmbassyRegistrationContacts.errorMsgList == null || ibusEmbassyRegistrationContacts.errorMsgList.Count == 0)
                    {
                        //if (!string.Equals(ibusEmbassyRegistrationContacts.idoBase.contact_designation, EmbassyRegistrationConstants.Contacts.Primary_Contact_Description))
                        //{
                        //    ibusEmbassyRegistrationContacts.idoBase.contact_designation = EmbassyRegistrationConstants.Contacts.Primary_Contact_Description;
                        //}

                        Save();

                        SavePrimaryContactAddress();

                    }
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        private void SavePrimaryContactAddress()
        {
            try
            {
                if(ibusEmbassyRegistrationContacts.ientAddress != null)
                {
                    ibusEmbassyRegistrationContacts.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusEmbassyRegistrationContacts.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Embassy_Registration_Primary_Contact;

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusEmbassyRegistrationContacts.ientAddress = lInternalServiceLogic.SavePortalAddress(ibusEmbassyRegistrationContacts.ientAddress);

                    if (ibusEmbassyRegistrationContacts.ientAddress != null && ibusEmbassyRegistrationContacts.ientAddress.AddressId > 0 &&
                       ibusEmbassyRegistrationContacts.ientAddress.UpdateSeq == 0)
                    {
                        ibusEmbassyRegistrationContacts.idoBase.contact_address_id = ibusEmbassyRegistrationContacts.ientAddress.AddressId;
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

        private void CheckIfEntereddetailsAlreadyintheSystem()
        {
            try
            {
                if (ibusEmbassyRegistrationContacts.errorMsgList == null || ibusEmbassyRegistrationContacts.errorMsgList.Count == 0)
                {
                    CheckPrimaryContactEmailifAlreadyExists();

                    CheckPrimaryContactContactNumberifAlreadyExists();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckPrimaryContactContactNumberifAlreadyExists()
        {
            try
            {
                //cdoEmbassyRegistrationContacts cdoEmbassyRegistration = dlBase.Select<cdoEmbassyRegistrationContacts>(
                //    new string[] { "CONTACT_PHONE_NUMBER", "EMBASSY_REGISTRATION_CONTACT_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmbassyRegistrationContacts.idoBase.contact_phone_number, ibusEmbassyRegistrationContacts.idoBase.embassy_registration_contact_id }
                //    ).FirstOrDefault();

                string quert = @"select ec.* from APP_EMBASSY_REGISTRATION_CONTACTS EC with(nolock)
                                join APP_EMBASSY_REGISTRATION er with(nolock) on  ec.EMBASSY_REGISTRATION_ID = er.EMBASSY_REGISTRATION_ID
                                where ec.CONTACT_PHONE_NUMBER = @CONTACT_PHONE_NUMBER and ec.EMBASSY_REGISTRATION_CONTACT_ID != @EMBASSY_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busEmbassyRegistrationContacts cdoEmbassyRegistration = dlBase.Select<busEmbassyRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_PHONE_NUMBER", "@EMBASSY_REGISTRATION_CONTACT_ID" },
                   new object[] { ibusEmbassyRegistrationContacts.idoBase.contact_phone_number, ibusEmbassyRegistrationContacts.idoBase.embassy_registration_contact_id }
                   ).FirstOrDefault();

                if (cdoEmbassyRegistration != null && cdoEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistrationContacts.errorMsgList == null)
                        ibusEmbassyRegistrationContacts.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2010);// Entered Phone Number already used by another Embassy Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContacts.errorMsgList.Add(luMessage);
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
                //cdoEmbassyRegistrationContacts cdoEmbassyRegistration = dlBase.Select<cdoEmbassyRegistrationContacts>(
                //    new string[] { "CONTACT_MAIL_ID", "EMBASSY_REGISTRATION_CONTACT_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmbassyRegistrationContacts.idoBase.contact_mail_id, ibusEmbassyRegistrationContacts.idoBase.embassy_registration_contact_id }
                //    ).FirstOrDefault();

                string quert = @"select ec.* from APP_EMBASSY_REGISTRATION_CONTACTS EC with(nolock)
                                join APP_EMBASSY_REGISTRATION er with(nolock) on  ec.EMBASSY_REGISTRATION_ID = er.EMBASSY_REGISTRATION_ID
                                where ec.CONTACT_MAIL_ID = @CONTACT_MAIL_ID and ec.EMBASSY_REGISTRATION_CONTACT_ID != @EMBASSY_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busEmbassyRegistrationContacts cdoEmbassyRegistration = dlBase.Select<busEmbassyRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_MAIL_ID", "@EMBASSY_REGISTRATION_CONTACT_ID" },
                   new object[] { ibusEmbassyRegistrationContacts.idoBase.contact_mail_id, ibusEmbassyRegistrationContacts.idoBase.embassy_registration_contact_id }
                   ).FirstOrDefault();

                if (cdoEmbassyRegistration != null && cdoEmbassyRegistration.idoBase.embassy_registration_id > 0)
                {
                    if (ibusEmbassyRegistrationContacts.errorMsgList == null)
                        ibusEmbassyRegistrationContacts.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2011);// Entered Email already used by another Embassy Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContacts.errorMsgList.Add(luMessage);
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
                if (ibusEmbassyRegistrationContacts.errorMsgList == null)
                    ibusEmbassyRegistrationContacts.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContacts.idoBase.contact_first_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4512);//Contact First Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContacts.idoBase.contact_sur_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4513);//Contact SurName can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContacts.idoBase.contact_mail_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4514);//Contact Mail Id can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContacts.idoBase.contact_phone_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4515);//Contact Phone Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContacts.idoBase.contact_designation))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4516);//Contact Designation can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContacts.errorMsgList.Add(luMessage);
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entAddress SetDefaultValuesBasedOnAddressType()
        {
            try
            {
                ibusEmbassyRegistrationContacts.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusEmbassyRegistrationContacts.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusEmbassyRegistrationContacts.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusEmbassyRegistrationContacts.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusEmbassyRegistrationContacts.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusEmbassyRegistrationContacts.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;

                return ibusEmbassyRegistrationContacts.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }      
    }
}
