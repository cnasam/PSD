using J2N;
using Microsoft.EntityFrameworkCore;
using Microsoft.TeamFoundation.TestManagement.WebApi;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using PSDMODULE.PSDModelClass.ApplicationFormReprint;
using PSDMODULE.PSDModelClass.DateFormat;
using PSDMODULE.PSDModelClass.ReportPdf;
using StackExchange.Redis;
using System.Diagnostics;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.VoucherPdf
{
    public class VoucherPdfApi : BaseApi
    {
        public VoucherPdfData Data { get; set; }
        ResponseData _response=new ResponseData();
        public ResponseData psdform(DbContext[] db)
        {
            try
            {

                //Api of VoucherPdf

                ModelContext context = (ModelContext)db[0];
                var merger = new ReportEngine();
                var htmlPath = "./PSDModelClass/VoucherPdf/settle.html";
                //api to api call//

                var JsonString = JsonSerializer.Serialize(Data);

                var hashString = GetSerialisedDataBlockWithDeviceToken().Replace(@"\u002B", "+").Replace(@"\u0026", "&");
                var hash = CreateSHA512(hashString);
               // var hash = CreateMD5(hashString);


                var RequestJson = new
                {
                    Type = "voucherform",
                    Ver = 1.0,
                    Hash = hash,
                    JwtToken = JwtToken,
                    Data = new
                    {
                        Data = Data
                    }

                };
                var JsonInput = JsonSerializer.Serialize(RequestJson);
                var responseValue = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["PSDVoucher"], JsonInput);
                var responseJson = JsonSerializer.Deserialize<ResponseData>(responseValue);
                var data = JsonSerializer.Deserialize<ResponseObect>(responseJson.data.GetRawText());

                var JsonDetails = new
                {
                    Header = new
                    {
                        Branchname = context.BranchMasters.Where(x => x.BranchId == _cache.BranchId).Select(x => x.BranchName).SingleOrDefault(),
                        TranID = Data.TransId,
                        Debit = data.totalDebit,
                        Credit = data.totalcredit,
                        Time=ModelContext.getDate().Date.ToString("dd-MM-yyyy"),
                        DateNow=ModelContext.getDate().ToString("hh:mm"),
                        Narration = data.narration,
                    },

                    Rows = data.dtl.Select(x => new
                    {
                        Accountnumber = x.accno,
                        Accountname = x.accname,
                        description = x.description,
                        debit = x.stringdebit == "0" ? string.Empty : x.stringdebit,
                        credit = x.stringcredit == "0" ? string.Empty : x.stringcredit
                    }).ToList()
                };

                string JsonDet = JsonSerializer.Serialize(JsonDetails);

                var JsonStringValue = JsonSerializer.Serialize(responseJson.data);
                var details = merger.GetPDFStream(JsonDet, htmlPath);

                string base64string = Convert.ToBase64String(details);
                ResponseData response = new ResponseData();
                response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(new { base64 = base64string });
                response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                return response;

            }
           
            catch (Exception ex)
            {
                //catching exception//

                _response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(new { status = "Something went wrong" });
                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _response;
            }

        }



        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data
            ResponseData response = psdform(db);
            return response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            Data.Jwt = JwtToken;
            Data.DeviceID = base._cache!.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<VoucherPdfData>(Data);
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;

        }

        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here        {
            // Initialize a list to hold any validation exceptions that occur
            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
    
}
