using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationPrimaryApplicantDetail : busBase
    {
        public busPiUpliftApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoPiUpliftApplicationPrimaryApplicantDetail();
            ientResidentialAddress = new entAddress();
            ientPostalAddress = new entAddress();
            ientIntendedResidentialAddress = new entAddress();
            ientIntendedPostalAddress = new entAddress();
            lbusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport = new busPiUpliftApplicationPrimaryApplicantOtherCurrentPassport();
            lbusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport = new busPiUpliftApplicationPrimaryApplicantOtherPreviousPassport();
            lbusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit = new busPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit();
            lbusPiUpliftApplicationFees = new busPiUpliftApplicationFees();
            lbusPiUpliftApplicationAssistingPersonDetail = new busPiUpliftApplicationAssistingPersonDetail();
            lbusPiUpliftApplicationAuthorizedRecipientsInformation = new busPiUpliftApplicationAuthorizedRecipientsInformation();
        }
        [DataMember]

        public cdoPiUpliftApplicationPrimaryApplicantDetail idoBase { get; set; }

        [DataMember]
        public busPiUpliftApplicationPrimaryApplicantOtherCurrentPassport lbusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport { get; set; }


        [DataMember]
        public busPiUpliftApplicationPrimaryApplicantOtherPreviousPassport lbusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport { get; set; }

        [DataMember]
        public busPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit lbusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit { get; set; }

        [DataMember]
        public busPiUpliftApplicationFees lbusPiUpliftApplicationFees { get; set; }

        [DataMember]

        public List<busPiUpliftApplicationDeclaration> lstbusPiUpliftApplicationDeclarations { get; set; }

        [DataMember]
        public busPiUpliftApplicationAssistingPersonDetail lbusPiUpliftApplicationAssistingPersonDetail { get; set; }

        [DataMember]
        public busPiUpliftApplicationAuthorizedRecipientsInformation lbusPiUpliftApplicationAuthorizedRecipientsInformation { get; set; }

        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientPostalAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedPostalAddress { get; set; }

        [DataMember]

        public List<busPiUpliftApplicationDocuments> lstbusPiUpliftApplicationDocuments { get; set; }
    }
}
