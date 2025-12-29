using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.LOGOUT
{
    public class LogOutApi:VAPTBASEAPI
    {
        ResponseData _Response = new ResponseData();

        public ResponseData Get(DbContext[] db) 
        {
            //get functionality of api class

            return logout(db);
        }
        public ResponseData logout(DbContext[] db)
        {
            try
            {
                //logout api//

                ModelContext psdcontext = (ModelContext)db[0]; // logout 
                _cache.LogoutStatus=true;

                _Response.responseCode = 200;
                var jsonstring = JsonSerializer.Serialize(new { status = "success" });
                _Response.data = JsonSerializer.Deserialize<dynamic>(jsonstring);
                return _Response;
            } 
            catch (Exception ex) 
            {
                // Exceptional case of api
                 
                _Response.responseCode = 400;
                var jsonstring = JsonSerializer.Serialize(new { status = "something went wrong"});
                _Response.data = JsonSerializer.Deserialize<dynamic>(jsonstring);
                return _Response;
            
            }
            
        }
        protected override ResponseData OnValidationSuccess(DbContext[]db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data


            ResponseData _Response = Get(db);
            return _Response;

        }


        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object

            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize(new { DeviceID = base._cache.DeviceId });
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[]db)
        {
            // list of custom validate exception here        
            // Initialize a list to hold any validation exceptions that occur


            List<Exception> FailedValidations = new List<Exception>();

            return FailedValidations;
        }
    }
}
