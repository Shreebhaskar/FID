using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.SecurityServices;
using InternalServiceLogics;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentContact : blBase
    {
        public blAgentContact(busAgentContact abusAgentContact) : base(abusAgentContact)
        {
            ibusAgentContact = abusAgentContact;
            iDLBase = new dlBase(abusAgentContact.idoBase);
        }

        [DataMember]
        public busAgentContact ibusAgentContact { get; private set; }

        public void OpenAgentContact()
        {
            try
            {
                if (ibusAgentContact?.idoBase?.agent_contact_id > 0)
                {
                    Open();
                    ibusAgentContact.ientAddress = LoadAddress(ibusAgentContact.idoBase.address_id);
                    ibusAgentContact.ientPhotoFile = LoadPhototFile(ibusAgentContact.idoBase.photo_file_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private entPhotoFile LoadPhototFile(long? photo_file_id)
        {
            entPhotoFile lentPhotoFile = new entPhotoFile();
            try
            {
                if (photo_file_id > 0)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentPhotoFile = lInternalServiceLogic.OpenPhotoFile(photo_file_id);
                }
                return lentPhotoFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entAddress LoadAddress(long addressid)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (addressid > 0)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentAddress = lInternalServiceLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

    }
}
