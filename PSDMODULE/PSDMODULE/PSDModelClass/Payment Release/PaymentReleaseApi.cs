using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.DateFormat;
using System.Text.Json;
namespace PSDMODULE.PSDModelClass.Payment_Release
{
    public class PaymentReleaseApi : VAPTBASEAPI
    {
        public PaymentReleaseData Data { get; set; }
        ResponseData _response = new ResponseData();
        public ResponseData PaymentRelease(DbContext[] db)
        {
            //payment release api

            return PaymentReleaseDeposit(db);
        }
        public ResponseData PaymentReleaseDeposit(DbContext[] db)
        {
            //response data class of payment release deposit

            ModelContext glcontext = (ModelContext)db[0];

            try
            {
                //business logic in try block


                if (Data.Flag == 1)
                {
                    var psdsearch = (from psd in glcontext.TblDepSdPsdcredits 
                                     join psdmst in glcontext.PrivilagedSdDepositMsts on psd.SdPsdNo equals psdmst.DepositId
                                     where psd.Status == 1 && psd.SdPsdNo == Data.PsdNo
                                     select new
                                     {
                                         //docid = psd.DocId,
                                         customerName=psdmst.CustName,
                                         customerid=psdmst.CustId,
                                         psdno = Data.PsdNo,
                                         psdBalance = psdmst.DepositAmt,
                                         //tradt = psd.TraDt,
                                         //status = psd.Status,
                                         //changed as per dicussion
                                     }).FirstOrDefault();
                   
                   

                    if(psdsearch == null)
                    {
                        //checking it is null or not

                        var message = new { status = "PSD number not found" };
                        _response.responseCode = 404;
                        var JsonString1 = JsonSerializer.Serialize(message);
                        _response.data = JsonSerializer.Deserialize<dynamic>(JsonString1);
                        return _response;


                    }

                    _response.responseCode = 200;
                        var JsonString = JsonSerializer.Serialize(psdsearch);
                        _response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                        return _response;


                    
                }
                else if (Data.Flag == 2)
                {
                    //checking with a flag to remove block

                   var rmdate=  ModelContext.getDate().Date.ToString();
                    var data = glcontext.TblDepSdPsdcredits.Where(x => x.SdPsdNo == Data.PsdNo && x.RemovedDate == null).ToList();
                    foreach(var item in data)
                    {
                        item.Status = 2;
                        //item.RemovedDate = DateFunctions.sysdatewithouttime(glcontext).ToString();
                        item.RemovedDate = rmdate;
                        item.RemovedBy = _cache.UserId;
                    }
                  //  data.Status = 2;
                   
                    glcontext.SaveChanges();

                    var message = new { status = "Successfully updated" };
                    _response.responseCode = 200;
                    var JsonString = JsonSerializer.Serialize(message);
                    _response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return _response;
                }

                else
                {
                    //response of wrong flag

                    var message = new { status = "wrong flag" };
                    _response.responseCode = 404;
                    var JsonString = JsonSerializer.Serialize(message);
                    _response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return _response;


                }

            }




            catch (Exception ex)
            {
                //exceptional catch

                var message = new { Status = "something went wrong" };
                _response.responseCode = 400;
                glcontext.ChangeTracker.Clear();
                //begintransaction.CreateSavepoint("status");
                // db.Database.CurrentTransaction.ReleaseSavepoint("transaction");
                glcontext.SaveChanges();
                //begintransaction.Commit();
                var Jsonstring = JsonSerializer.Serialize(message);
                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _response;

            }


        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData Response = PaymentRelease(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PaymentReleaseData>(Data);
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
