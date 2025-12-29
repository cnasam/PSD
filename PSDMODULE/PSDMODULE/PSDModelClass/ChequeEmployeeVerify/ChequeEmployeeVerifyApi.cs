using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.DateFormat;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.ChequeEmployeeVerify
{
    public class ChequeEmployeeVerifyApi:VAPTBASEAPI
    {
        public ChequeEmployeeVerifyData Data { get; set; }
        public ResponseData _Response = new ResponseData();

        public ResponseData chequeEmployee(DbContext[] db) 
        {
            //responsedata of verifyemployee

            return verify(db);
        }
        public ResponseData verify(DbContext[] db)
        {
            try 
            {
                // cheque employee verify

                ModelContext psdcontext = (ModelContext)db[0];

                var existitem= psdcontext.PsdChequereconcilations.FirstOrDefault(x=> x.DepositId==Data.Depositid && x.StatusId==0 && x.Chequeno==Data.chqNo && x.ChequeSeq==Data.SequenceNo);
                if (existitem == null) 
                {
                    // if item is not found

                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "not found" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;

                }
                else 
                {
                    // if item is found

                    existitem.ChequeCleardt = DateTime.Parse(Data.ClearDate);
                    existitem.StatusId = 1;
                    existitem.EmployeeCode = Convert.ToInt32(_cache.UserId);
                    //existitem.EmployeeVerifyDate = DateFunctions.sysdatewithtime(psdcontext);
                    existitem.EmployeeVerifyDate = ModelContext.getDate();
                    psdcontext.SaveChanges();
                    var val = new { status = "Successfully Updated" };
                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(val);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                     return _Response;

                }




            } 
            catch (Exception ex) 
            {
                // exception hits
                var message = new { status = "something went wrong" };
                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(message);
               _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;

            }
        
        
        
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData _Response = chequeEmployee(db);
            return _Response;
        
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            Data.DeviceID= _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<ChequeEmployeeVerifyData>(Data);
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }


        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here        
            // Initialize a list to hold any validation exceptions that occur

            List<Exception> FailedValidations = new List<Exception>();

            if (Data.Depositid == null)
            {
                FailedValidations.Add(new ApplicationException("Depositid is invalid"));
            }
            return FailedValidations;
        }
    }
}
