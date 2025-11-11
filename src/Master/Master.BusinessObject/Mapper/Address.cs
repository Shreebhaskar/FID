using System;
using Galaxy.Common;
using Master.Entity;
using ApplicationUtility;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    public partial class busAddress
    {
        public void GetBus(entAddress aentAddress)
        {
            Mapper.GetBus(aentAddress, this.idoBase);

            
        }

        public entAddress GetProto()
        {
            entAddress lentAddress = new entAddress();
            Mapper.GetProto(this.idoBase, lentAddress);
            //lentAddress.FullAddress = this.idoBase?.full_address ?? string.Empty;
            //lentAddress.AddressType = this.idoBase?.address_type ?? string.Empty;

            //if (this.ientDDLCountry != null && this.ientDDLCountry.Count > 0)
            //{
            //    lentAddress.PlstDDLCountry.AddRange(this.ientDDLCountry);
            //}

            //if (this.ientDDLProvince != null && this.ientDDLProvince.Count > 0)
            //{
            //    lentAddress.PlstDDLProvince.AddRange(this.ientDDLProvince);
            //}


            //if (this.ientDDLIsland != null && this.ientDDLIsland.Count > 0)
            //{
            //    lentAddress.PlstDDLIsland.AddRange(this.ientDDLIsland);
            //}



            //if (this.ientDDLMuncipality != null && this.ientDDLMuncipality.Count > 0)
            //{
            //    lentAddress.PlstDDLMuncipality.AddRange(this.ientDDLMuncipality);
            //}


            //if (this.ientDDLLocation != null && this.ientDDLLocation.Count > 0)
            //{
            //    lentAddress.PlstDDLLocation.AddRange(this.ientDDLLocation);
            //}

            ApplicationWrapper.Messages.SetMessages(this, lentAddress);
            return lentAddress;
        }

        public entAddressList GetentAddressList(List<busAddress> alstAddress)
        {
            entAddressList lentAddressList = new entAddressList();
            if (alstAddress?.Count > 0)
            {
                foreach (busAddress lbusAddress in alstAddress)
                    lentAddressList.PlstentAddress.Add(lbusAddress.GetProto());
            }
            return lentAddressList;
        }
    }
}
