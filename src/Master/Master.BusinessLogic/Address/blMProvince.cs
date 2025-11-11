using ApplicationConstants;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Grpc.Core;
using ITGCommonServiceContract;
using Master.BusinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.BusinessLogic
{
    public class blMProvince : blBase
    {
        public blMProvince(busMProvince ibusMProvince, ServerCallContext context) : base(ibusMProvince)
        {
            this.ibusMProvince = ibusMProvince;
            iDLBase = new dlBase(ibusMProvince.idoBase);
            _context = context;
        }
        private ServerCallContext _context;
        public busMProvince ibusMProvince { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public entDDL LoadAllMProvince()
        {
            entDDL lentDDL = new entDDL();
            List<busMProvince> lstbusMProvince = new List<busMProvince>();
            lentDDL.Key = "DDLCommonProvince";
            lstbusMProvince = dlBase.Select<busMProvince>(MasterConstants.Const_SP_Names.GetAllMProvince, new string[] { }, new object[] { }).ToList();
            if (lstbusMProvince != null && lstbusMProvince.Count > 0)
            {
                foreach (busMProvince obj in lstbusMProvince)
                {
                    entDDLClass lentDDLClass = new entDDLClass();
                    lentDDLClass.Id = obj.idoBase.m_province_id;
                    lentDDLClass.Description = obj.idoBase.province_name;
                    lentDDL.Value.Add(lentDDLClass);
                }
            }
            return lentDDL;
        }

    }
}
