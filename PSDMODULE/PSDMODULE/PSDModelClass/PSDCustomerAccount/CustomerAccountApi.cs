using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.DateFormat;
using StackExchange.Redis;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PSDCustomerAccount
{
    public class CustomerAccountApi : VAPTBASEAPI
    { 
        public CustomerAccountData Data { get; set; }
        public ResponseData _Response = new ResponseData();

        public ResponseData Customeraccount(DbContext[] db)
        {
            //responsedata class of customer account
            return account(db);

        }
        public ResponseData account(DbContext[] db)
        {
           
            try 
            {
                //api of CustomerAccountApi

                ModelContext psdcontext = (ModelContext)db[0];


                

                if (Data.Id.Length <= Convert.ToDecimal(14))
                {
                    //document length>14

                    var depositid = psdcontext.PrivilagedSdDepositMsts.Where(x=>x.CustId==Data.Id).Select(x=>x.DepositId).FirstOrDefault();
                    var release= psdcontext.TblDepSdPsdcredits.Where(x=> x.SdPsdNo==depositid && x.Status==1).FirstOrDefault();
                     var cust = psdcontext.PrivilagedSdDepositMsts.Where(x => x.CustId == Data.Id).Select(x => new
                     {
                        accountType = x.DepositType,
                        balance = Convert.ToDecimal(String.Format("{0:0.##}", x.DepositAmt)),
                        documentId = x.DepositId,
                        accountname= DateFunctions.removeSpecialCharname(x.CustName == null ? " " : x.CustName.Replace(@"\", "").Replace(@"/", "").Replace(@"&", "")),
                         intRate = Convert.ToDecimal(String.Format("{0:0.##}", x.IntRt)),
                        schemeId = x.SchemeId,
                        statusid = release!= null?2: x.StatusId,
                        firmId = x.FirmId,
                        branchId = x.BranchId,
                        depositDate = x.DepositDate,



                    }).OrderByDescending(x => x.statusid).ToList();


                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(cust);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;



                }
                else if (Data.Id.Length >= Convert.ToDecimal(16))
                {
                    //id length>16

                    var release = psdcontext.TblDepSdPsdcredits.Where(x => x.DocId == Data.Id && x.Status == 1).FirstOrDefault();
                    var customer = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.Id).Select(x => new
                    {
                        accountType = x.DepositType,
                        balance = Convert.ToDecimal(String.Format("{0:0.##}", x.DepositAmt)),
                        documentId = x.DepositId,
                        accountname= DateFunctions.removeSpecialCharname(x.CustName == null ? " " : x.CustName.Replace(@"\", "").Replace(@"/", "").Replace(@"&", "")),
                        intRate = Convert.ToDecimal(String.Format("{0:0.##}", x.IntRt)),
                        schemeId = x.SchemeId,
                        statusid = release != null ? 2 : x.StatusId,
                        firmId = x.FirmId,
                        branchId = x.BranchId,
                        depositDate = x.DepositDate,

                    }).OrderByDescending(x => x.statusid).ToList();

                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(customer);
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
                //exceptional case for any other api failure//
               // Console.WriteLine(ex.Message);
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
            ResponseData Response = Customeraccount(db);
            return Response;
        }
        //must implemented from base api//

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<CustomerAccountData>(Data);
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
