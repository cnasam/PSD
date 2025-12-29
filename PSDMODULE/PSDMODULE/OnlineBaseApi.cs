using static RedisCacheDemo.RedisCacheStore;
using System.Text;
using System.Text.Json;

using PSDMODULE.Redis;
using Microsoft.EntityFrameworkCore;

namespace PSDMODULE
{
    public class OnlineBaseApi
    {
        private string _jwtToken;
        protected Redis.CacheData _cache;
        private string _Hash = string.Empty;

        public string JwtToken { get => _jwtToken; set => _jwtToken = GetAPIState(value); }
        public string Hash { get => _Hash; set => _Hash = value; }

        private string GetAPIState(string Token)
        {
            //generate token using token management//

            string uniqueKey = TokenManager.TokenManagement.Extract(Token);
            _cache = JsonSerializer.Deserialize<Redis.CacheData>(RedisRun.Get(uniqueKey, null));
            //_cache=Json
            return Token;
        }

        protected virtual bool ValidToken()
        {
            //validate the token using validate token function//

            var id = TokenManager.TokenManagement.ValidateToken(_jwtToken);
            bool TokenValid = _cache.UserId == TokenManager.TokenManagement.ValidateToken(_jwtToken);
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
            string _serialisedDataBlock = GetSerialisedDataBlockWithDeviceToken().Replace(@"\u002B", "+").Replace(@"\u0026", "&");//String.Concat(GetSerialisedDataBlockWithDeviceToken().Where(c => !Char.IsWhiteSpace(c)));//GetSerialisedDataBlockWithDeviceToken();

           // string _generatedHash = CreateSHA512(_serialisedDataBlock);

            string _generatedHash = CreateMD5(_serialisedDataBlock);
          //  Console.WriteLine(GetSerialisedDataBlockWithDeviceToken().Replace(@"\u002B", "+").Replace(@"\u0026", "&"));
            Result = ReceviedHash == _generatedHash;
            return Result;
        }


        //public string CreateSHA512(string input)
        //{
        //    // Use input string to calculate MD5 hash
        //    using (System.Security.Cryptography.SHA512 sha512 = System.Security.Cryptography.SHA512.Create())
        //    {
        //        byte[] inputBytes = Encoding.UTF8.GetBytes(input);
        //        byte[] hashBytes = sha512.ComputeHash(inputBytes);
        //        return Convert.ToHexString(hashBytes);  // .NET 5+
        //    }
        //}
        public string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                return Convert.ToHexString(hashBytes); // .NET 5 +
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
                    OnlineResponseData _Response = OnValidationSuccess(db);

                    

                    int _ResponseCode = _Response.responseCode;
                    _Response.responseCode = 0;
                   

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


                      

                        string jsonString = Newtonsoft.Json.JsonConvert.SerializeObject(jsonObject);//Replace("u0022","\"");

                        jsonObject = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonString);
                        // Console.WriteLine(jsonString.Replace(@"\", "").Replace("\"{", "{").Replace("}\"", "}").Replace("\"[{", "[{").Replace("}]\"", "}]").Replace("\"[", "[").Replace("]\"", "]").Replace(@"u0026", "&").Replace(@"u002B", "+"));
                        //  _Response.hash = CreateSHA512(jsonString.Replace(@"\", "").Replace("\"{", "{").Replace("}\"", "}").Replace("\"[{", "[{").Replace("}]\"", "}]").Replace("\"[", "[").Replace("]\"", "]").Replace(@"u0026", "&").Replace(@"u002B", "+"));
                        _Response.hash = CreateMD5(jsonString.Replace(@"\", "").Replace("\"{", "{").Replace("}\"", "}").Replace("\"[{", "[{").Replace("}]\"", "}]").Replace("\"[", "[").Replace("]\"", "]").Replace(@"u0026", "&").Replace(@"u002B", "+"));

                    }
                    catch (Exception Ex)
                    {
                        //exceptional case

                        throw new MyException("BaseApi Exception",Ex);
                       // throw Ex;
                    }


                    
                    switch (_ResponseCode)
                    {
                        //switch case

                        case 404:
                            _APIResult = Results.NotFound(_Response);
                            break;
                        case 400:
                            _APIResult = Results.BadRequest(_Response);
                            break;
                        case 200:
                            _APIResult = Results.Ok(_Response);
                            break;

                    }

                }
            }
            else
            {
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

        protected virtual OnlineResponseData OnValidationSuccess(DbContext[] db)
        {
            //must implemented in the inherited class//

            throw new NotImplementedException("MustImplement this function");
        }
    }
}

