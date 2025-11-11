using Galaxy.BaseObjectLogics;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
//using IBMSIntegrationEntity;
//using IBMSPermitEntity;
using System.Data;

namespace IBMSPermitService
{
    //public class IBMSPermitService : IBMSPermitEntity.IBMSPermitService.IBMSPermitServiceBase
    //{
    //    public IBMSPermitService(IHttpContextAccessor context)
    //    {
    //        string token = context.HttpContext.GetJWT();
    //    }

    //    public override Task<Test> TestService(Test request, ServerCallContext context)
    //    {
    //        return Task.FromResult(new Test() { Response = "Ok" });
    //    }

    //    public override Task<entIBMSPermitDataList> GetPermitAndApplicationDetails(Empty request, ServerCallContext context)
    //    {
    //        entIBMSPermitDataList lentIBMSPermitDataList = new entIBMSPermitDataList();
    //        try
    //        {
    //            DataSet ldataset = dlBase.SelectSP("APP_SP_GetPermitDetailsForIBMSbatch",
    //                       new string[] { }, new object[] { });

    //            if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0)
    //            {
    //                if (ldataset.Tables[0] != null && ldataset.Tables[0].Rows != null && ldataset.Tables[0].Rows.Count > 0)
    //                {
    //                    // Permit application data
    //                    foreach (DataRow ldatarow in ldataset.Tables[0].Rows)
    //                    {
    //                        entCreatePermitInput lentCreatePermitInput = new entCreatePermitInput();
    //                        if (ldatarow["DATE_OF_BIRTH"] != DBNull.Value)
    //                            lentCreatePermitInput.DateOfBirth = Convert.ToString(ldatarow["DATE_OF_BIRTH"]);
    //                        if (ldatarow["END_DATE"] != DBNull.Value)
    //                            lentCreatePermitInput.EndDate = Convert.ToString(ldatarow["END_DATE"]);
    //                        if (ldatarow["FIRST_NAME"] != DBNull.Value)
    //                            lentCreatePermitInput.FirstName = Convert.ToString(ldatarow["FIRST_NAME"]);
    //                        if (ldatarow["GENDER_VALUE"] != DBNull.Value)
    //                            lentCreatePermitInput.Gender = Convert.ToString(ldatarow["GENDER_VALUE"]);
    //                        if (ldatarow["LAST_NAME"] != DBNull.Value)
    //                            lentCreatePermitInput.LastName = Convert.ToString(ldatarow["LAST_NAME"]);
    //                        if (ldatarow["LOCATION_CODE"] != DBNull.Value)
    //                            lentCreatePermitInput.LocationCode = Convert.ToString(ldatarow["LOCATION_CODE"]);
    //                        if (ldatarow["NATIONALITY_VALUE"] != DBNull.Value)
    //                            lentCreatePermitInput.Nationality = Convert.ToString(ldatarow["NATIONALITY_VALUE"]);
    //                        if (ldatarow["PASSPORT_EXPIRY_DATE"] != DBNull.Value)
    //                            lentCreatePermitInput.PassportExpiryDate = Convert.ToString(ldatarow["PASSPORT_EXPIRY_DATE"]);
    //                        if (ldatarow["PASSPORT_NUMBER"] != DBNull.Value)
    //                            lentCreatePermitInput.PassportNo = Convert.ToString(ldatarow["PASSPORT_NUMBER"]);
    //                        if (ldatarow["PERMIT_TYPE_VALUE"] != DBNull.Value)
    //                            lentCreatePermitInput.PermitType = Convert.ToString(ldatarow["PERMIT_TYPE_VALUE"]);
    //                        if (ldatarow["PERMIT_CATEGORY_VALUE"] != DBNull.Value)
    //                            lentCreatePermitInput.PermitCategory = Convert.ToString(ldatarow["PERMIT_CATEGORY_VALUE"]);
    //                        if (ldatarow["START_DATE"] != DBNull.Value)
    //                            lentCreatePermitInput.StartDate = Convert.ToString(ldatarow["START_DATE"]);
    //                        if (ldatarow["STATUS"] != DBNull.Value)
    //                            lentCreatePermitInput.Status = Convert.ToString(ldatarow["STATUS"]);
    //                        if (ldatarow["TRANSACTION_TYPE"] != DBNull.Value)
    //                            lentCreatePermitInput.Status = Convert.ToString(ldatarow["TRANSACTION_TYPE"]);


