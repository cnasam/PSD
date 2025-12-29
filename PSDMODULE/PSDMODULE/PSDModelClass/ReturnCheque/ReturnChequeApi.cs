using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.ReturnCheque
{
    public class ReturnChequeApi:VAPTBASEAPI
    {
        public ReturnChequeData Data { get; set; }
        public ResponseData _Response = new ResponseData();

        public ResponseData returncheque(DbContext[] db) 
        {
            //responsedata of api
        
            return cheque(db);
        
        }
        public ResponseData cheque(DbContext[] db) 
        {
            try 
            {
                //api of return cheque//


                ModelContext psdcontext = (ModelContext)db[0];
                var existitem = psdcontext.PsdChequereconcilations.FirstOrDefault(x=> x.DepositId==Data.DepositId && (x.StatusId==1 || x.StatusId==2) && x.Chequeno==Data.chequeNo && x.ChequeSeq==Data.sequenceNo );

                if ( existitem == null ) 
                {
                    //null checking of PsdChequereconcilation//

                    var message = new { Status = "Not found" };

                    _Response.responseCode = 404;
                    var JsonString = JsonSerializer.Serialize(message);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return _Response;


                }
                existitem.ChequeCleardt = null;
                existitem.StatusId = 0;
                existitem.EmployeeVerifyDate = null;
                psdcontext.SaveChanges();

                _Response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(new { status = "success" });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;

                
            }
           

            catch (Exception ex)
            {
                //Exception//

                var messsage = new { status = "something went wrong" };
                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(messsage);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;
            }
        
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {

            // serialized block here        
            // Assign the JWT token to the Data object

            ResponseData _Response = returncheque(db);
            return _Response;

        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // validate success method here        
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;

            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<ReturnChequeData>(Data);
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
