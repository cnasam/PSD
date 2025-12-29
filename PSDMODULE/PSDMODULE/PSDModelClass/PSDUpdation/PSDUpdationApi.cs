using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PSDUpdation
{
    public class PSDUpdationApi : VAPTBASEAPI
    {
        private PSDUpdationData data;
        public PSDUpdationData Data { get => data; set => data = value; }

        ResponseData response = new ResponseData();

        public ResponseData Post(DbContext[] db)
        {
            return PSDUpdation(db);
        }
        public ResponseData PSDUpdation(DbContext[] db)
        {
            try
            {
                //api of  psdupdation//

                ModelContext psdcontext = (ModelContext)db[0];


                //Updation to PrivilagedSdDepositMsts

                var UpdatedDocumentId = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.PSDDocdumentId && x.FirmId == _cache.FirmId
                                        && x.BranchId == _cache.BranchId).
                                        SingleOrDefault();

                 var DeptAmount = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.PSDDocdumentId && x.FirmId == _cache.FirmId
                                        && x.BranchId == _cache.BranchId).Select(x => x.DepositAmt).
                                        SingleOrDefault();

                UpdatedDocumentId.DepositAmt = DeptAmount + Data.PSDAmount;




                //Insertion to PrivilagedSdDepositTran

                var InserttoPrivilagesTran = new PrivilagedSdDepositTran
                {

                    DepositId = Data.PSDDocdumentId,
                    TransNo = Data.TransNo,
                    TraDt = Data.TransactionDate,
                    //TraDt = Convert.ToDateTime(Data.TransactionDate),
                    Amount = Data.PSDAmount,
                    Descr = Data.Description,
                    Type = Data.Type,
                    AccountNo = Data.AccountNumber,
                    ContraNo = Data.ContraAccountNumber,
                    ValueDt = Data.TransactionDate, 
                    //ValueDt = Convert.ToDateTime(Data.TransactionDate),
                    VouchId = 0,
                    TransId = Data.TransactionId //?

                };

                psdcontext.Add(InserttoPrivilagesTran);
                psdcontext.SaveChanges();



                var message = new { status = "Success"};
                response.responseCode = 200;
                var JsonString = JsonSerializer.Serialize(message);
                response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return response;


            }
            catch(Exception ex)
            {
                //catch block exception

                var message = new { status = "Something went wrong" };
                response.responseCode = 400;
                var JsonString = JsonSerializer.Serialize(message);
                response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return response;
            }
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData Response = Post(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            Data.DeviceId = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PSDUpdationData>(Data);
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
