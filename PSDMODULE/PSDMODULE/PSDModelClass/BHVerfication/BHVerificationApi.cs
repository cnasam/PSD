using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.Redis;
using static RedisCacheDemo.RedisCacheStore;
using System.Text.Json;
using PSDMODULE.PSDModel.DateFormat;
using System.Reflection;

namespace PSDMODULE.PSDModelClass.BHVerfication
{
    public class BHVerificationApi:VAPTBASEAPI
    {
        ResponseData _Response = new ResponseData();
        public BHVerificationData Data{ get; set; }

        public ResponseData Get(DbContext[] db)
        {
            //response data function

            return bhverification(db);
        }
        public ResponseData bhverification(DbContext[] db)
        {

            try 
            {

                //psd bh verification

                ModelContext psdcontext = (ModelContext)db[0];

                //var data = psdcontext.PsdChequereconcilations.
                //    Where(x => (x.StatusId == 1 || x.StatusId == 2) && x.BranchbankId == _cache.BranchId
                //    && x.EmployeeCode!=Convert.ToInt32(_cache.UserId))
                //   .OrderBy(x => x.EmployeeVerifyDate.Value.Date).ToList();


                var data = (from psdcheque in psdcontext.PsdChequereconcilations
                           where (psdcheque.StatusId == 1 || psdcheque.StatusId == 2)
                           && psdcheque.BranchbankId == _cache.BranchId
                           && psdcheque.EmployeeCode != Convert.ToInt32(_cache.UserId)
                           select new
                           {
                               FirmId=psdcheque.FirmId,
                               BranchId=psdcheque.BranchId,
                               Chequeno=psdcheque.Chequeno,
                               CustomerName=RemoveSpecialCharacter.removeSpecialCharname(psdcheque.CustomerName),
                               CustomerBank=psdcheque.CustomerBank,
                               ChqSubmiteDate=psdcheque.ChqSubmiteDate,
                               Amount= Convert.ToDecimal(String.Format("{0:0.##}",psdcheque.Amount)),
                               DepositId=psdcheque.DepositId,
                               SubsidiarybankAccountno=psdcheque.SubsidiarybankAccountno,
                               SubsidiarybankName=psdcheque.SubsidiarybankName,
                               EmployeeCode=psdcheque.EmployeeCode,
                               EmployeeVerifyDate=psdcheque.EmployeeVerifyDate,
                               StatusId=psdcheque.StatusId,
                               RealizationDate=psdcheque.RealizationDate,
                               BhId=psdcheque.BhId,
                               BhVerifyDate=psdcheque.BhVerifyDate,
                               AbhId=psdcheque.AbhId,
                               AbhVerifyDate=psdcheque.AbhVerifyDate,
                               RejectReason=psdcheque.RejectReason,
                               ChequeSeq=psdcheque.ChequeSeq,
                               ChequeCleardt=psdcheque.ChequeCleardt,
                               BranchbankId=psdcheque.BranchbankId,
                               ModuleId=psdcheque.ModuleId



                           }).OrderByDescending(x=>x.EmployeeVerifyDate.Value.Date).ToList();

                _Response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(data);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                return _Response;
            }

            catch (Exception ex)
            {
                // exception
                var message = new { status = "something went wrong" };

                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(new { status = "Something went wrong" });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;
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
            Data.DeviceID  = base._cache.DeviceId ;
            Data.Jwt = JwtToken;

            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize(Data);
            // Data.DeviceID = String.Empty;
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
