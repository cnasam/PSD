

using static RedisCacheDemo.RedisCacheStore;
using Microsoft.EntityFrameworkCore;
using PSDMODULE.Redis;
using System.Text.Json;
using System.Text;

namespace PSDMODULE
{
    public class BaseApi
    {
        private string? _jwtToken;
        protected Redis.CacheData? _cache;
        private string _Hash = string.Empty;

        //property function using get and set method//

        public string? JwtToken { get => _jwtToken; set => _jwtToken = GetAPIState(value!); }
        public string Hash { get => _Hash; set => _Hash = value; }

 

        private string GetAPIState(string Token)
        {
            //generate token using token management//

            string uniqueKey = TokenManager.TokenManagement.Extract(Token);
            _cache = JsonSerializer.Deserialize<Redis.CacheData>(RedisRun.Get(uniqueKey, null!))!;
            return Token;
        }
        

        protected virtual bool ValidToken()
        {
            //validate the token using validate token function//
            var id = TokenManager.TokenManagement.ValidateToken(_jwtToken!);
            bool TokenValid = _cache!.UserId == TokenManager.TokenManagement.ValidateToken(_jwtToken!);
          
            return TokenValid;
        }
        public IResult Get(DbContext[] db)
        {
            //customised get functionality
            return CustomisedGet(db);
        }

        

        protected bool ValidateHash()
        
        {
            //validate hash using salt and data class//

            string ReceviedHash = _Hash;
            bool Result = false;
            string _serialisedDataBlock = GetSerialisedDataBlockWithDeviceToken().Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\u003E", ">").Replace(@"\u003C", "<").
                Replace(@"u002B", "+").Replace(@"u0026", "&").Replace(@"u003E", ">").Replace(@"u003C", "<");//String.Concat(GetSerialisedDataBlockWithDeviceToken().Where(c => !Char.IsWhiteSpace(c)));//GetSerialisedDataBlockWithDeviceToken();

           // string _generatedHash = CreateMD5(_serialisedDataBlock);

            string _generatedHash = CreateSHA512(_serialisedDataBlock);


            Result = ReceviedHash == _generatedHash;
            return Result;
        }

       // Hash using create md5 algorithm//

    //    public string CreateMD5(string input)
    //{
    //    // Use input string to calculate MD5 hash
    //    using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
    //    {
    //        byte[] inputBytes = Encoding.ASCII.GetBytes(input);
    //        byte[] hashBytes = md5.ComputeHash(inputBytes);

    //        return Convert.ToHexString(hashBytes); // .NET 5 +
    //    }
    //}

