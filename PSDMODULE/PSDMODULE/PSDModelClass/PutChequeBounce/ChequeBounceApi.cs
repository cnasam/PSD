using MACOM.Contracts;
using MACOM.Contracts.Model;
using MACOM.Integrations;
using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using PSDMODULE.PSDModelClass.DateFormat;
using PSDMODULE.PSDModelClass.PSDCustomerSearch;
using PSDMODULE.Redis;
using System.Text.Json;
using static RedisCacheDemo.RedisCacheStore;

namespace PSDMODULE.PSDModelClass.PutChequeBounce
{
    public class ChequeBounceApi : VAPTBASEAPI
    {
        public ChequeBounceData Data { get; set; }
        public ResponseData _Response = new ResponseData();

        public ResponseData Get(DbContext[]db)
        {
            //get function of  bh bounce
            return BhBounce(db);
        }
        public ResponseData BhBounce(DbContext[]db)
        {
            try
            {
                //api of ChequeBounceApi

                ModelContext psdcontext = (ModelContext)db[0];

                var customerId = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.depositId).Select(x => x.CustId).SingleOrDefault();
                
                //api to api

                var hashCodeCash = new CustomerNeftDetailsApi
                {

                    CustID = customerId,
                    DeviceID = _cache.DeviceId,
                    Jwt = JwtToken
                };

                string HashStringIpPsd = JsonSerializer.Serialize<CustomerNeftDetailsApi>(hashCodeCash).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                //string a = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

                string a = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));//--cast
                //  Console.WriteLine(HashStringIpPsd);

                var requestCash = new
                {
                    Type = "CNftDetailsRequest",
                    Ver = 1.0,
                    //Hash = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                   Hash = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),//--cast
                    JwtToken = JwtToken,
                    Data = new
                    {
                        Data = new CustomerNeftDetailsApi
                        {
                            CustID = customerId,
                            DeviceID = _cache.DeviceId,
                            Jwt = JwtToken

                        }
                    }
                };

