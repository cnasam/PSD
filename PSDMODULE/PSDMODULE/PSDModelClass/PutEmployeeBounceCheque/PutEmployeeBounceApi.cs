using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.DateFormat;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PutEmployeeBounceCheque
{
    public class PutEmployeeBounceApi:VAPTBASEAPI
    {
        public PutEmployeeBounceData Data { get; set; }
        public ResponseData _Response = new ResponseData();

        public ResponseData Get(DbContext[]db) 
        {
            //get of responsedata

            return employeebounce(db);
        }
        public ResponseData employeebounce(DbContext[]db) 
        {
            try 
            {
                //api of employeebounce//

                ModelContext psdcontext = (ModelContext)db[0];

                var existitem =psdcontext.PsdChequereconcilations.FirstOrDefault(x=> x.Chequeno==Data.ChequeNo && x.DepositId==Data.DepositId && x.ChequeSeq==Data.SequenceNo);
                //null checking of psdchequereconcilation

                if (existitem == null)
                {
                    _Response.responseCode = 404;
                    var JsonString = JsonSerializer.Serialize(new { status = "not found" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return _Response;
                }
                existitem.EmployeeCode = Data.EmployeeId;
                existitem.EmployeeVerifyDate = ModelContext.getDate();
                existitem.ChequeCleardt = DateTime.Parse(Data.Cleardate);
                existitem.StatusId = 2;
                psdcontext.SaveChanges();
                var message = new { status = "Success" };

                _Response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(message);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
              
                return _Response;
            }
            catch (Exception ex) 
            {
                //exceptional case

                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(new { status = "Something went wrong" });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response ;
            }
        
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // serialized block here        
            // Assign the JWT token to the Data object

            ResponseData Response = Get(db);
            return Response;
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // validate success method here        
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;

            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PutEmployeeBounceData>(Data);
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[]db)
        {
            // list of custom validate exception here        
            // Initialize a list to hold any validation exceptions that occur

            List<Exception> FailedValidation = new List<Exception>();
            return FailedValidation;
        }
    }
}
