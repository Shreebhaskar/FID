using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using PaymentInterface.BusinessLogics.Extension;
using PaymentInterface.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessLogics
{
    public class blProviderMasterCardType : blBase
    {
        public blProviderMasterCardType(busProviderMasterCardType abusProviderMasterCardType) : base(abusProviderMasterCardType)
        {
            ibusProviderMasterCardType = abusProviderMasterCardType;
        }
        public busProviderMasterCardType ibusProviderMasterCardType { get; set; }

        internal static List<busProviderMasterCardType> GetListOfProviderMasterCardType(long provider_master_id)
        {
            if (provider_master_id <= 0)
                return null;

            return dlBaseExt.Select<busProviderMasterCardType>("PROVIDER_MASTER_ID", "=",provider_master_id).ToList ();
        }

        internal static void SetProviderMasterCardTransactionCharges(List<busProviderMasterCardType> ilstbusProviderMasterCardType, List<busProviderCardTypeTransactionCharges> ilstbusProviderCardTypeTransactionCharges)
        {
            if (ilstbusProviderMasterCardType == null || ilstbusProviderMasterCardType.Count <= 0 ||
                ilstbusProviderCardTypeTransactionCharges == null || ilstbusProviderCardTypeTransactionCharges.Count <= 0)
                return;

            foreach (busProviderMasterCardType lbusProviderMasterCardType in ilstbusProviderMasterCardType)
            {
                lbusProviderMasterCardType.ilstbusProviderCardTypeTransactionCharges = ilstbusProviderCardTypeTransactionCharges.Where(
                    charges => charges.idoBase.provider_card_type_id == lbusProviderMasterCardType.idoBase.provider_card_type_id).ToList();

                lbusProviderMasterCardType.ibusProviderCardTypeTransactionCharges = lbusProviderMasterCardType.ilstbusProviderCardTypeTransactionCharges.Where(
                    charges => Convert.ToDateTime(charges.idoBase.effective_date).Date <= DateTime.Now.Date).LastOrDefault();
            }
        }
    }
}
