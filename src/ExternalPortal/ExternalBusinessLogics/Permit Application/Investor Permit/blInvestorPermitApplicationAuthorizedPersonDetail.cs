using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blInvestorPermitApplicationAuthorizedPersonDetail : blBase
    {
        public busInvestorPermitApplicationAuthorizedPersonDetail ibusInvestorPermitApplicationAuthorizedPersonDetail { get; set; }
        public blInvestorPermitApplicationAuthorizedPersonDetail(busInvestorPermitApplicationAuthorizedPersonDetail abusInvestorPermitApplicationAuthorizedPersonDetail) : base(abusInvestorPermitApplicationAuthorizedPersonDetail)
        {
            ibusInvestorPermitApplicationAuthorizedPersonDetail = abusInvestorPermitApplicationAuthorizedPersonDetail;
            iDLBase = new dlBase(ibusInvestorPermitApplicationAuthorizedPersonDetail.idoBase);
        }
    }
}