    //                        lentIBMSPermitDataList.IlstentPermitApplicationData.Add(lentCreatePermitInput);
    //                    }
    //                }
    //                //if (ldataset.Tables[1] != null && ldataset.Tables[1].Rows != null && ldataset.Tables[1].Rows.Count > 0)
    //                //{
    //                //    // Permit data
    //                //    foreach (DataRow ldatarow in ldataset.Tables[1].Rows)
    //                //    {
    //                //        entCreatePermitInput lentCreatePermitInput = new entCreatePermitInput();
    //                //        if (ldatarow["DATE_OF_BIRTH"] != DBNull.Value)
    //                //            lentCreatePermitInput.DateOfBirth = Convert.ToString(ldatarow["DATE_OF_BIRTH"]);
    //                //        if (ldatarow["END_DATE"] != DBNull.Value)
    //                //            lentCreatePermitInput.EndDate = Convert.ToString(ldatarow["END_DATE"]);
    //                //        if (ldatarow["FIRST_NAME"] != DBNull.Value)
    //                //            lentCreatePermitInput.FirstName = Convert.ToString(ldatarow["FIRST_NAME"]);
    //                //        if (ldatarow["GENDER_VALUE"] != DBNull.Value)
    //                //            lentCreatePermitInput.Gender = Convert.ToString(ldatarow["GENDER_VALUE"]);
    //                //        if (ldatarow["LAST_NAME"] != DBNull.Value)
    //                //            lentCreatePermitInput.LastName = Convert.ToString(ldatarow["LAST_NAME"]);
    //                //        if (ldatarow["LOCATION_CODE"] != DBNull.Value)
    //                //            lentCreatePermitInput.LocationCode = Convert.ToString(ldatarow["LOCATION_CODE"]);
    //                //        if (ldatarow["NATIONALITY_VALUE"] != DBNull.Value)
    //                //            lentCreatePermitInput.Nationality = Convert.ToString(ldatarow["NATIONALITY_VALUE"]);
    //                //        if (ldatarow["PASSPORT_EXPIRY_DATE"] != DBNull.Value)
    //                //            lentCreatePermitInput.PassportExpiryDate = Convert.ToString(ldatarow["PASSPORT_EXPIRY_DATE"]);
    //                //        if (ldatarow["PASSPORT_NUMBER"] != DBNull.Value)
    //                //            lentCreatePermitInput.PassportNo = Convert.ToString(ldatarow["PASSPORT_NUMBER"]);
    //                //        if (ldatarow["PERMIT_TYPE_VALUE"] != DBNull.Value)
    //                //            lentCreatePermitInput.PermitType = Convert.ToString(ldatarow["PERMIT_TYPE_VALUE"]);
    //                //        if (ldatarow["PERMIT_CATEGORY_VALUE"] != DBNull.Value)
    //                //            lentCreatePermitInput.PermitCategory = Convert.ToString(ldatarow["PERMIT_CATEGORY_VALUE"]);
    //                //        if (ldatarow["START_DATE"] != DBNull.Value)
    //                //            lentCreatePermitInput.StartDate = Convert.ToString(ldatarow["START_DATE"]);
    //                //        if (ldatarow["STATUS"] != DBNull.Value)
    //                //            lentCreatePermitInput.Status = Convert.ToString(ldatarow["STATUS"]);
    //                //        if (ldatarow["TRANSACTION_TYPE"] != DBNull.Value)
    //                //            lentCreatePermitInput.Status = Convert.ToString(ldatarow["TRANSACTION_TYPE"]);


    //                //        lentIBMSPermitDataList.IlstentPermitApplicationData.Add(lentCreatePermitInput);
    //                //    }
    //                //}
    //            }
    //        }
    //        catch (Exception e)
    //        {
    //            e.ReThrowException();
    //        }

    //        return Task.FromResult(lentIBMSPermitDataList);
    //    }

    //}
}
