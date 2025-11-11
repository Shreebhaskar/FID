
using Galaxy.BaseModules;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PayGalax.BusinessObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public class busConfigMetaData : busBase
    {
        public busConfigMetaData()
        {
            idoBase = new cdoConfigMetaData();
        }

        [DataMember]
        public cdoConfigMetaData idoBase { get; set; }
        public busConfigValue ibusConfigValue { get; set; }


        //public void SetUIConfigMetaData(busUIConfigMetaData abusUIConfigMetaData)
        //{
        //    if (abusUIConfigMetaData != null && idoBase != null)
        //    {
        //        idoBase.code_data_id = abusUIConfigMetaData.code_data_id;
        //        idoBase.code_data_name = abusUIConfigMetaData.code_data_name;
        //        idoBase.code_data_value = abusUIConfigMetaData.code_data_value;
        //        idoBase.code_value_serial_id = abusUIConfigMetaData.code_value_serial_id;
        //      // abusUIConfigMetaData.code_data_type not found in idobase
        //    }
        //}
        //public busUIConfigMetaData GetUIConfigMetaData()
        //{
        //    if (idoBase != null)
        //    {
        //        busUIConfigMetaData lbusUIConfigMetaData = new busUIConfigMetaData();
        //        cdoConfigMetaData lcdoConfigMetaData = idoBase as cdoConfigMetaData;
        //        if (lcdoConfigMetaData != null)
        //        {
        //            lbusUIConfigMetaData.code_data_id = lcdoConfigMetaData.code_data_id;
        //            //lbusUIConfigMetaData.code_data_type = lcdoConfigMetaData.code_data_type;
        //            lbusUIConfigMetaData.code_data_name = lcdoConfigMetaData.code_data_name;
        //            lbusUIConfigMetaData.code_data_value = lcdoConfigMetaData.code_data_value;
        //            lbusUIConfigMetaData.code_value_serial_id = lcdoConfigMetaData.code_value_serial_id;
        //        }
        //        return lbusUIConfigMetaData;
        //    }
        //    return null;
        //}
    }
}
