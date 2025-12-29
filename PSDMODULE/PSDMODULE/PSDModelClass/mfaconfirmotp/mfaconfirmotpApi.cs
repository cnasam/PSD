using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.mfaconfirmotp
{
    public class mfaconfirmotpApi: BaseApi
    {
        public mfaconfirmotpData Data { get; set; }
        ResponseData _response = new ResponseData();
        public ResponseData verifyotpint(DbContext[] db)
        {
            //api class functionality

            return verifyotp(db);
        }
        

        public ResponseData verifyotp(DbContext[] db)
        {
            ModelContext glcontext = (ModelContext)db[0];
            dynamic userObject;

            try
            {
                //verify otp responsedata function//
                var hashCode = new mfaconfirmotpData
                {
                    UserCode = Data.UserCode,
                    Cotp = Data.Cotp,
                    DeviceID = _cache.DeviceId,
                    JWT = _cache.JwtToken

                };


                string HashString = JsonSerializer.Serialize<mfaconfirmotpData>(hashCode).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                //string hash = ApiToApi.CreateMD5(HashString.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));
                //api to api call//

                string hash = ApiToApi.CreateSHA512(HashString.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));


                var request = new
                {
                    Type = "ConfirmOtpRequest",
                    Ver = 1.0,
                    Hash = hash,
                    JwtToken = Data.JwtToken,
                    Data = new
                    {
                        Data = new confirmdata
                        {
                            UserCode = Data.UserCode,
                            Cotp = Data.Cotp,
                            //DeviceID = _cache.DeviceId,
                            //JWT = _cache.JwtToken
                        }
                    }
                };

                var JsonInput = JsonSerializer.Serialize(request);
                var responseValue = ApiToApi.ApiToApiPSD(HttpMethod.Post, System.Configuration.ConfigurationManager.AppSettings["mfaotpconfirm"], JsonInput);
                userObject = JObject.Parse(responseValue);
                string verifyotptoken = userObject.jwtToken;
                //string qr = userObject.data.qr;
                //string userkey = userObject.data.userkey;



                ResponseData response = new ResponseData();
                response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(new { verifyotptoken = verifyotptoken});
                response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return response;
            }



            

            catch (Exception ex)
            {
                //exceptional  case of api//

                var message = new { Status = "something went wrong" };
                _response.responseCode = 400;
                glcontext.ChangeTracker.Clear();
                glcontext.SaveChanges();
                var Jsonstring = JsonSerializer.Serialize(message);
                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _response;

            }


        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData Response = verifyotp(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object

            Data.DeviceID = _cache.DeviceId;
            Data.JWT = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<mfaconfirmotpData>(Data);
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
