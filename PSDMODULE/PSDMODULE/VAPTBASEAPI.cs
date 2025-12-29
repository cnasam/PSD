using Microsoft.EntityFrameworkCore;
using PSDMODULE.Redis;
using static RedisCacheDemo.RedisCacheStore;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;

namespace PSDMODULE
{
    public class VAPTBASEAPI
    {

        private string? _jwtToken;
        protected Redis.CacheData? _cache;
        private string _Hash = string.Empty;

        public string? JwtToken { get => _jwtToken; set => _jwtToken = GetAPIState(value!); }
        public string Hash { get => _Hash; set => _Hash = value; }

        private string GetAPIState(string Token)
        {
            //generate token using token management//

            string uniqueKey = TokenManager.TokenManagement.Extract(Token);
            _cache = JsonSerializer.Deserialize<Redis.CacheData>(RedisRun.Get(uniqueKey, null!))!;
            //_cache=Json
            return Token;
        }

       

        private static Dictionary<string, int> _tokenUsageCount = new();

        protected virtual bool ValidToken()
        {
            //validate the token using validate token function//

            var userId = TokenManager.TokenManagement.ValidateToken(_jwtToken!);

            // Check if token is valid for the user
            bool tokenValid = _cache!.UserId == userId;

            if (!tokenValid)
                return false;

            // Track usage count
            if (!_tokenUsageCount.ContainsKey(_jwtToken))
            {
                _tokenUsageCount[_jwtToken] = 1;
            }
            else if (_tokenUsageCount[_jwtToken] < 1)
            {
                _tokenUsageCount[_jwtToken]++;
            }
            else
            {
                // Token has already been used twice
                return false;
            }

            return true;
        }
        public IResult Get(DbContext[] db)
        {
            // CustomisedGet

            return CustomisedGet(db);
        }

        protected bool ValidateHash()
        {

            // Store the received hash value
            string ReceviedHash = _Hash;
            // Serialize the data block and normalize special characters

            bool Result = false;
            string _serialisedDataBlock = GetSerialisedDataBlockWithDeviceToken().Replace(@"\u002B", "+").Replace(@"\u0026", "&");//String.Concat(GetSerialisedDataBlockWithDeviceToken().Where(c => !Char.IsWhiteSpace(c)));//GetSerialisedDataBlockWithDeviceToken();
           // string _generatedHash = CreateMD5(_serialisedDataBlock);

            string _generatedHash = CreateSHA512(_serialisedDataBlock);
           // Console.WriteLine(GetSerialisedDataBlockWithDeviceToken().Replace(@"\u002B", "+").Replace(@"\u0026", "&"));
            Result = ReceviedHash == _generatedHash;
            return Result;
        }

        //public string CreateMD5(string input)
        //{
        //    // Use input string to calculate MD5 hash
        //    using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
        //    {
        //        //encoding using compute hash

        //        byte[] inputBytes = Encoding.ASCII.GetBytes(input);
        //        byte[] hashBytes = md5.ComputeHash(inputBytes);

        //        return Convert.ToHexString(hashBytes); // .NET 5 +
        //    }
        //}

        public string CreateSHA512(string input)//--cast change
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
            // for SerialisedDataBlockWithDeviceToken

            throw new NotImplementedException();
        }

        protected virtual IResult CustomisedGet(DbContext[] db)
        {
            //customised get functionality

            throw new NotImplementedException("MustImplment this function");
        }

        public IResult Validate(DbContext[] db)
        {
            //validating function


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
                        //check the token is null

                        var newUniqueKey = Guid.NewGuid().ToString();
                        _Response.jwtToken = TokenManager.TokenManagement.GenerateToken(_cache.DeviceId, newUniqueKey);
                        _cache.JwtList.Add(JwtToken);
                        RedisRun.Set(newUniqueKey, JsonSerializer.Serialize(_cache));
                    }

                    else if (_cache.LogoutStatus == true)
                    {
                        //logout status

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

                        var newuniquekey = Guid.NewGuid().ToString();

                        _Response.jwtToken = TokenManager.TokenManagement.GenerateToken(_cache.DeviceId, newuniquekey);
                        _cache.JwtList.Add(JwtToken);

                        RedisRun.Set(newuniquekey, JsonSerializer.Serialize(_cache));


                    }
                    else
                    {

                        var newuniquekey = Guid.NewGuid().ToString();

                        _Response.jwtToken = TokenManager.TokenManagement.GenerateToken(_cache.UserId, newuniquekey);
                        _cache.JwtToken = _Response.jwtToken;
                        _cache.JwtList.Add(JwtToken);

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
                       // _Response.hash = CreateMD5(jsonString.Replace(@"\", "").Replace("\"{", "{").Replace("}\"", "}").Replace("\"[{", "[{").Replace("}]\"", "}]").Replace("\"[", "[").Replace("]\"", "]").Replace(@"u0026", "&").Replace(@"u003E", ">").Replace(@"u003C", "<").Replace(@"u002B", "+"));


                        _Response.hash = CreateSHA512(jsonString.Replace(@"\", "").Replace("\"{", "{").Replace("}\"", "}").Replace("\"[{", "[{").Replace("}]\"", "}]").Replace("\"[", "[").Replace("]\"", "]").Replace(@"u0026", "&").Replace(@"u003E", ">").Replace(@"u003C", "<").Replace(@"u002B", "+"));
                    }
                    catch (Exception)
                    {
                        //exception throwing
                        throw new Exception("Exception in baseapi");//cast
                        //throw;
                    }



                    _Response.deviceToken = String.Empty;



                    

