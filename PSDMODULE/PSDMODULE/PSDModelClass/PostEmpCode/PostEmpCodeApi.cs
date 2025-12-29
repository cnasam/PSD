  using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModelClass.DateFormat;
using PSDMODULE.PSDModel;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PostEmpCode
{
    public class PostEmpCodeApi:VAPTBASEAPI
    {

       

        public PostEmpCodeData Data { get; set ; }
        ResponseData _Response1 = new ResponseData();

        public ResponseData Get(DbContext[] db)
        {
            //responsedata of empcode 

            return PostEmpCode(db);

        }
        public ResponseData PostEmpCode(DbContext[] db)
        {
            try
            {
                //Api for PostEmpCode//

                ModelContext modelContext = (ModelContext)db[0];


                SequenceGenerator dep = new SequenceGenerator();
                string padBranchid = _cache.BranchId.ToString();
               // Console.WriteLine($"{padBranchid}");
                string pbranchid = padBranchid.PadLeft(2, '0');
                int tempVerifyId = Convert.ToInt32(dep.getSequence(modelContext,(byte)Data.firm_id,(short) 26, 54, 9));

                string Refid = tempVerifyId.ToString();

                string Referenceid = pbranchid + Refid;

                //Entry to table postotpverification//


                var tempVerifyData = new PsdOtpVerification
                {
                    //VerifyId = tempVerifyId,
                    ReferenceId = int.Parse(Referenceid),
                    EmpCode = Data.empcode,
                    Reason = Data.reason,
                    IsOtpStatus = 1,
                    CustomerId = Data.cust_id,
                    VerificationDate=ModelContext.getDate().Date,
                    BranchId = _cache.BranchId,
                    FirmId = (byte?)Data.firm_id,
                    ModuleId = (byte?)_cache.ModuleId





                };
                modelContext.PsdOtpVerifications.Add(tempVerifyData);

                modelContext.SaveChanges();

                var mesage = new { status = "Success", verifyidtemp = tempVerifyId };
                
                _Response1.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(mesage);
                _Response1.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response1;

            }
           

            catch (Exception ex)
            {
                //Exception//
                var message = new { status = "something went wrong" };

                _Response1.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(message);
                _Response1.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response1;




            }



        }


        protected override ResponseData OnValidationSuccess(DbContext[] db)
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
            Data.Jwt = JwtToken;
            Data.DeviceID = base._cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PostEmpCodeData>(Data);
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here        
            // Initialize a list to hold any validation exceptions that occur


            List<Exception> FailedValidations = new List<Exception>();

            return FailedValidations;
        }





    }
}
