using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using PSDMODULE.PSDModelClass.DateFormat;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PSDCustomerSearch
{
    public class CustomerSearchApi : VAPTBASEAPI
    {
        public CustomerSearchData Data { get; set; }
        public ResponseData _Response = new ResponseData();


        public ResponseData customersearch(DbContext[] db)
        {
            //responsedata of customer search

            return customer(db);
        }
        public ResponseData customer(DbContext[] db)
        {
            try
            {
                //api of customersearch

                ModelContext psdcontext = (ModelContext)db[0];

                var customerId = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.search).Select(x => x.CustId).SingleOrDefault();
                var branchId = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.search).Select(x => x.BranchId).SingleOrDefault();

               

                if (Data.Type.ToUpper() == "DOCUMENTNO")
                {
                    //Document no search//

                    var hashCodeCash = new CustomerNeftDetailsApi
                    {

                        CustID = customerId,
                        DeviceID = _cache.DeviceId,
                        Jwt = JwtToken
                    };

                    string HashStringIpPsd = JsonSerializer.Serialize<CustomerNeftDetailsApi>(hashCodeCash).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                    string a = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));//--cast
                   // string a = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

                    var requestCash = new
                    {
                        Type = "CNftDetailsRequest",
                        Ver = 1.0,
                       // Hash = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                       Hash = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                        JwtToken = JwtToken,
                        Data = new
                        {
                            Data = new CustomerNeftDetailsApi
                            {
                                CustID = customerId,
                                DeviceID = _cache.DeviceId,
                                Jwt = JwtToken

                            }
                        }
                    };

                    var responseValue1 = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["NeftCustomerDetails"], JsonSerializer.Serialize<dynamic>(requestCash));
                    var responseJson1 = JsonSerializer.Deserialize<ResponseData>(responseValue1);
                    var data1 = responseJson1.data.GetRawText();
                    Root root = JsonSerializer.Deserialize<Root>(data1);

                    CustomerData customerData = root.CustomerData;


                    var user = psdcontext.BranchMasters.Where(x => x.BranchId == customerData.BranchID).Select(x => new
                    {
                        customerName = DateFunctions.removeSpecialCharname(customerData.CustomerName == null ? " " : customerData.CustomerName.Replace(@"\", "").Replace(@"/", "").Replace(@"&", "")),
                        customerId = customerData.CustomerId,
                        customerAddress = customerData.CustomerAddress.Replace("[", " ").Replace("]", " ").Replace("#", " ").Replace("@", " ").Replace("!", " ").Replace("$", " ").Replace("%", " ").Replace("^", " ").Replace("&", " ").Replace("*", " ").Replace("/", " ").Replace(">", " ").Replace("<", " ").Replace("+", " ").Replace("-", " ").Replace("\"", "").Replace("\'", " "),
                        firmID = 2,
                        branchID = branchId,
                        cardNumber = customerData.CardNumber,
                        customerPhone1 = customerData.CustomerPhone1,
                        customerPhone2 = customerData.CustomerPhone2,
                        branchName = x.BranchName
                    }).ToList();

                    if (user.Count == 0)
                    {
                        //checking the count is zero

                        _Response.responseCode = 404;
                        var Jsonstring1 = JsonSerializer.Serialize(new { status = "Document ID is not found" });
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring1);
                        return _Response;

                    }


                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(user);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;


                }
                else
                {
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "Some issue found" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;



                }



            }
           

            catch (Exception ex)
            {
                //catch exception//

                var message = new { status = "Something went wrong" };
                _Response.responseCode = 400;
                var JsonString = JsonSerializer.Serialize(message);
                _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return _Response;


            }







        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData Response = customersearch(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;

            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<CustomerSearchData>(Data);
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
