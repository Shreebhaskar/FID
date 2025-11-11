using DocumentFormat.OpenXml.Wordprocessing;
using Galaxy.Common;
using Galaxy.SecurityServices;
using Google.Protobuf.Collections;
using Grpc.Core;
using IBMSIntegrationEntity;
using ITGCommonServiceContract;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Reflection;
using System.Security.Policy;
using static Google.Apis.Requests.BatchRequest;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IBMSIntegrationBusinessLogic
{
    public class blIBMS : IDisposable
    {
        readonly RestClient _client;
        private readonly RestRequest _request;
        private string _url;
        private string _response;
        private string _error;
        private entIDMSAPIInput _entIDMSAPIInput;

        public blIBMS()
        {
            _client = new RestClient(ConfigurationManager.AppSettings["IBMSAPIEndPoint"]);
            _url = ConfigurationManager.AppSettings["IBMSClientSwaggerEndPoint"];
            _entIDMSAPIInput = new entIDMSAPIInput();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public entStringData AuthenticateIBMSUser(entStringData1 aentStringData1)
        {
            entIDMSAPIInput lentIDMSAPIInput = new entIDMSAPIInput();
            entStringData lentStringData = new entStringData();
            try
            {
                lentIDMSAPIInput.Url = _url;
                lentIDMSAPIInput.AuthenticateUrl = Common.IBMS_EndPoint.authenticate;
                lentIDMSAPIInput.Data = JsonConvert.SerializeObject(aentStringData1);
                string Err;
                string value = _request.Execute(_client, out Err, lentIDMSAPIInput);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }
                lentStringData.Data = value;
                return lentStringData;
            }
            catch (Exception ex)
            {
                throw ex;

            }

        }


        public entPermitInfo GetPermitDetails(entPermitInfoInput aentPermitInfoInput)
        {
            entPermitInfo lentPermitInfo = new entPermitInfo();
            lentPermitInfo.Msg = new entIEMessage();


            try
            {
                _entIDMSAPIInput.Url = _url;
                _entIDMSAPIInput.AuthenticateUrl = Common.IBMS_EndPoint.authenticate;
                _entIDMSAPIInput.RoutePath = Common.IBMS_EndPoint.getPermits;

                object payload = CreateRequestData();
                _entIDMSAPIInput.Data = Serialize(payload);
                _response = _request.Execute(_client, out _error, _entIDMSAPIInput);
                
                lentPermitInfo = DeserializeJson<entPermitInfo>(_response, out string msg);
                if (string.IsNullOrEmpty(msg))
                {
                    if (lentPermitInfo.ErrorList != null && lentPermitInfo.ErrorList.Count > 0)
                    {
                        lentPermitInfo.Msg = new entIEMessage();
                        lentPermitInfo.Msg.HasError = true;
                        lentPermitInfo.Msg.ErrorMessage.AddRange(CreateErrorList(lentPermitInfo.ErrorList));
                    }
                    else
                    {
                        if (lentPermitInfo != null)
                        {
                            lentPermitInfo.Dateofbirth = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(lentPermitInfo.Dateofbirth), new List<string>());
                        }
                        if (lentPermitInfo.PermitList != null && lentPermitInfo.PermitList.Count > 0)
                        {
                            foreach (var obj in lentPermitInfo.PermitList)
                            {
                                obj.Startdate = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.Startdate), new List<string>());
                                obj.Enddate = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.Enddate), new List<string>());
                            }
                        }
                    }
                }
                else
                {
                    lentPermitInfo.Msg = new entIEMessage();
                    lentPermitInfo.Msg.HasError = true;
                    lentPermitInfo.Msg.ErrorMessage.Add(CreateErrorMessage(msg));
                }
                return lentPermitInfo;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            object CreateRequestData()
            {
                return new
                {
                    dateOfBirth = aentPermitInfoInput.DateOfBirth,
                    firstName = aentPermitInfoInput.FirstName,
                    lastName = aentPermitInfoInput.LastName,
                    nationality = aentPermitInfoInput.Nationality,
                    passportNo = aentPermitInfoInput.PassportNo
                };
            }
        }

        public entGetActiveControversiallist GetControversialList(entGetActiveControversiallistInput aentGetActiveControversiallistInput)
        {
            entGetActiveControversiallist lentGetActiveControversiallist = new entGetActiveControversiallist();
            try
            {
                _entIDMSAPIInput.Url = _url;
                _entIDMSAPIInput.AuthenticateUrl = Common.IBMS_EndPoint.authenticate;
                _entIDMSAPIInput.RoutePath = Common.IBMS_EndPoint.getControversialList;

                var payload = new
                {
                    dateOfBirth = aentGetActiveControversiallistInput.Dateofbirth,
                    firstName = aentGetActiveControversiallistInput.Firstname,
                    gender = aentGetActiveControversiallistInput.Gender,
                    lastName = aentGetActiveControversiallistInput.Lastname,
                    nationality = aentGetActiveControversiallistInput.Nationality,
                    passportNo = aentGetActiveControversiallistInput.Passportno
                };
                _entIDMSAPIInput.Data = JsonConvert.SerializeObject(payload);
                string Err;
                _response = _request.Execute(_client, out Err, _entIDMSAPIInput);
                lentGetActiveControversiallist = DeserializeJson<entGetActiveControversiallist>(_response, out string msg);
                if (string.IsNullOrEmpty(msg))
                {
                    if (lentGetActiveControversiallist.ErrorList != null && lentGetActiveControversiallist.ErrorList.Count > 0)
                    {
                        lentGetActiveControversiallist.Msg = new entIEMessage();
                        lentGetActiveControversiallist.Msg.HasError = true;
                        lentGetActiveControversiallist.Msg.ErrorMessage.AddRange(CreateErrorList(lentGetActiveControversiallist.ErrorList));
                    }
                    else
                    {
                        if (lentGetActiveControversiallist.Cllist != null && lentGetActiveControversiallist.Cllist.Count > 0)
                        {
                            foreach (var obj in lentGetActiveControversiallist.Cllist)
                            {
                                obj.DateOfBirth= IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.DateOfBirth), new List<string>());
                                obj.FromDate = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.FromDate), new List<string>());
                                obj.ToDate = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.ToDate), new List<string>());
                            }
                        }
                    }
                }
                else
                {
                    lentGetActiveControversiallist.Msg = new entIEMessage();
                    lentGetActiveControversiallist.Msg.HasError = true;
                    lentGetActiveControversiallist.Msg.ErrorMessage.Add(CreateErrorMessage(msg));
                }
                return lentGetActiveControversiallist;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        public entLastTravelRecord CheckifPersonLeftCountry(entLastTravelRecordInput aentLastTravelRecordInput)
        {
            entLastTravelRecord lentLastTravelRecord = new entLastTravelRecord();

            try
            {
                _entIDMSAPIInput.Url = _url;
                _entIDMSAPIInput.AuthenticateUrl = Common.IBMS_EndPoint.authenticate;
                _entIDMSAPIInput.RoutePath = Common.IBMS_EndPoint.checkPersonLeftCountry;

                var payload = new
                {
                    dateOfBirth = aentLastTravelRecordInput.Dateofbirth,
                    firstName = aentLastTravelRecordInput.Firstname,
                    gender = aentLastTravelRecordInput.Gender,
                    lastName = aentLastTravelRecordInput.Lastname,
                    nationality = aentLastTravelRecordInput.Nationality,
                    passportNo = aentLastTravelRecordInput.Passportno
                };


                _entIDMSAPIInput.Data = JsonConvert.SerializeObject(payload);
                string Err;
                _response = _request.Execute(_client, out Err, _entIDMSAPIInput);
                lentLastTravelRecord = DeserializeJson<entLastTravelRecord>(_response, out string msg);
                if (string.IsNullOrEmpty(msg))
                {
                    if (lentLastTravelRecord.ErrorList != null && lentLastTravelRecord.ErrorList.Count > 0)
                    {
                        lentLastTravelRecord.Msg = new entIEMessage();
                        lentLastTravelRecord.Msg.HasError = true;
                        lentLastTravelRecord.Msg.ErrorMessage.AddRange(CreateErrorList(lentLastTravelRecord.ErrorList));
                    }
                    else
                    {
                        if (lentLastTravelRecord != null)
                        {
                            lentLastTravelRecord.Dateofbirth = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(lentLastTravelRecord.Dateofbirth), new List<string>());
                        }
                        if (lentLastTravelRecord.Lasttravelrecord != null)
                        {
                            lentLastTravelRecord.Lasttravelrecord.Entrydate = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(lentLastTravelRecord.Lasttravelrecord.Entrydate), new List<string>());
                            lentLastTravelRecord.Lasttravelrecord.Exitdate = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(lentLastTravelRecord.Lasttravelrecord.Exitdate), new List<string>());
                        }
                    }
                }
                else
                {
                    lentLastTravelRecord.Msg = new entIEMessage();
                    lentLastTravelRecord.Msg.HasError = true;
                    lentLastTravelRecord.Msg.ErrorMessage.Add(CreateErrorMessage(msg));
                }
                return lentLastTravelRecord;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        public entGetListOfPassportInfo GetPassportList(entGetListOfPassportInfoInput aentGetListOfPassportInfoInput)
        {
            entGetListOfPassportInfo lentGetListOfPassportInfo = new entGetListOfPassportInfo();
            try
            {
                _entIDMSAPIInput.Url = _url;
                _entIDMSAPIInput.AuthenticateUrl = Common.IBMS_EndPoint.authenticate;
                _entIDMSAPIInput.RoutePath = Common.IBMS_EndPoint.getPassportList;
                var payload = new
                {
                    dateOfBirth = aentGetListOfPassportInfoInput.Dateofbirth,
                    firstName = aentGetListOfPassportInfoInput.Firstname,
                    gender = aentGetListOfPassportInfoInput.Gender,
                    lastName = aentGetListOfPassportInfoInput.Lastname
                };


                _entIDMSAPIInput.Data = JsonConvert.SerializeObject(payload);
                string Err;
                _response = _request.Execute(_client, out Err, _entIDMSAPIInput);
                lentGetListOfPassportInfo = DeserializeJson<entGetListOfPassportInfo>(_response, out string msg);
                if (string.IsNullOrEmpty(msg))
                {
                    if (lentGetListOfPassportInfo.ErrorList != null && lentGetListOfPassportInfo.ErrorList.Count > 0)
                    {
                        lentGetListOfPassportInfo.Msg = new entIEMessage();
                        lentGetListOfPassportInfo.Msg.HasError = true;
                        lentGetListOfPassportInfo.Msg.ErrorMessage.AddRange(CreateErrorList(lentGetListOfPassportInfo.ErrorList));
                    }
                    else
                    {
                        if (lentGetListOfPassportInfo != null)
                        {
                            lentGetListOfPassportInfo.DateofBirth = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(lentGetListOfPassportInfo.DateofBirth), new List<string>());
                        }
                        if (lentGetListOfPassportInfo.PassportList != null && lentGetListOfPassportInfo.PassportList.Count > 0)
                        {
                            foreach (var obj in lentGetListOfPassportInfo.PassportList)
                            {
                                obj.DateofIssue = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.DateofIssue), new List<string>());
                                obj.ValidFrom = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.ValidFrom), new List<string>());
                                obj.ValidTo = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.ValidTo), new List<string>());
                            }
                        }
                    }
                }
                else
                {
                    lentGetListOfPassportInfo.Msg = new entIEMessage();
                    lentGetListOfPassportInfo.Msg.HasError = true;
                    lentGetListOfPassportInfo.Msg.ErrorMessage.Add(CreateErrorMessage(msg));
                }
                return lentGetListOfPassportInfo;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        public entTravelhistory GetTravelHistory(entTravelhistoryInput aentTravelhistoryInput)
        {
            entTravelhistory lentTravelhistory = new entTravelhistory();

            try
            {
                _entIDMSAPIInput.Url = _url;
                _entIDMSAPIInput.AuthenticateUrl = Common.IBMS_EndPoint.authenticate;
                _entIDMSAPIInput.RoutePath = Common.IBMS_EndPoint.getTravelHistory;
                var payload = new
                {
                    dateOfBirth = aentTravelhistoryInput.Dateofbirth,
                    firstName = aentTravelhistoryInput.Firstname,
                    gender = aentTravelhistoryInput.Gender,
                    lastName = aentTravelhistoryInput.Lastname,
                    nationality = aentTravelhistoryInput.Nationality,
                    passportNo = aentTravelhistoryInput.Passportno
                };

                _entIDMSAPIInput.Data = JsonConvert.SerializeObject(payload);
                string Err;
                _response = _request.Execute(_client, out Err, _entIDMSAPIInput);
                lentTravelhistory = DeserializeJson<entTravelhistory>(_response, out string msg);
                if (string.IsNullOrEmpty(msg))
                {
                    if (lentTravelhistory.ErrorList != null && lentTravelhistory.ErrorList.Count > 0)
                    {
                        lentTravelhistory.Msg = new entIEMessage();
                        lentTravelhistory.Msg.HasError = true;
                        lentTravelhistory.Msg.ErrorMessage.AddRange(CreateErrorList(lentTravelhistory.ErrorList));
                    }
                    else
                    {
                        if(lentTravelhistory != null)
                        {
                            lentTravelhistory.DateOfBirth= IBMSUtility.ConvertToDateBindFormat(Convert.ToString(lentTravelhistory.DateOfBirth), new List<string>());
                        }
                        if (lentTravelhistory.TravelHistory != null && lentTravelhistory.TravelHistory.Count > 0)
                        {
                            foreach (var obj in lentTravelhistory.TravelHistory)
                            {
                                obj.EntryDate = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.EntryDate), new List<string>());
                                obj.ExitDate = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(obj.ExitDate), new List<string>());
                            }
                        }
                    }
                }
                else
                {
                    lentTravelhistory.Msg = new entIEMessage(); 
                    lentTravelhistory.Msg.HasError = true;
                    lentTravelhistory.Msg.ErrorMessage.Add(CreateErrorMessage(msg));
                }
                return lentTravelhistory;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        public entCreatePermitApplicationResponse CreatePermitApplication(entCreatePermitApplicationRequest aentCreatePermitInput)
        {
            entCreatePermitApplicationResponse lentCreatePermitApplicationResponse = new entCreatePermitApplicationResponse();
            try
            {
                _entIDMSAPIInput.Url = _url;
                _entIDMSAPIInput.AuthenticateUrl = Common.IBMS_EndPoint.authenticate;
                _entIDMSAPIInput.RoutePath = Common.IBMS_EndPoint.createPermits;

                var payload = new
                {
                    dateOfBirth = aentCreatePermitInput.DateOfBirth,
                    dmsapplicationRefNo = aentCreatePermitInput.DmsapplicationRefNo,
                    endDate = aentCreatePermitInput.EndDate,
                    firstName = aentCreatePermitInput.FirstName,
                    gender = aentCreatePermitInput.Gender,
                    lastName = aentCreatePermitInput.LastName,
                    locationCode = aentCreatePermitInput.LocationCode,
                    mainAppDependant = aentCreatePermitInput.MainAppDependant,
                    nationality = aentCreatePermitInput.Nationality,
                    passportExpiryDate = aentCreatePermitInput.PassportExpiryDate,
                    passportNo = aentCreatePermitInput.PassportNo,
                    permitCategory = aentCreatePermitInput.PermitCategory,
                    permitType = aentCreatePermitInput.PermitType,
                    startDate = aentCreatePermitInput.StartDate,
                    status = aentCreatePermitInput.Status,
                    transactionType = aentCreatePermitInput.TransactionType
                };
                _entIDMSAPIInput.Data = JsonConvert.SerializeObject(payload);

                // 

                Console.WriteLine(_entIDMSAPIInput.Data);
                ErrorLog.Instance.WriteErrorLog(_entIDMSAPIInput.Data);
                //
                string Err;
                _response = _request.Execute(_client, out Err, _entIDMSAPIInput);
                lentCreatePermitApplicationResponse = DeserializeJson<entCreatePermitApplicationResponse>(_response, out string msg);
                if (string.IsNullOrEmpty(msg))
                {
                    if (lentCreatePermitApplicationResponse.ErrorList != null && lentCreatePermitApplicationResponse.ErrorList.Count > 0)
                    {
                        lentCreatePermitApplicationResponse.Msg = new entIEMessage();
                        lentCreatePermitApplicationResponse.Msg.HasError = true;
                        lentCreatePermitApplicationResponse.Msg.ErrorMessage.AddRange(CreateErrorList(lentCreatePermitApplicationResponse.ErrorList));
                    }
                    else
                    {
                        if (lentCreatePermitApplicationResponse != null)
                        {
                            lentCreatePermitApplicationResponse.DateOfBirth = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(lentCreatePermitApplicationResponse.DateOfBirth), new List<string>());
                        }
                    }
                }
                else
                {
                    lentCreatePermitApplicationResponse.Msg = new entIEMessage();
                    lentCreatePermitApplicationResponse.Msg.HasError = true;
                    lentCreatePermitApplicationResponse.Msg.ErrorMessage.Add(CreateErrorMessage(msg));
                }
                return lentCreatePermitApplicationResponse;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entCreateOrUpdatePermitResponse updatePermit(entCreateOrUpdatePermitRequest aentCreateOrUpdatePermit)
        {
            entCreateOrUpdatePermitResponse lentCreateOrUpdatePermitResponse = new entCreateOrUpdatePermitResponse();
            try
            {
                _entIDMSAPIInput.Url = _url;
                _entIDMSAPIInput.AuthenticateUrl = Common.IBMS_EndPoint.authenticate;
                _entIDMSAPIInput.RoutePath = Common.IBMS_EndPoint.updatePermits;

                var payload = new
                {
                    dateOfBirth = aentCreateOrUpdatePermit.DateOfBirth,
                    endDate = aentCreateOrUpdatePermit.EndDate,
                    firstName = aentCreateOrUpdatePermit.FirstName,
                    gender = aentCreateOrUpdatePermit.Gender,
                    lastName = aentCreateOrUpdatePermit.LastName,
                    nationality = aentCreateOrUpdatePermit.Nationality,
                    passportExpiryDate = aentCreateOrUpdatePermit.PassportExpiryDate,
                    passportNo = aentCreateOrUpdatePermit.PassportNo,
                    permitNo = aentCreateOrUpdatePermit.PermitNo,
                    permitType = aentCreateOrUpdatePermit.PermitType,
                    startDate = aentCreateOrUpdatePermit.StartDate,
                    status = aentCreateOrUpdatePermit.Status
                };
                _entIDMSAPIInput.Data = JsonConvert.SerializeObject(payload);
                string Err;
                _response = _request.Execute(_client, out Err, _entIDMSAPIInput);
                lentCreateOrUpdatePermitResponse = DeserializeJson<entCreateOrUpdatePermitResponse>(_response, out string msg);
                if (string.IsNullOrEmpty(msg))
                {
                    if (lentCreateOrUpdatePermitResponse.ErrorList != null && lentCreateOrUpdatePermitResponse.ErrorList.Count > 0)
                    {
                        lentCreateOrUpdatePermitResponse.Msg = new entIEMessage();
                        lentCreateOrUpdatePermitResponse.Msg.HasError = true;
                        lentCreateOrUpdatePermitResponse.Msg.ErrorMessage.AddRange(CreateErrorList(lentCreateOrUpdatePermitResponse.ErrorList));
                    }
                    else
                    {
                        if (lentCreateOrUpdatePermitResponse != null)
                        {
                            lentCreateOrUpdatePermitResponse.Dateofbirth = IBMSUtility.ConvertToDateBindFormat(Convert.ToString(lentCreateOrUpdatePermitResponse.Dateofbirth), new List<string>());
                        }
                    }
                }
                else
                {
                    lentCreateOrUpdatePermitResponse.Msg = new entIEMessage();
                    lentCreateOrUpdatePermitResponse.Msg.HasError = true;
                    lentCreateOrUpdatePermitResponse.Msg.ErrorMessage.Add(CreateErrorMessage(msg));
                }
                return lentCreateOrUpdatePermitResponse;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }


        public T DeserializeJson<T>(string json, out string eMsg)
        {
            eMsg = string.Empty;
            try
            {
                JToken jsonToken = JToken.Parse(json);
                string jsonString = jsonToken.ToString();

                return JsonConvert.DeserializeObject<T>(jsonString);
            }
            catch (Exception e)
            {
                eMsg = "Internal error at IBMS system.";
                ErrorLog.Instance.WriteErrorLog(json);
                ErrorLog.Instance.WriteErrorLog(e);
                return Activator.CreateInstance<T>();
            }
        }
        public string Serialize(object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }
        private entMsgDetail CreateErrorMessage(string eMsg)
        {
            entMsgDetail lentMsgDetail = new entMsgDetail();
            lentMsgDetail.MsgDescription = eMsg;
            lentMsgDetail.MsgID = 2;
            lentMsgDetail.MsgType = entMessageType.Information;
            return lentMsgDetail;
        }
        private IEnumerable<entMsgDetail> CreateErrorList(RepeatedField<entIBMSMsg> eMsg)
        {
            foreach (var obj in eMsg)
            {
                entMsgDetail lentMsgDetail = new entMsgDetail();
                lentMsgDetail.MsgDescription = obj.MessageDescription;
                lentMsgDetail.MsgID = 2;
                lentMsgDetail.MsgType = entMessageType.Information;
                yield return (lentMsgDetail);
            }
        }
    }
}
