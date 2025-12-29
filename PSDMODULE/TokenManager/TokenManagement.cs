using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace TokenManager
{
    public class TokenManagement
    {
        private static string Secret = "ERMN05OPLoDvbTTa/QkqLNMI7cPLguaRyHzyg7n5qNBVjQmtBhz4SzYh4NBVCXi3KJHlSXKP+oi2+bXr6CUYTR==";

        
        public static string GenerateToken(string username, String uniqueId, int TokenLifetimeinSeconds = 600) //Token generation function using username ,unique id and token life//
        {
            //hmacsha256 algorithm  is used for token generation//

            byte[] key = Convert.FromBase64String(Secret);
            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(key);

           


            SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
            {
                //jwt handler function//

                Subject = new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.NameIdentifier, uniqueId), new Claim(ClaimTypes.Name, username) }),
                Expires = DateTime.UtcNow.AddSeconds(TokenLifetimeinSeconds),

                SigningCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature)
            };
            

            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            JwtSecurityToken token = handler.CreateJwtSecurityToken(descriptor);
            var tokenvalue = token.RawData;

            // Check if the token value contains the special character sequence "--"
            var specialCharcter = (tokenvalue.Contains("--") ? true : false);

            if (specialCharcter == true)
            {
                // If the special character is found, generate a new token


                GenerateToken(username, uniqueId, TokenLifetimeinSeconds = 600);


            }

            return handler.WriteToken(token);

        }
       

        public static ClaimsPrincipal GetPrincipal(string token) 
        {
            //principal function is used to tokens validity checking//
            try
            {
                //jwt security handler is used for this//

                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwtToken = (JwtSecurityToken)tokenHandler.ReadToken(token);
                if (jwtToken == null)
                    return null;
                byte[] key = Convert.FromBase64String(Secret);
                
                TokenValidationParameters parameters = new TokenValidationParameters()
                {
                    RequireExpirationTime = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };
                SecurityToken securityToken;
                //validate the token using this method//

                ClaimsPrincipal principal = tokenHandler.ValidateToken(token,
                      parameters, out securityToken);
                return principal;
            }
            catch
            {
                return null;
            }
        }
       


        public static DateTime UnixTimeToDateTime(long unixtime)
        {
            //local timen checking function//

            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixtime).ToLocalTime();
            return dtDateTime;
        }
        //validate token function//

        public static string ValidateToken(string token)//Validates a JWT token and extracts the username if the token is valid and not expired.
        {
            //The username from the token if valid; otherwise, null

            string username = null;
            // Initialize the username variable to null
            // Attempt to retrieve the ClaimsPrincipal from the token.
            ClaimsPrincipal principal = GetPrincipal(token);
            if (principal == null)
                return null;
            ClaimsIdentity identity = null;
            try
            {
                // Extract the identity from the principal.
                identity = (ClaimsIdentity)principal.Identity;
            }
            catch (NullReferenceException)
            {
                // If the identity is null or casting fails, return null.
                return null;
            }
            // Retrieve the expiration claim ("exp") from the token.
            var expClaim = principal.Claims.First(x => x.Type == "exp").Value;
            // Convert the expiration time from Unix timestamp to DateTime.
            var tokenExpiryTime = UnixTimeToDateTime(Convert.ToInt64(expClaim));

            // If the token has expired, return null.
            if (tokenExpiryTime < DateTime.UtcNow)
            {
                return null;
            }
            // Retrieve the username claim from the identity.
            Claim usernameClaim = identity.FindFirst(ClaimTypes.Name);
            // Extract the username value.
            username = usernameClaim.Value;
            // Return the validated username.
            return username;
        }

       
        public static string Extract(string token) //Extracting the token//
        {
            //extract token using get principal function//

            string username = null;
            ClaimsPrincipal principal = GetPrincipal(token);
            if (principal == null)
                return null;
            ClaimsIdentity identity = null;
            try
            {
                // Extract the identity from the principal.

                identity = (ClaimsIdentity)principal.Identity;
            }
            catch (NullReferenceException)
            {
                // If the identity is null or casting fails, return null.

                return null;
            }
            // Retrieve the username claim from the identity.

            Claim usernameClaim = identity.FindFirst(ClaimTypes.NameIdentifier);
            
            // Return the validated username.

            username = usernameClaim.Value;
            // Return the validated username.

            return username;
        }

    }
}
