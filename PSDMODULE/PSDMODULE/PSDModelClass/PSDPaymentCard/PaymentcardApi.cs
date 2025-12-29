using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.PSDPaymentCard;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PaymentCard
{
    public class PaymentcardApi:VAPTBASEAPI
    {
        private PaymentCardData _data;

        public PaymentCardData Data { get => _data; set => _data = value; }
        ResponseData _Response = new ResponseData();
        public ResponseData Get(DbContext[] db)
        {
            //function of getpayment

            return GetPayment(db);
        }
        private ResponseData GetPayment(DbContext[] db)
        {

            ModelContext modelContext = (ModelContext)db[0];

            //api of PaymentcardApi//

            try
            {
                if (Data.Transactiontype.ToLower() == "deposit")
                {
                    var value = (from pay in modelContext.PaymentgatewayMasters
                                 where pay.UserType.ToUpper() == "EMPLOYEE".ToUpper() && pay.PaymentType.ToUpper() == "RECEIPT"
                                 select new
                                 {

                                     paymentgatewayname = pay.PaymentgatewayName,
                                     providerid = pay.ProviderId,
                                     commissionflatdescription = pay.ComissionflatDescription,

                                 }).ToList();

                    
                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(value);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;




                }

                else if (Data.Transactiontype.ToLower() == "withdrawal")
                {
                    //else if stmt of withdrawal

                    var value = (from pay in modelContext.PaymentgatewayMasters
                                 where pay.UserType.ToUpper() == "EMPLOYEE" &&  pay.PaymentType.ToUpper() == "PAYMENT"
                                 select new
                                 {
                                     paymentgatewayname = pay.PaymentgatewayName,
                                     providerid = pay.ProviderId,
                                     commissionflatdescription = pay.ComissionflatDescription,

                                 }).ToList();

                    


                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(value);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                   
                    return _Response;
                }

                else
                {
                    //else statement

                    
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize("not found");
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }



                




            }

            catch (Exception ex)
            {

                //exceptional case//

                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(new { status = "Something went wrong" });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
               
                return _Response;
            }


        }
        //implemented method from baseapi//

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ModelContext modelContext = (ModelContext)db[0];

            ResponseData _Response = Get(db);
            return _Response;
        }

       

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            Data.DeviceID = base._cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PaymentCardData>(Data);
            Data.DeviceID = System.String.Empty;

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
  