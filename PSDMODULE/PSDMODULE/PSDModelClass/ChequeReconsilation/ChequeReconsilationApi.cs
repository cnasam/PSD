using PSDMODULE.PSDModel;
using PSDMODULE.Redis;
using System.Text.Json;
using static RedisCacheDemo.RedisCacheStore;
using Microsoft.EntityFrameworkCore;
using PSDMODULE.MACUAT;
using System.Reflection;
using PSDMODULE.PSDModel.DateFormat;

namespace PSDMODULE.PSDModelClass.ChequeReconsilation
{
    public class ChequeReconsilationApi:VAPTBASEAPI
    {
        public ChequeReconsilationData Data { get; set; }
        ResponseData _Response = new ResponseData();

        public ResponseData Get(DbContext[] db)
        {
            //reponsedata get function

            return ChequeReconsiledList(db);
        }
        public ResponseData ChequeReconsiledList(DbContext[] db)
        {
            try 
            {
                // cheque reconsilation of api class

                ModelContext psdcontext = (ModelContext)db[0];
                var uniqueId = TokenManager.TokenManagement.Extract(JwtToken);
                var cacheDetails = JsonSerializer.Deserialize<CacheData>(RedisRun.Get(uniqueId, null));
                var data = (from psdcheque in psdcontext.PsdChequereconcilations
                           where psdcheque.StatusId == 0 && psdcheque.BranchbankId == cacheDetails.BranchId
                           select new
                           {
                               FirmId=psdcheque.FirmId,
                               BranchId=psdcheque.BranchbankId,
                               Chequeno=psdcheque.Chequeno,
                               CustomerName=RemoveSpecialCharacter.removeSpecialCharname(psdcheque.CustomerName),
                               CustomerBank=psdcheque.CustomerBank,
                               ChqSubmiteDate=psdcheque.ChqSubmiteDate,
                               Amount= Convert.ToDecimal(String.Format("{0:0.##}", psdcheque.Amount)),
                               DepositId=psdcheque.DepositId,
                               SubsidiarybankAccountno=psdcheque.SubsidiarybankAccountno,
                               SubsidiarybankName=psdcheque.SubsidiarybankName,
                               EmployeeCode = psdcheque.EmployeeCode,
                               EmployeeVerifyDate=psdcheque.EmployeeVerifyDate,
                               StatusId=psdcheque.StatusId,
                               RealizationDate=psdcheque.RealizationDate,
                               BhId = psdcheque.BhId,
                               BhVerifyDate = psdcheque.BhVerifyDate,
                               AbhId=psdcheque.AbhId,
                               AbhVerifyDate = psdcheque.AbhVerifyDate,
                               RejectReason = psdcheque.RejectReason,
                               ChequeSeq = psdcheque.ChequeSeq,
                               ChequeCleardt= psdcheque.ChequeCleardt,
                               BranchbankId= psdcheque.BranchbankId,
                               ModuleId= psdcheque.ModuleId

                           }).OrderByDescending(x=>x.ChqSubmiteDate).ToList();





                _Response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(data);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;


            } 
            catch (Exception ex) 
            {

                // exception hits of try block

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

            ResponseData _Response = Get(db);
            return _Response;

        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // Data.DeviceID = base._cache.DeviceId;
            Data.DeviceID = base._cache.DeviceId ;
            Data.Jwt = JwtToken;

            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize(Data);
            // Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }

        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            List<Exception> FailedValidation = new List<Exception>();
           
            return FailedValidation;
        }
    }
}