                    var serializeencrypt = JsonSerializer.Serialize(_Response);
                    ////encrypt
                    var encryptResponse = EncryptAES(serializeencrypt);


                    switch (_ResponseCode)
                    {
                        //switch statement
                        case 404:
                            _APIResult = Results.NotFound(_Response);
                            break;
                        case 400:
                            _APIResult = Results.BadRequest(_Response);
                            break;
                        case 200:
                            _APIResult = Results.Ok(encryptResponse);
                            break;

                    }

                }
            }
            else
            {
                //unauthorized 
                _APIResult = Results.Unauthorized();
            }
            return _APIResult;
        }





        protected virtual IResult OnValidationFailed(DbContext[] db, List<Exception> Exceptions)
        {
            //must implemented in the inherited class//

            StringBuilder ErrBuilder = new StringBuilder();
            ErrBuilder.AppendLine("This Api is failed because of following reasons");
            foreach (Exception Validation in Exceptions)
            {
                ErrBuilder.AppendLine(Validation.Message);
            }
            string ErrorMsg = ErrBuilder.ToString();

          //  Console.WriteLine(ErrorMsg);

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




        public static string decrypt(string ciphertext)
        {
            //decryption using specified key

            var key = System.Configuration.ConfigurationManager.AppSettings["encryptKey"];
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = new byte[16]; // IV for AES CBC mode must be 16 bytes
            byte[] ciphertextBytes = Convert.FromBase64String(ciphertext);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                byte[] decryptedBytes;
                using (var ms = new System.IO.MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(ciphertextBytes, 0, ciphertextBytes.Length);
                    }
                    decryptedBytes = ms.ToArray();
                }

                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }

        //==================================================================

        public static string decryptsample(string ciphertext)
        {
            if (string.IsNullOrEmpty(ciphertext))
                throw new ArgumentException("Ciphertext is empty");

            // Optional: Replace spaces with +, as URL-safe transmission sometimes does this
            ciphertext = ciphertext.Replace(" ", "+");

            // STRICT VALIDATION: Only allow valid Base64 characters
            // Valid chars: A-Z, a-z, 0-9, +, /, = (padding)
            var validBase64Regex = new System.Text.RegularExpressions.Regex("^[A-Za-z0-9+/=]+$");
            if (!validBase64Regex.IsMatch(ciphertext))
            {
                throw new FormatException("Invalid encrypted data format: contains invalid characters");
            }

            // Additional check: Length must be multiple of 4 (standard Base64 requirement)
            if (ciphertext.Length % 4 != 0)
            {
                // Some implementations allow missing padding, so optionally auto-add
                // But better to reject or fix it explicitly
                int paddingNeeded = (4 - (ciphertext.Length % 4)) % 4;
                ciphertext += new string('=', paddingNeeded);
            }

            // Now safe to decode
            byte[] ciphertextBytes;
            try
            {
                ciphertextBytes = Convert.FromBase64String(ciphertext);
            }
            catch (FormatException ex)
            {
                throw new FormatException("Invalid Base64 encoding in encrypted data", ex);
            }

            // Proceed with decryption (rest of your code)
            var key = System.Configuration.ConfigurationManager.AppSettings["encryptKey"];
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = new byte[16]; // fixed zero IV

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7; // explicitly set (good practice)

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                byte[] decryptedBytes;
                using (var ms = new System.IO.MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(ciphertextBytes, 0, ciphertextBytes.Length);
                        cs.FlushFinalBlock(); // important
                    }
                    decryptedBytes = ms.ToArray();
                }

                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }

        //==================================================================





        public static string EncryptAES(string plainText)
        {
            //encryption using aes algorithm

            var key = System.Configuration.ConfigurationManager.AppSettings["encryptKey"];
            // Convert key to bytes
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] iv = new byte[16];

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;


                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                byte[] plaintextBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes;
                using (var ms = new System.IO.MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(plaintextBytes, 0, plaintextBytes.Length);
                    }
                    encryptedBytes = ms.ToArray();
                }
                return Convert.ToBase64String(encryptedBytes);
            }

        }


        //private const string SecurityKey = "ComplexKeyHere_12121";


        //public string EncryptPlainTextToCipherText(string PlainText)

        //{
        //    //EncryptPlainTextToCipherText used to encrypt the text//
        //    byte[] toEncryptedArray = UTF8Encoding.UTF8.GetBytes(PlainText);

        //    MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();

        //    byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));

        //    objMD5CryptoService.Clear();

        //    var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

        //    objTripleDESCryptoService.Key = securityKeyArray;

        //    objTripleDESCryptoService.Mode = CipherMode.ECB;

        //    objTripleDESCryptoService.Padding = PaddingMode.PKCS7;


        //    var objCrytpoTransform = objTripleDESCryptoService.CreateEncryptor();

        //    byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptedArray, 0, toEncryptedArray.Length);
        //    objTripleDESCryptoService.Clear();
        //    return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        //}


        //public string DecryptCipherTextToPlainText(string CipherText)
        //{
        //    //DecryptCipherTextToPlainText used to decrypt the text//

        //    byte[] toEncryptArray = Convert.FromBase64String(CipherText);
        //    MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();


        //    byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
        //    objMD5CryptoService.Clear();

        //    var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

        //    objTripleDESCryptoService.Key = securityKeyArray;

        //    objTripleDESCryptoService.Mode = CipherMode.ECB;

        //    objTripleDESCryptoService.Padding = PaddingMode.PKCS7;

        //    var objCrytpoTransform = objTripleDESCryptoService.CreateDecryptor();

        //    byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
        //    objTripleDESCryptoService.Clear();


        //    return UTF8Encoding.UTF8.GetString(resultArray);
        //}




















    }
}
