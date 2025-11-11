using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Linq;
using System.Threading.Tasks; 

namespace MasterAPI.Controllers
{
    [ApiController]
    [Route("Master")]
    public class MasterController : ControllerBase
    {
        
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public MasterController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }
        #region Token
        [HttpPost]
        [Route("token/GetJWT")]
        [SwaggerOperation(Tags = new[] { "Master" })]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetJwt(entCredential lentEmployerCredentials)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entStringData token = await client1.GetJwtAsync(lentEmployerCredentials, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(token));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region Address

        [HttpGet]
        [Route("address/createnewaddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAddress))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "createNewAddress")]
        public async Task<IActionResult> createNewAddress()
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entAddress lentAddress = await client1.CreateNewAddressAsync(empty, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentAddress));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        [HttpPost]
        [Route("address/saveaddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAddress))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "saveAddress")]
        public async Task<IActionResult> SaveAddress(entAddress aentAddress)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entAddress lentAddress = await client1.SaveAddressAsync(aentAddress, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentAddress));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }



        [HttpPost]
        [Route("address/openaddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAddress))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "OpenAddress")]
        public async Task<IActionResult> OpenAddress(entLongData aentLongData)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entAddress lentAddress = await client1.OpenAddressAsync(aentLongData, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentAddress));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        #endregion

        #region Address Cascading

        #region Country-By-AddressType

        [HttpPost]
        [Route("address/getcountrybyaddresstype")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLClass))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "GetCountryByAddressType")]
        public async Task<IActionResult> GetCountryByAddressType(entStringData aReceivedBranch)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entDDLClass lentEmployerApplicationDDLData = await client1.GetCountryByTypeAsync(aReceivedBranch, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentEmployerApplicationDDLData));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        #endregion

        #region Province-By-Country

        [HttpPost]
        [Route("address/getprovincebycountry")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLClass))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "GetProvinceByCountry")]
        public async Task<IActionResult> GetProvinceByCountry(entStringData aReceivedBranch)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entDDLClass lentEmployerApplicationDDLData = await client1.GetProvinceByCountryAsync(aReceivedBranch, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentEmployerApplicationDDLData));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        #endregion
      
        #region Location-By-Island

        [HttpPost]
        [Route("address/getlocationbyisland")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLClass))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "GetLocationByIsland")]
        public async Task<IActionResult> GetLocationByIsland(entStringData aReceivedBranch)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entDDLClass lentEmployerApplicationDDLData = await client1.GetLocationByIslandAsync(aReceivedBranch, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentEmployerApplicationDDLData));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        #endregion

        #region Muncipality-By-Location

        [HttpPost]
        [Route("address/getmuncipalitybylocation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLClass))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Address" }, Summary = "GetMuncipalityByLocation")]
        public async Task<IActionResult> GetMuncipalityByLocation(entStringData aReceivedBranch)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entDDLClass lentEmployerApplicationDDLData = await client1.GetMuncipalityByLocationAsync(aReceivedBranch, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentEmployerApplicationDDLData));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        #endregion


        #endregion

        #region FileDocument

        [HttpGet]
        [Route("document/createnewdocumentfile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDocumentFile))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Document" }, Summary = "CreateNewDocumentFile")]
        public async Task<IActionResult> CreateNewDocumentFile()
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entDocumentFile lentDocumentFile = await client1.CreateNewDocumentFileAsync(empty, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentDocumentFile));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        [HttpPost]
        [Route("document/savedocumentfile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDocumentFile))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Document" }, Summary = "SaveDocumentFile")]
        public async Task<IActionResult> SaveDocumentFile(entDocumentFile aentDocumentFile)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entDocumentFile lentDocumentFile = await client1.SaveDocumentFileAsync(aentDocumentFile, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentDocumentFile));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        [HttpPost]
        [Route("document/opendocumentfile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDocumentFile))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Document" }, Summary = "OpenDocumentFile")]
        public async Task<IActionResult> OpenDocumentFile(entLongData request)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entDocumentFile lentDocumentFile = await client1.OpenDocumentFileByDocumentFileIdAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentDocumentFile));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

       

        [HttpPost]
        [Route("document/deletedocumentfile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDocumentFile))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Document" }, Summary = "DeleteDocumentFile")]
        public async Task<IActionResult> DeleteDocumentFile(entLongData request)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entDocumentFile lentDocumentFile = await client1.DeleteDocumentFileByDocumentFileIdAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentDocumentFile));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        #endregion

        #region FilePhoto

        [HttpGet]
        [Route("photo/createnewphotofile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPhotoFile))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Photo" }, Summary = "CreateNewPhotoFile")]
        public async Task<IActionResult> CreateNewPhotoFile()
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entPhotoFile lentPhotoFile = await client1.CreateNewPhotoFileAsync(empty, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentPhotoFile));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        [HttpPost]
        [Route("photo/savephotofile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPhotoFile))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Photo" }, Summary = "SavePhotoFile")]
        public async Task<IActionResult> SavePhotoFile(entPhotoFile aentPhotoFile)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entPhotoFile lentPhotoFile = await client1.SavePhotoFileAsync(aentPhotoFile, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentPhotoFile));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        [HttpPost]
        [Route("photo/openphotofile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPhotoFile))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Photo" }, Summary = "OpenPhotoFile")]
        public async Task<IActionResult> OpenPhotoFile(entLongData request)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entPhotoFile lentPhotoFile = await client1.OpenPhotoFileByPhotoFileIdAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentPhotoFile));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }
       

        [HttpPost]
        [Route("photo/deletephotofile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPhotoFile))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Photo" }, Summary = "DeletePhotoFile")]
        public async Task<IActionResult> DeletePhotoFile(entLongData request)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty empty = new Empty();
                entPhotoFile lentPhotoFile = await client1.DeletePhotoFileByPhotoFileIdAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentPhotoFile));
            }

            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }

        }

        #endregion
    }
}
