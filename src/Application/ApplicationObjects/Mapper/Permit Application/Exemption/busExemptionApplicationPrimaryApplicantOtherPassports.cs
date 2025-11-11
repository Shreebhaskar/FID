using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationPrimaryApplicantOtherPassports
    {
        public void GetBus(entExemptionApplicationPrimaryApplicantOtherPassports aentExemptionApplicationPrimaryApplicantOtherPassports)
        {
            Mapper.GetBus(aentExemptionApplicationPrimaryApplicantOtherPassports, this.idoBase);
        }
        public entExemptionApplicationPrimaryApplicantOtherPassports GetProto()
        {
            entExemptionApplicationPrimaryApplicantOtherPassports lentExemptionApplicationPrimaryApplicantOtherPassports = new entExemptionApplicationPrimaryApplicantOtherPassports();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationPrimaryApplicantOtherPassports);
            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantOtherPassports);
            return lentExemptionApplicationPrimaryApplicantOtherPassports;
        }
        public entExemptionApplicationPrimaryApplicantOtherPassportsList GetProto(List<busExemptionApplicationPrimaryApplicantOtherPassports> lstbusExemptionApplicationPrimaryApplicantOtherPassports, busExemptionApplicationPrimaryApplicantOtherPassports abusExemptionApplicationPrimaryApplicantOtherPassports)
        {
            entExemptionApplicationPrimaryApplicantOtherPassportsList lentExemptionApplicationPrimaryApplicantOtherPassportsList = new entExemptionApplicationPrimaryApplicantOtherPassportsList();
            foreach (busExemptionApplicationPrimaryApplicantOtherPassports lbusExemptionApplicationPrimaryApplicantOtherPassports in lstbusExemptionApplicationPrimaryApplicantOtherPassports)
            {
                lentExemptionApplicationPrimaryApplicantOtherPassportsList.PlstentExemptionApplicationPrimaryApplicantOtherPassports.Add(lbusExemptionApplicationPrimaryApplicantOtherPassports.GetProto());
            }

            CommonMapper.SetMessages(abusExemptionApplicationPrimaryApplicantOtherPassports, lentExemptionApplicationPrimaryApplicantOtherPassportsList);
            return lentExemptionApplicationPrimaryApplicantOtherPassportsList;
        }
    }
}