                var responseValue1 = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["NeftCustomerDetails"], JsonSerializer.Serialize<dynamic>(requestCash));
                var responseJson1 = JsonSerializer.Deserialize<ResponseData>(responseValue1);
                var data1 = responseJson1.data.GetRawText();
                Root root = JsonSerializer.Deserialize<Root>(data1);

                CustomerData customerData = root.CustomerData;
                var custid = customerData.CustomerName;

                SequenceGenerator dep = new SequenceGenerator();
                var uniqueKey = TokenManager.TokenManagement.Extract(JwtToken);
                var cacheDetails = JsonSerializer.Deserialize<CacheData>(RedisRun.Get(uniqueKey, null));
                var transId = (int)dep.getSequence(psdcontext, (byte)cacheDetails.FirmId, (byte)cacheDetails.BranchId, 54, 6);
                


                

                var existitem=psdcontext.PsdChequereconcilations.FirstOrDefault(x=> x.Chequeno==Data.chequeNo && x.DepositId==Data.depositId && x.ChequeSeq==Data.sequenceNo);
      
                if(existitem==null)
                {
                   //null checking

                    var Message = new { Status = "Not found" };                   

                    _Response.responseCode = 404;
                    var JsonString = JsonSerializer.Serialize(Message);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                   
                    return _Response;

                }
                existitem.BhId = Data.EmpId;
                existitem.BhVerifyDate = ModelContext.getDate();
                existitem.StatusId = 4;
               
                psdcontext.SaveChanges();
                string _clientID = Guid.NewGuid().ToString();

                SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));
                SubledgerRequest _subLedgerRequest = new SubledgerRequest();


                _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                _subLedgerRequest.Header.MessageId = dep.MessageId(psdcontext); //unique number generator//MessageId;
                _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                _subLedgerRequest.Header.Subject = "cheque bounce"; //Subject;
                _subLedgerRequest.DocumentDetail.FirmId = (short)existitem.FirmId; //FirmId;
                _subLedgerRequest.DocumentDetail.BranchId = (short)cacheDetails.BranchId;
                _subLedgerRequest.DocumentDetail.ModuleId = 4;
                _subLedgerRequest.DocumentDetail.DocumentId = Data.depositId;
                _subLedgerRequest.DocumentDetail.CustomerId = customerData == null ? " " : customerData.CustomerId;
                _subLedgerRequest.DocumentDetail.CustomerName = existitem.CustomerName;

                _subLedgerRequest.DocumentDetail.UserId = cacheDetails.UserId;
                _subLedgerRequest.AccountingVoucher.ChequeDetail.ChequeDate = DateTime.UtcNow;// Data.RealizationDate;//ChequeDate;
                _subLedgerRequest.AccountingVoucher.ChequeDetail.ChequeNo = existitem.Chequeno;// Data.ChequeNo;
                _subLedgerRequest.AccountingVoucher.ChequeDetail.BankBranchID = (int)existitem.BranchbankId;//(short)Data.BranchBankid;
                _subLedgerRequest.AccountingVoucher.ChequeDetail.BranchBank = Convert.ToInt32(existitem.SubsidiarybankAccountno);
                _subLedgerRequest.AccountingVoucher.ChequeDetail.ClearanceDate = DateTime.UtcNow.Date;//(short)Data.SubsidiaryBankAccountno;
                _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                _subLedgerRequest.AccountingVoucher.ChequeDetail.CustomerBank = existitem.CustomerBank;
                _subLedgerRequest.AccountingVoucher.Narration = "BEING CHQ BOUNCED" + "CHEQUE NO:-" + existitem.Chequeno + ",SEQ-" + existitem.ChequeSeq + "AMOUNT IS " + existitem.Amount;
               
                var descr = "";
                if (Data.depositId.Length < 16)
                {
                    descr = "CHQ BOUNCED-" + cacheDetails.BranchId + "," + Data.depositId.Substring(8, 6) + "-" + ((existitem.CustomerName.Length > 10) ? existitem.CustomerName.Substring(0, 10) : existitem.CustomerName) + ",SEQ-" + existitem.ChequeSeq + ",CHQNO-" + existitem.Chequeno;
                }
                else
                {
                    descr = "CHQ BOUNCED-" + cacheDetails.BranchId + "," + Data.depositId.Substring(8, 8) + "-" + ((existitem.CustomerName.Length > 10) ? existitem.CustomerName.Substring(0, 10) : existitem.CustomerName) + ",SEQ-" + existitem.ChequeSeq + ",CHQNO-" + existitem.Chequeno;
                }
                var accountEntry1 = new AccountingEntry
                {

                    ModuleId = 1, //(short)cacheDetails.ModuleId,
                    AccountNo = 41241,//33000
                    SubAccountNo = 200004,
                    Type = EntryTypes.D,
                    Amount = (decimal)existitem.Amount,
                    TransactionMode = TransactionModes.CH,
                    Description = descr,
                    ContraNo = 32103,//40500
                    SegmentId = 1,
                    BranchId = (short)existitem.BranchbankId,
                    ReferenceId = existitem.DepositId,
                };
                var accountEntry2 = new AccountingEntry
                {
                    ModuleId = 1,//(short)cacheDetails.ModuleId,
                    AccountNo = 32103,//33000
                    SubAccountNo = 100004,
                    Type = EntryTypes.C,
                    Amount = (decimal)existitem.Amount,
                    TransactionMode = TransactionModes.CH,
                    Description = descr,
                    ContraNo = 41241,//40500
                    SegmentId = 1,
                    BranchId = (short)existitem.BranchbankId,
                    ReferenceId = existitem.DepositId,
                };

                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                //}



                _subLedgerRequest.AccountingVoucher.Amount = (decimal)existitem.Amount;
                _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                _subLedgerRequest.AccountingVoucher.ReferenceNo = transId;
                _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Receipt;   //Enum
                _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CHEQUE;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay
                                                                                                  //_subLedgerRequest.AccountingVoucher.TransferDetail.ModuleId = TransferDetailModuleId;
                                                                                                  //_subLedgerRequest.AccountingVoucher.TransferDetail.IFSC = TransferDetailIfsc;
                                                                                                  //_subLedgerRequest.AccountingVoucher.TransferDetail.AccountNo = TransferDetailAccountNo;
                                                                                                  //_subLedgerRequest.AccountingVoucher.TransferDetail.Type = 0;//own account ,bank
                                                                                                  //_subLedgerRequest.AccountingVoucher.
                
                string transactionMessage = _subLedgerRequest.ToString();



                _subLedgerClient.PostMessage(transactionMessage);

                var message = new { status = "Success" };

                _Response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(message);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;

            }

            catch (Exception ex) 
            {
                //exception//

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

            ResponseData Response = Get(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;

            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<ChequeBounceData>(Data);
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
