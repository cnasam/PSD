using Newtonsoft.Json.Linq;

namespace PSDMODULE.PSDModelClass.ApiToApiClass
{
    public class HandlerApi
    {
        public ResponseData InvokeHttpClient<T>(string ApiName, object request) where T : class
        {
            //api to api call for specific api and transfeering data
          
             if (ApiName == "CustomerLimitChecking") 
            {
                // uses customer limit api to api checking

                
                using (var httpClient = new HttpClient())
                {
                   
                    //functionality of http client

                    // string apiUrl = "https://maben.macom.in/auditapi-service/TDtoPSDSETTLEMENT?";// api live SETTLEMENT
                    // apiUrl = "https://macserv.mactech.net.in/AUDIT_API_MABEN/TDtoPSDSETTLEMENT?";//api uat
                    string apiUrl = "https://docker.mactech.net.in:5013/customergcpencrypt-service/CustomerLimitChecking?";//api uat
                    string req = "RequestJson=";
                    string inputJson = System.Text.Json.JsonSerializer.Serialize(request);
                    var response = httpClient.PostAsync(apiUrl + req + inputJson, null).Result;


                    if (response.IsSuccessStatusCode) // the response is 200 OK
                    {

                        var jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        var userObj = JObject.Parse(jsonResponse);
                        var userGuid = Convert.ToString(userObj["data"]);
                      

                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 200;
                        var jsonstring = System.Text.Json.JsonSerializer.Serialize(userGuid);
                        _Response.data = System.Text.Json.JsonSerializer.Deserialize<dynamic>(jsonstring);
                        return _Response;
                       
                    }
                    else 
                    {
                        // if the response is another status codes

                        var message = new { status = "something went wrong" };
                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 400;

                        var Jsonstring = System.Text.Json.JsonSerializer.Serialize(message);
                        _Response.data = System.Text.Json.JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;
                    }





                }
            }
            else if (ApiName == "OneYearChecking") 
            {

               //yearly checking of customer

                using (var httpClient = new HttpClient())
                {
                    

                    // string apiUrl = "https://maben.macom.in/auditapi-service/TDtoPSDSETTLEMENT?";// api live SETTLEMENT
                    // apiUrl = "https://macserv.mactech.net.in/AUDIT_API_MABEN/TDtoPSDSETTLEMENT?";//api uat
                    string apiUrl = "https://docker.mactech.net.in:5013/customergcpencrypt-service/OneYearChecking?";//api uat
                    string req = "RequestJson=";
                    string inputJson = System.Text.Json.JsonSerializer.Serialize(request);
                    var response = httpClient.PostAsync(apiUrl + req + inputJson, null).Result;

                  //  Console.WriteLine("IsSuccess {0}", response.IsSuccessStatusCode);

                    if (response.IsSuccessStatusCode) 
                    {
                        //if the response is 200 OK
                        var jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        var userObj = JObject.Parse(jsonResponse);
                        var userGuid = Convert.ToString(userObj["data"]);
                       

                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 200;
                        var jsonstring = System.Text.Json.JsonSerializer.Serialize(userGuid);
                        _Response.data = System.Text.Json.JsonSerializer.Deserialize<dynamic>(jsonstring);
                        return _Response;


                       
                    }
                    else
                    {
                       // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Settlement Handler API else condition /Settlemnt/TD");

                        var message = new { status = "something went wrong" };
                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 400;

                        var Jsonstring = System.Text.Json.JsonSerializer.Serialize(message);
                        _Response.data = System.Text.Json.JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;
                    }

                }
            }
            else
            {
                using (var httpClient = new HttpClient())
                {
                    //if (authToken != null)
                    //{
                    //    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authToken);
                    //}


                    // string apiUrl = "https://maben.macom.in/auditapi-service/TDtoPSDInterestPayment?RequestJson=";//API LIVE INTERESTPAYMENt

                    //string apiUrl = "https://macserv.mactech.net.in/AUDIT_API_MABEN/TDtoPSDInterestPayment?RequestJson=";
                    string apiUrl = "https://docker.mactech.net.in:5013/auditapi-service/TDtoPSDSETTLEMENT?";//api uat



                    string req = "?RequestJson=";
                    string inputJson = System.Text.Json.JsonSerializer.Serialize(request);
                    var response = httpClient.PostAsync(apiUrl + inputJson, null).Result;

                    if (response.IsSuccessStatusCode)
                    {

                        var jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        var userObj = JObject.Parse(jsonResponse);
                        var userGuid = Convert.ToString(userObj["data"]);
                        //var result = new
                        //{
                        //    jwt = userGuid
                        //};

                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 200;
                        var jsonstring = System.Text.Json.JsonSerializer.Serialize(userGuid);
                        _Response.data = System.Text.Json.JsonSerializer.Deserialize<dynamic>(jsonstring);
                        return _Response;


                        //  return Results.Ok(ob);
                    }
                    else
                    {
                      //  Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, api handler interest payment /Settlemnt/TD");

                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 400;
                        var Jsonstring = System.Text.Json.JsonSerializer.Serialize(new { status = "something went wrong" });
                        _Response.data = System.Text.Json.JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;

                    }




                }
            }

        }
    }
}
