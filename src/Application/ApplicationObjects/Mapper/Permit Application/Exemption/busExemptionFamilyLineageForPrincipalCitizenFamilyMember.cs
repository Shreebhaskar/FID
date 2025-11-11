using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionFamilyLineageForPrincipalCitizenFamilyMember
    {
        public void GetBus(entExemptionFamilyLineageForPrincipalCitizenFamilyMember aentExemptionFamilyLineageForPrincipalCitizenFamilyMember)
        {
            Mapper.GetBus(aentExemptionFamilyLineageForPrincipalCitizenFamilyMember, this.idoBase);
        }
        public entExemptionFamilyLineageForPrincipalCitizenFamilyMember GetProto()
        {
            entExemptionFamilyLineageForPrincipalCitizenFamilyMember lentExemptionFamilyLineageForPrincipalCitizenFamilyMember = new entExemptionFamilyLineageForPrincipalCitizenFamilyMember();
            Mapper.GetProto(this.idoBase, lentExemptionFamilyLineageForPrincipalCitizenFamilyMember);
            CommonMapper.SetMessages(this, lentExemptionFamilyLineageForPrincipalCitizenFamilyMember);
            return lentExemptionFamilyLineageForPrincipalCitizenFamilyMember;
        }
        public entExemptionFamilyLineageForPrincipalCitizenFamilyMemberList GetProto(List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember> lstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember, busExemptionFamilyLineageForPrincipalCitizenFamilyMember abusExemptionFamilyLineageForPrincipalCitizenFamilyMember)
        {
            entExemptionFamilyLineageForPrincipalCitizenFamilyMemberList lentExemptionFamilyLineageForPrincipalCitizenFamilyMemberList = new entExemptionFamilyLineageForPrincipalCitizenFamilyMemberList();
            foreach (busExemptionFamilyLineageForPrincipalCitizenFamilyMember lbusExemptionFamilyLineageForPrincipalCitizenFamilyMember in lstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember)
            {
                lentExemptionFamilyLineageForPrincipalCitizenFamilyMemberList.PlstentExemptionFamilyLineageForPrincipalCitizenFamilyMember.Add(lbusExemptionFamilyLineageForPrincipalCitizenFamilyMember.GetProto());
            }

            CommonMapper.SetMessages(abusExemptionFamilyLineageForPrincipalCitizenFamilyMember, lentExemptionFamilyLineageForPrincipalCitizenFamilyMemberList);
            return lentExemptionFamilyLineageForPrincipalCitizenFamilyMemberList;
        }
    }
}
