using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using PSDMODULE.PSDModel;
using static RedisCacheDemo.RedisCacheStore;

namespace PSDMODULE.PSDModelClass.SortedChequeBounce
{
    public class SortedChequeBounceApi:VAPTBASEAPI
    {
        public SortedChequeBounceData Data { get; set; }
        ResponseData _Response = new ResponseData();

        public ResponseData Get(DbContext[] db) 
        {
            //get of responsedata
            return Sortedchequebounce(db); 
        }
        public ResponseData Sortedchequebounce(DbContext[] db)
        {
            try 
            {
                //api of Sortedchequebounce

                ModelContext psdcontext = (ModelContext)db[0];
                var data = (from cheque in psdcontext.PsdChequereconcilations
                            where cheque.StatusId == 4 && cheque.BranchbankId == _cache.BranchId
                            orderby cheque.BhVerifyDate
                            select new
                            {
                                customername = cheque.CustomerName,
                                chequeno = cheque.Chequeno,
                                empcode = cheque.EmployeeCode,
                                chequesubmitdate = cheque.ChqSubmiteDate,
                                firmid = cheque.FirmId,
                                branchid = cheque.BranchId,
                                amount = cheque.Amount,
                                depositid = cheque.DepositId,
                                bouncedDate = cheque.EmployeeVerifyDate,
                                customerbank = cheque.CustomerBank,
                                depositbank = cheque.SubsidiarybankName,
                                bhId = cheque.BhId,



                            }).ToList();
                //null checking
                if (data.Count()==0) 
                {
                    var results = new
                    {
                        status = "There is No sorted Bounce cheque",
                    };
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(results);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    

                    return _Response;


                }
                else
                {
                    //else stmt

                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(data);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                   // Console.WriteLine("success");
                    return _Response;

                }

            }
           

            catch (Exception ex)
            {
                //catch exception//
                var message = new { status = "something went wrong" };
                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(message);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;
            }
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {

            // serialized block here        
            // Assign the JWT token to the Data object

            ResponseData _Response = Get(db);
            return _Response;

        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // validate success method here        
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data
            Data.DeviceID = _cache.DeviceId;

            Data.Jwt = JwtToken;

            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize(Data);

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
