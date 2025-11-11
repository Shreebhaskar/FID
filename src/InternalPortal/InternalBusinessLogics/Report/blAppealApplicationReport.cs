
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public static class blAppealApplicationReport
    {
        public static entByteData GenerateAppealApplicationReport(entAppealApplicationReport request)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                entReportRequest lentReportRequest = new entReportRequest();
                PrepareRequestReportAppealApplicationReport(ref lentReportRequest, request);
                entReportResponse lentBiReportResponse = new srvMasterServiceUtility().GenerateBiReports(lentReportRequest);
                if (lentBiReportResponse != null)
                {
                    lentByteData.FileName = lentBiReportResponse.FileName;
                    lentByteData.ContentType = lentBiReportResponse.ContentType;
                    lentByteData.ByteData = lentBiReportResponse.ByteData;
                    lentByteData.Msg = lentBiReportResponse.Msg;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lentByteData;
        }

        private static void PrepareRequestReportAppealApplicationReport(ref entReportRequest lentBiReportRequest, entAppealApplicationReport request)
        {
            lentBiReportRequest.ReportPath = "/FID/AppealApplicationReport";
            lentBiReportRequest.FilePath = @""; // 
            lentBiReportRequest.WriteFileFlag = false;
            lentBiReportRequest.FileFormat = request.FileFormat;
            lentBiReportRequest.Parameters.AddRange(GetAppealApplicationReportParameter(request));
        }

        private static List<entReportParameters> GetAppealApplicationReportParameter(entAppealApplicationReport request)
        {
            List<entReportParameters> parameters = new List<entReportParameters>();
            entReportParameters lentBiReportParameters = null;

            //START_DATE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "START_DATE";
            lentBiReportParameters.Value = request.StartDate;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //END_DATE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "END_DATE";
            lentBiReportParameters.Value = request.EndDate;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //APPLICATION_TYPE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "APPLICATION_TYPE";
            lentBiReportParameters.Value = request.ApplicationType;
            lentBiReportParameters.Type = entReportDataType.String;
            parameters.Add(lentBiReportParameters);



            return parameters;
        }

    }
}


