using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using PSDMODULE.PSDModelClass.DateFormat;


namespace PSDMODULE.PSDModelClass.mfasplash
{
    public class mfasplashintApi : BaseApi
    {
        public mfasplashintData Data { get; set; }
        ResponseData _response = new ResponseData();
        public ResponseData mfasplashint(DbContext[] db)
        {
            //responsedata of splash

            return PaymentReleaseDeposit(db);
        }
        public ResponseData PaymentReleaseDeposit(DbContext[] db)
        {
            //release payment api in deposit

            ModelContext glcontext = (ModelContext)db[0];
            dynamic userObject;

            try
            {
                //hash code generation

                var hashCode = new mfaapidata
                {
                    app_No = Data.app_No,
                    Device_Id = Data.Device_Id,
                    //DeviceID= _cache.DeviceId
                };

                string HashString = JsonSerializer.Serialize<mfaapidata>(hashCode).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                string hash = ApiToApi.CreateSHA512(HashString.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

                //string hash = ApiToApi.CreateMD5(HashString.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));
              //  Console.WriteLine(HashString);

                var request = new
                {
                    Type= "SplashRequest",
                    Ver = 1.0,
                    Hash = hash,
                    Data = new 
                    {
                        Data = new mfaapidata
                        {
                            app_No = Data.app_No,
                            Device_Id = Data.Device_Id,
                        }
                    }
                };

                var JsonInput = JsonSerializer.Serialize(request);
                var responseValue = ApiToApi.ApiToApiPSD(HttpMethod.Post, System.Configuration.ConfigurationManager.AppSettings["mfaapi"], JsonInput);
                userObject = JObject.Parse(responseValue);
                string splashtoken = userObject.jwtToken;

                ResponseData response = new ResponseData();
                response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(new { mfasplashtoken = splashtoken});
                response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return response;
            }




            catch (Exception ex)
            {
                //catch block exception

                var message = new { Status = "something went wrong" };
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

            ResponseData Response = PaymentReleaseDeposit(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<mfasplashintData>(Data);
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
