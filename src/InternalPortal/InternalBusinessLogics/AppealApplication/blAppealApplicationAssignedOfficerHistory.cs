using AdminUtility;
using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAppealApplicationAssignedOfficerHistory : blBase
    {
        public blAppealApplicationAssignedOfficerHistory(busAppealApplicationAssignedOfficerHistory abusAppealApplicationAssignedOfficerHistory) : base(abusAppealApplicationAssignedOfficerHistory)
        {
            ibusAppealApplicationAssignedOfficerHistory = abusAppealApplicationAssignedOfficerHistory;
            iDLBase = new dlBase(abusAppealApplicationAssignedOfficerHistory.idoBase);
        }

        [DataMember]
        public busAppealApplicationAssignedOfficerHistory ibusAppealApplicationAssignedOfficerHistory { get; private set; }

        public entAppealApplicationAssignedOfficerHistoryList GetAllAppealApplicationAssignOfficerHistory()
        {
            try
            {
                entAppealApplicationAssignedOfficerHistoryList lentAppealApplicationAssignedOfficerHistoryList = new entAppealApplicationAssignedOfficerHistoryList();
                List<busAppealApplicationAssignedOfficerHistory> lstbusAppealApplicationAssignedOfficerHistory = new List<busAppealApplicationAssignedOfficerHistory>();
                if (ibusAppealApplicationAssignedOfficerHistory != null && ibusAppealApplicationAssignedOfficerHistory.idoBase != null &&
                    ibusAppealApplicationAssignedOfficerHistory.idoBase.appeal_application_id > 0)
                {

                    lstbusAppealApplicationAssignedOfficerHistory = dlBase.Select<busAppealApplicationAssignedOfficerHistory>(
                                new string[] { "APPEAL_APPLICATION_ID" }, new string[] { "=" },
                                new object[] { ibusAppealApplicationAssignedOfficerHistory.idoBase.appeal_application_id }).OrderByDescending(x => x.idoBase.created_date).ToList();

                    if (lstbusAppealApplicationAssignedOfficerHistory != null && lstbusAppealApplicationAssignedOfficerHistory.Count > 0)
                    {
                        foreach (busAppealApplicationAssignedOfficerHistory AssignedOfficerHistory in lstbusAppealApplicationAssignedOfficerHistory)
                        {
                            dlBase ldlBase = new dlBase(AssignedOfficerHistory.idoBase);
                            AssignedOfficerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_by);
                            AssignedOfficerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(AssignedOfficerHistory.idoBase.assigned_to);

                            if (string.IsNullOrWhiteSpace(AssignedOfficerHistory.idoBase.assigned_by_full_name))
                                AssignedOfficerHistory.idoBase.assigned_by_full_name = AssignedOfficerHistory.idoBase.assigned_by;

                            ldlBase.UpdateConfigValueDescription();
                            lentAppealApplicationAssignedOfficerHistoryList.PlstentAppealApplicationAssignedOfficerHistory.Add(AssignedOfficerHistory.GetProto());
                        }
                    }
                }

                return lentAppealApplicationAssignedOfficerHistoryList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveAssignedOfficerHistory()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
