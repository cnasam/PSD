using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PSDAmountChecking
{
    public class AmountCheckingApi : VAPTBASEAPI
    {
        public AmountCheckingData Data { get; set; }
        ResponseData _Response = new ResponseData();


        public ResponseData AmountChecking(DbContext[] db)
        {
            //response function of amount checking

            return AmountValidate(db);
        }
        private ResponseData AmountValidate(DbContext[] db)
        {
            try
            {
                //Api for AmountCheckingApi//


                ModelContext modelContext = (ModelContext)db[0];
                decimal Psdminamount = Convert.ToDecimal( modelContext.GeneralParameters.Where(x => x.ModuleId == 54 && x.ParmtrId == 7).Select(x => x.ParmtrValue).SingleOrDefault());
                decimal Psdmaxamount = Convert.ToDecimal(modelContext.GeneralParameters.Where(x => x.ModuleId == 54 && x.ParmtrId == 18).Select(x => x.ParmtrValue).SingleOrDefault());
                string  bankcharge = modelContext.GeneralParameters.Where(x => x.ModuleId == 54 && x.ParmtrId == 30).Select(x => x.ParmtrValue).SingleOrDefault();
                _Response.responseCode = 200;
                var message = new { minamount = Psdminamount, maxamount = Psdmaxamount,Bankcharge=bankcharge};
                var Jsonstring = JsonSerializer.Serialize(message);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                return _Response;

            }

            catch (Exception ex)
            {
                //Exception//

                var message = new { Status = "something went wrong" };
                _Response.responseCode = 400;

                return _Response;
            }


        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData Response = AmountChecking(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        
            // Assign the JWT token to the Data object

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<AmountCheckingData>(Data);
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