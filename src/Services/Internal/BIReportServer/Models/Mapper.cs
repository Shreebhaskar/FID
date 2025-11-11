using ApplicationEntity;
using ApplicationObjects;
using Galaxy.Common;
using Google.Protobuf;

namespace ReportServerService
{
    public partial class busReportRequest
    {
        public void GetBus(entReportRequest request)
        {
            Mapper.GetProto(request,this);
            if (request.Parameters != null && request.Parameters.Count > 0)
            {
                foreach (var parameter in request.Parameters)
                {
                    busReportParameters lbusReportParameters = new busReportParameters();
                    lbusReportParameters.GetBus(parameter);
                    this.ilstbusReportParameters.Add(lbusReportParameters);
                }
            }
        }
    }
    public partial class busReportResponse
    {
        public void GetBus(entReportResponse request)
        {
            Mapper.GetBus(request, this);
        }
        public entReportResponse GetProto()
        {
            entReportResponse lentReportResponse = new entReportResponse();
            Mapper.GetProto(this, lentReportResponse);
            if (this.byteData != null && this.byteData.Count() > 0)
            {
                lentReportResponse.ByteData = ByteString.CopyFrom(this.byteData);
            }
            CommonMapper.SetMessages(this, lentReportResponse);
            return lentReportResponse;
        }
    }
    public partial class busReportParameters
    {
        public void GetBus(entReportParameters request)
        {
            Mapper.GetBus(request, this);
            this.Type = (ReportDataType)request.Type;
        }
        public entReportParameters GetProto(entReportParameters request)
        {
            entReportParameters lentReportParameters = new entReportParameters();
            Mapper.GetProto(this, request);
            return lentReportParameters;
        }
    }
}
