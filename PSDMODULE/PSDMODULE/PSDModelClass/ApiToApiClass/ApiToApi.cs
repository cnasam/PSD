using System.Net.Http.Headers;
using System.Text;

namespace PSDMODULE.PSDModelClass.ApiToApiClass
{
    public class ApiToApi 
    {

        // uses the api to api call 
        private static readonly HttpClient _httpClient = new HttpClient();
        public static string ApiToApiPSD(HttpMethod method, string endpoint, string RequestString)
        {
            //api to api call functionality
            HttpClient _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(200);
            try
            {

                //  var request = new HttpRequestMessage(HttpMethod.Put, System.Configuration.ConfigurationManager.AppSettings["duplicatereplicatdata"] + RequestString);
                var request = new HttpRequestMessage(method, $"{endpoint}{RequestString}");
                // Console.Write("TD ApiToApi CommonClass ");
                // Console.WriteLine(RequestString);

                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                request.Content = new StringContent(RequestString, System.Text.Encoding.UTF8);

                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage response = _httpClient.Send(request);
                if (response.IsSuccessStatusCode == true)
                {
                    // works only if the response is 200 OK
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new Exception($"API request failed with statuscode {response.StatusCode}");
                }

                //response.RunSynchronously();

                //var content = response.Content.ReadAsStringAsync();
                // Console.WriteLine(response.ToString());
                return response.ToString();
            }
            catch (Exception ex)
            {
                // the exception will hit in this catch
                throw new MyException("api to api exception", ex);
               // throw new Exception(ex.Message);
            }





        }




        public static string CreateSHA512(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.SHA512 sha512 = System.Security.Cryptography.SHA512.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = sha512.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes);  // .NET 5+
            }
        }

        //public static string CreateMD5(string input)
        //{
        //    // Use input string to calculate MD5 hash

        //    using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
        //    {
        //        // uses for create the hashing
        //        byte[] inputBytes = Encoding.ASCII.GetBytes(input);
        //        //compute hashing function
        //        byte[] hashBytes = md5.ComputeHash(inputBytes);

        //        return Convert.ToHexString(hashBytes); // .NET 5 +
        //    }
        //}
    }
}
