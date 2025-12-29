using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using PSDMODULE.PSDModelClass.mfasplash;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.mfaqrgenerationint
{
    public class mfaqrgenerationintAPI : BaseApi
    {
        public mfaqrgenerationintData Data { get; set; }
        ResponseData _response = new ResponseData();
        public ResponseData mfaqrgenerationint(DbContext[] db)
        {
            //generation of qr

            return GenerateQr(db);
        }
        public ResponseData GenerateQr(DbContext[] db)
        {
            //responsedata class of qr

            ModelContext glcontext = (ModelContext)db[0];
            dynamic userObject;

            try
            {
                var hashCode = new mfaqrgenerationdata
                {
                    UserCode = Data.UserCode,
                    ApplicationName = Data.ApplicationName,
                    DeviceID = _cache.DeviceId,
                    JWT = _cache.JwtToken
                   
                };

                string HashString = JsonSerializer.Serialize<mfaqrgenerationdata>(hashCode).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                //string hash = ApiToApi.CreateMD5(HashString.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

                string hash = ApiToApi.CreateSHA512(HashString.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));
                // Console.WriteLine(HashString);

                var request = new
                {
                    Type = "QRGenerationRequest",
                    Ver = 1.0,
                    Hash = hash,
                    JwtToken = Data.JwtToken,
                    Data = new
                    {
                        Data = new mfadata
                        {
                            UserCode = Data.UserCode,
                            ApplicationName = Data.ApplicationName,
                            //DeviceID = _cache.DeviceId,
                            //JWT = _cache.JwtToken
                        }
                    }
                };

                var JsonInput = JsonSerializer.Serialize(request);
                var responseValue = ApiToApi.ApiToApiPSD(HttpMethod.Post, System.Configuration.ConfigurationManager.AppSettings["mfaqr"],JsonInput);
                userObject = JObject.Parse(responseValue);
                string qrtoken = userObject.jwtToken;
                string qr = userObject.data.qr;
                string userkey=userObject.data.userkey;



                ResponseData response = new ResponseData();
                response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(new {qrtoken = qrtoken,qr=qr,userkey=userkey});
                response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return response;
            }




            catch (Exception ex)
            {
                //exceptional case of catch

                var message = new { Status = "something went wrong" };
              //  Console.WriteLine(ex.Message);
                _response.responseCode = 400;
                glcontext.ChangeTracker.Clear();
                //begintransaction.CreateSavepoint("status");
                // db.Database.CurrentTransaction.ReleaseSavepoint("transaction");
                glcontext.SaveChanges();
                //begintransaction.Commit();
                var Jsonstring = JsonSerializer.Serialize(message);
                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _response;

            }


        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData Response = GenerateQr(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<mfaqrgenerationintData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here        
            // Initialize a list to hold any validation exceptions that occur

            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}
