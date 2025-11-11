using ApplicationConstants;
using ApplicationUtility;
using DocumentFormat.OpenXml.InkML;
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
    public class blMVillage : blBase
    {
        public blMVillage(busMVillage ibusMVillage, ServerCallContext context) : base(ibusMVillage)
        {
            this.ibusMVillage = ibusMVillage;
            iDLBase = new dlBase(ibusMVillage.idoBase);
            _context = context;
        }
        private ServerCallContext _context;

        public busMVillage ibusMVillage { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public entDDL LoadAllMVillage(long tikina_id)
        {
            entDDL lentDDL = new entDDL();
            lentDDL.Key = "DDLCommonVillage";
            List<busMVillage> lstbusMVillage = new List<busMVillage>();
            if (tikina_id > 0)
            {
                lstbusMVillage = dlBase.SelectSP<busMVillage>(MasterConstants.Const_SP_Names.GetAllVillageByTikinaId,
                    new string[] { "@M_TIKINA_ID" }, new object[] { tikina_id }).ToList();
            }
            else
            {
                lstbusMVillage = dlBase.SelectSP<busMVillage>(MasterConstants.Const_SP_Names.GetAllVillage,
                    new string[] { }, new object[] { }).ToList();
            }
            if (lstbusMVillage != null && lstbusMVillage.Count > 0)
            {
                foreach (busMVillage obj in lstbusMVillage)
                {
                    entDDLClass lentDDLClass = new entDDLClass();
                    lentDDLClass.Id = obj.idoBase.m_village_id;
                    lentDDLClass.Description = obj.idoBase.village_name;
                    lentDDLClass.Constant = obj.idoBase.m_tikina_id.ToString();
                    lentDDL.Value.Add(lentDDLClass);
                }
            }
            return lentDDL;
        }
    }
}
