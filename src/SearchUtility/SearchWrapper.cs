using ApplicationConstants;
using ITGCommonServiceContract;
using ITGAdminServiceContract;
using System.Data;
using AdminUtility;
using Galaxy.BaseObjectLogics;

namespace SearchUtility
{
    public class SearchWrapper
    {
        public static string GetListofStatusBasedonScreenMenu(string ScreenMenu)
        {
            string split_values = string.Empty;

            try
            {
                entconfigValueList lentconfigValueList = new entconfigValueList();
                lentconfigValueList = new srvAdminServiceUtility().GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.permit_application_status_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ScreenMenu == PermitApplicationConstants.ScreenMenuName.Payment_Screen)
                    {
                        entConfigValue lentconfigvalue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == PermitApplicationConstants.PermitApplication.pending_submission_status_value).FirstOrDefault();

                        lentconfigValueList.IlistConfigValue.Remove(lentconfigvalue);
                    }
                    if (ScreenMenu == PermitApplicationConstants.ScreenMenuName.Permit_Screen)
                    {
                        entConfigValue lentconfigvalue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == PermitApplicationConstants.PermitApplication.approved_status_value).FirstOrDefault();

                        lentconfigValueList = new entconfigValueList();
                        lentconfigValueList.IlistConfigValue.Add(lentconfigvalue);
                    }

                    if (lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                    {
                        foreach (entConfigValue cdoConValue in lentconfigValueList.IlistConfigValue.ToList())
                        {
                            if (split_values == string.Empty && split_values == "")
                            {
                                split_values = "'" + cdoConValue.ConfigConstant + "'";
                            }
                            else
                            {
                                if (split_values != "")
                                {
                                    split_values = split_values + "," + "'" + cdoConValue.ConfigConstant + "'";
                                }
                            }

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }




            return split_values;
        }


        public static string GetListofExternalStatusBasedonScreenMenu(string ScreenMenu)
        {
            string split_values = string.Empty;

            try
            {
                entconfigValueList lentconfigValueList = new entconfigValueList();
                lentconfigValueList = new srvAdminServiceUtility().GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ScreenMenu == PermitApplicationConstants.ScreenMenuName.Payment_Screen)
                    {
                        entConfigValue lentconfigvalue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == PermitApplicationConstants.PermitApplication.pending_submission_status_value).FirstOrDefault();

                        lentconfigValueList.IlistConfigValue.Remove(lentconfigvalue);
                    }
                    //if (ScreenMenu == PermitApplicationConstants.ScreenMenuName.Permit_Screen)
                    //{
                    //    entConfigValue lentconfigvalue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == PermitApplicationConstants.PermitApplication.approved_status_value).FirstOrDefault();

                    //    lentconfigValueList = new entconfigValueList();
                    //    lentconfigValueList.IlistConfigValue.Add(lentconfigvalue);
                    //}

                    if (lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                    {
                        foreach (entConfigValue cdoConValue in lentconfigValueList.IlistConfigValue.ToList())
                        {
                            if (split_values == string.Empty && split_values == "")
                            {
                                split_values = "'" + cdoConValue.ConfigConstant + "'";
                            }
                            else
                            {
                                if (split_values != "")
                                {
                                    split_values = split_values + "," + "'" + cdoConValue.ConfigConstant + "'";
                                }
                            }

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return split_values;
        }

        public static string GetListofInternalStatusBasedonScreenMenu(string ScreenMenu)
        {
            string split_values = string.Empty;

            try
            {
                entconfigValueList lentconfigValueList = new entconfigValueList();
                lentconfigValueList = new srvAdminServiceUtility().GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.permit_application_status_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ScreenMenu == PermitApplicationConstants.ScreenMenuName.Payment_Screen)
                    {
                        entConfigValue lentconfigvalue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == PermitApplicationConstants.PermitApplication.pending_submission_status_value).FirstOrDefault();

                        lentconfigValueList.IlistConfigValue.Remove(lentconfigvalue);
                    }
                    //if (ScreenMenu == PermitApplicationConstants.ScreenMenuName.Permit_Screen)
                    //{
                    //    entConfigValue lentconfigvalue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == PermitApplicationConstants.PermitApplication.approved_status_value).FirstOrDefault();

                    //    lentconfigValueList = new entconfigValueList();
                    //    lentconfigValueList.IlistConfigValue.Add(lentconfigvalue);
                    //}

                    if (lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                    {
                        foreach (entConfigValue cdoConValue in lentconfigValueList.IlistConfigValue.ToList())
                        {
                            if (split_values == string.Empty && split_values == "")
                            {
                                split_values = "'" + cdoConValue.ConfigConstant + "'";
                            }
                            else
                            {
                                if (split_values != "")
                                {
                                    split_values = split_values + "," + "'" + cdoConValue.ConfigConstant + "'";
                                }
                            }

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return split_values;
        }

        public static string GetListofPermitCategoryBasedonAppliedby(string AppliedBy, long AppliedbySourceid)
        {
            string split_values = string.Empty;

            try
            {
                DataSet ldt = dlBase.SelectSP("GetPermitCategoryBasedonAppliedBy",
                new string[] { "@Appliedbyid", "@Type" },
                new object[] { AppliedbySourceid, AppliedBy });

                if (ldt.Tables[0]?.Rows?.Count > 0)
                {
                    if (split_values == string.Empty)
                    {
                        foreach (DataRow rw in ldt.Tables[0].Rows)
                        {
                            // Concatenate each CONFIG_CONSTANT value with a comma separator
                            if (split_values != string.Empty)
                            {
                                split_values += ","; // Add a comma separator if split_values already has a value
                            }
                            split_values += "'" + rw["CONFIG_CONSTANT"].ToString() + "'"; // Add value with single quotes
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return split_values;
        }

    }
}
