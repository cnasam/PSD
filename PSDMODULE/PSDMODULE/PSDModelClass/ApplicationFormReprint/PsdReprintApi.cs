using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.PSDBHapprove;
using PSDMODULE.Redis;
using System.Text.Json;
using static RedisCacheDemo.RedisCacheStore;
using TokenManager;
using PSDMODULE.PSDModelClass.ReportPdf;
using Confluent.Kafka;
using PSDMODULE.PSDModelClass.ApiToApiClass;

namespace PSDMODULE.PSDModelClass.ApplicationFormReprint
{
    public class PsdReprintApi : BaseApi
    {
        public PsdReprintData Data { get; set; }
        ResponseData responseData = new ResponseData();

        public ResponseData get(DbContext[] db)
        {
            //responsedata function

            return reprintapplication(db);
        }

        public ResponseData reprintapplication(DbContext[] db)
        {
            try  
            {
                // PSD reprint code
                var merger = new ReportEngine();
                var htmlPath = "./PSDModelClass/ApplicationFormReprint/psdsampleApplicationform.html";

                ModelContext modelcontext = (ModelContext)db[0];


               // Console.WriteLine(GetSerialisedDataBlockWithDeviceToken().Replace(@"\u002B", "+").Replace(@"\u0026", "&"));
                var hashString = GetSerialisedDataBlockWithDeviceToken().Replace(@"\u002B", "+").Replace(@"\u0026", "&");
                 var hash = CreateSHA512(hashString);
                 //var hash = CreateMD5(hashString);


                var RequestJson = new
                {
                    Type = "PSDApplicationReprint",
                    Ver = 1.0,
                    Hash = hash,
                    JwtToken = JwtToken,
                    Data = new
                    {
                        Data = Data
                    }
                };

                var JsonInput = JsonSerializer.Serialize(RequestJson);

                var responseValue = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["GetPSDApplicationForm"], JsonInput);
                var responseJson = JsonSerializer.Deserialize<ResponseData>(responseValue);
                var data = JsonSerializer.Deserialize<CombinedClass>(responseJson.data.GetRawText()); // psd reprint application api to api response.
                /*var customerdata = modelcontext.Customers.Where(x => x.CustId == Data.customerId).Select(x => new
                {
                    name = x.Name,
                    fathusname = x.FatHus,
                    address = x.HouseName,
                    customerid= x.CustId,
                    locality = x.Locality,
                    landmark = x.LandMark
                }).SingleOrDefault();

                var branchdata = modelcontext.BranchMasters.Where(x => x.BranchId == _cache.BranchId).Select(x => new
                {
                    branchid = x.BranchId,
                    branchname = x.BranchName,
                    branchaddress = x.BranchAdd1,
                    phone1 = x.Phone1,
                    phone2 = x.Phone2,
                }).SingleOrDefault();*/

               /* var psdModule = modelcontext.PrivilagedSdDepositMsts.Where(x => x.CustId == Data.CustomerID).Select(x => new
                {
                    referenceid = x.DepositId
                }).SingleOrDefault();*/


               /* var customerdetails = modelcontext.CustomerDetails.Where(x => x.CustId == Data.customerId).Select(x => new
                {
                    pannumber = x.Pan,
                    dob = x.DateOfBirth,
                    email = x.EmailId
                }).SingleOrDefault();*/

               /* var combineddata = new
                {
                    Name = customerdata.name,
                    FatHusName = customerdata.fathusname,
                    Address = customerdata.address,
                    CustomerId = customerdata.customerid,
                    BranchId = branchdata.branchid,
                    BranchName = branchdata.branchname,
                    BranchAddress = branchdata.branchaddress,
                    Phone1 = branchdata.phone1,
                    Phone2 = branchdata.phone2,
                    pan = customerdetails.pannumber,
                    dateofbirth=customerdetails.dob.Value.Date,
                    emailid=customerdetails.email,
                    refid=psdModule.referenceid,
                    locality=customerdata.locality,
                    landmark = customerdata.landmark,
                    
                    
                };
               */
               
                //var JsonResponse = JsonSerializer.Serialize(combineddata);
                //var data  = JsonSerializer.Deserialize<ResponseData>(JsonResponse);
                //var sample = JsonSerializer.Deserialize<CombinedClass>(data.data.GetRawText());

                var Jsondetails = new 
                {
                    // uses to add this into html page
                    Header = new
                    {
                        branchaddress=data.branchaddress,
                        branchadd1 = data.branchadd1,
                        branchadd2 = data.branchadd2,
                        branchadd3 = data.branchadd3,
                        branchadd4 = data.branchadd4,
                        branchadd5 = data.branchadd5,
                        branchname = data.branchname,
                        customerid= data.customerid,
                        name=data.customername,
                        fathusname=data.fathus,
                        address=data.address,
                        phone1= data.customerphone1,
                        phone2=data.customerphone2,
                        pannumber=data.pannumber,
                        dob=data.dob,
                        email=data.email,
                        referenceid=Data.documentId,
                        locality = data.locality,
                        landmark = data.landmark,
                        branchphone = data.branchphone1,
                        pincode=data.pincode,
                    }
                };

                string JsonDet= JsonSerializer.Serialize(Jsondetails);
              //  var JsonStringValue = JsonSerializer.Serialize(data.data);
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
                // exceptional case of specified api class

                var message = new { status = "Something went wrong" };
                var JsonResponse = JsonSerializer.Serialize(message);
                responseData.data = JsonSerializer.Deserialize<dynamic>(JsonResponse);
                return responseData;
            }
        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData _Response = get(db);
            return _Response;

        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            Data.DeviceID = base._cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PsdReprintData>(Data);
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }

        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here        
            // Initialize a list to hold any validation exceptions that occur

            List<Exception> FailedValidations = new List<Exception>();

            return FailedValidations;
        }
    }
}