        public string CreateSHA512(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.SHA512 sha512 = System.Security.Cryptography.SHA512.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = sha512.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes);  // .NET 5+
            }
        }

        protected virtual string GetSerialisedDataBlockWithDeviceToken()
        {
            //serialize token using GetSerialisedDataBlockWithDeviceToken and must be implemented in inherited class//

            throw new NotImplementedException();
        }

       

        protected virtual IResult CustomisedGet(DbContext[] db)
        {
            //must be implemented inherited class//
            throw new NotImplementedException("MustImplment this function");
        }

        

        public IResult Validate(DbContext[] db)
        {
            //must be implemented inherited class//

            List<Exception> Exceptions = new List<Exception>();
            IResult _APIResult = Results.BadRequest("API Failed");

            if (ValidToken() && ValidateHash())
            {

                Exceptions = CustomisedValidate(db);

                if (Exceptions.Count > 0)
                {
                    _APIResult = OnValidationFailed(db, Exceptions);
                }
                else
                {
                    ResponseData _Response = OnValidationSuccess(db);


                    string DeviceToken = _cache.DeviceId;
                    int _ResponseCode = _Response.responseCode;
                    _Response.responseCode = 0;
                    _Response.deviceToken = DeviceToken;

                   

                    if (_jwtToken == null)
                    {
                        //validate token is null or not//

                        var newUniqueKey = Guid.NewGuid().ToString();
                        _Response.jwtToken = TokenManager.TokenManagement.GenerateToken(_cache.DeviceId, newUniqueKey);
                        RedisRun.Set(newUniqueKey, JsonSerializer.Serialize(_cache));
                    }

                   

                    else if (_cache.LogoutStatus == true)
                    {

                        //logout status is true//

                        var newCache = _cache;
                        newCache.LogoutStatus = false;

                        var newUniqueId = Guid.NewGuid().ToString();
                        _cache = new CacheData { };

                        _Response.jwtToken = TokenManager.TokenManagement.GenerateToken(newCache.DeviceId, newUniqueId);

                        string UniqueKey = TokenManager.TokenManagement.Extract(_jwtToken);
                        RedisRun.Set(UniqueKey, JsonSerializer.Serialize(_cache));
                        RedisRun.Set(newUniqueId, JsonSerializer.Serialize(newCache));



                    }
                    
                    else if (_cache.UserId == null)
                    {
                        //if userid is null//

                        var newuniquekey = Guid.NewGuid().ToString();

                        _Response.jwtToken = TokenManager.TokenManagement.GenerateToken(_cache.DeviceId, newuniquekey);

                        RedisRun.Set(newuniquekey, JsonSerializer.Serialize(_cache));

                    }
                    
                    else
                    {
                        //if userid is not null generate a guid//

                        var newuniquekey = Guid.NewGuid().ToString();

                        _Response.jwtToken = TokenManager.TokenManagement.GenerateToken(_cache.UserId, newuniquekey);
                        _cache.JwtToken = _Response.jwtToken;

                        RedisRun.Set(newuniquekey, JsonSerializer.Serialize(_cache));

                    }



                    try
                    {



                        string responseData = JsonSerializer.Serialize(_Response.data);
                        string _Element = responseData;

                        Newtonsoft.Json.Linq.JObject jsonObject;

                        int _ElementCount = responseData.Count();
                        if (_ElementCount > 0)
                        {
                            _Element = Newtonsoft.Json.JsonConvert.SerializeObject(new { Data = _Element });
                        }

                        jsonObject = (Newtonsoft.Json.Linq.JObject)Newtonsoft.Json.JsonConvert.DeserializeObject(_Element);


                        // jsonObject = JsonConvert.DeserializeObject<dynamic>(_Response.data);   //JsonSerializer.Deserialize<dynamic>(_Response.data);
                        jsonObject.Add("JWTToken", _Response.jwtToken);
                        jsonObject.Add("DeviceToken", _Response.deviceToken);


                        string jsonString = Newtonsoft.Json.JsonConvert.SerializeObject(jsonObject);//Replace("u0022","\"");

                        jsonObject = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonString);
                        // jsonString= Newtonsoft.Json.JsonConvert.SerializeObject(jsonObject);
                        _Response.hash = CreateSHA512(jsonString.Replace(@"\", "").Replace("\"{", "{").Replace("}\"", "}").Replace("\"[{", "[{").Replace("}]\"", "}]").Replace("\"[", "[").Replace("]\"", "]").Replace(@"u0026", "&").Replace(@"u003E", ">").Replace(@"u003C", "<").Replace(@"u002B", "+"));
                        //_Response.hash = CreateMD5(jsonString.Replace(@"\", "").Replace("\"{", "{").Replace("}\"", "}").Replace("\"[{", "[{").Replace("}]\"", "}]").Replace("\"[", "[").Replace("]\"", "]").Replace(@"u0026", "&").Replace(@"u003E", ">").Replace(@"u003C", "<").Replace(@"u002B", "+"));

                        //Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(jsonObject));
                    }
                    catch (Exception)
                    {
                        throw;
                    }



                    _Response.deviceToken = String.Empty;

                 
                    switch (_ResponseCode)
                    {
                        //response code status like 404,400 and 200//
                        case 404: 
                            _APIResult = Results.NotFound(_Response);
                            break;
                        case 400:
                            _APIResult = Results.BadRequest(_Response);
                            break;
                        case 200://success 
                            _APIResult = Results.Ok(_Response);
                            break;

                    }

                }
            }
            else
            {
                //401 is the code for unauthorised//

                _APIResult = Results.Unauthorized();
            }
            return _APIResult;
        }




        

        protected virtual IResult OnValidationFailed(DbContext[] db, List<Exception> Exceptions)
        {
            //if the token is invalid go to OnValidationFailed function//
            StringBuilder ErrBuilder = new StringBuilder();
            ErrBuilder.AppendLine("This Api is failed because of following reasons");
            foreach (Exception Validation in Exceptions)
            {
                ErrBuilder.AppendLine(Validation.Message);
            }
            string ErrorMsg = ErrBuilder.ToString();


            return Results.BadRequest(ErrorMsg);
        }
        

        protected virtual List<Exception> CustomisedValidate(DbContext[] db)
        {
            //must implemented in the inherited class//
            throw new NotImplementedException("MustImplement this function");
        }
        

        protected virtual ResponseData OnValidationSuccess(DbContext[] db)
        {
            //must implemented in the inherited class//

            throw new NotImplementedException("MustImplement this function");
        }
    }
}
