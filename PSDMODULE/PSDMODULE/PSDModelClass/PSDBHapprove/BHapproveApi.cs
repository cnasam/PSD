
using PSDMODULE.PSDModel;
using PSDMODULE.Redis;
using static RedisCacheDemo.RedisCacheStore;
using TokenManager;
using System.Text.Json;
using PSDMODULE.PSDModelClass.DateFormat;
using String = System.String;
using MACOM.Integrations;
using MACOM.Contracts;
using MACOM.Contracts.Model;
using Microsoft.EntityFrameworkCore;
using PSDMODULE.MessageClass;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using PSDMODULE.PSDModelClass.PSDCustomerSearch;
using iText.Html2pdf.Css.Resolve;
using PSDMODULE.MACUAT;


namespace PSDMODULE.PSDModelClass.PSDBHapprove
{
    public class BHapproveApi : VAPTBASEAPI
    {
        private BHapproveData _chequereconcilation;
        ResponseData _Response = new ResponseData();

        Message sms = new Message();
        SequenceGenerator dep = new SequenceGenerator();

        public BHapproveData Data { get => _chequereconcilation; set => _chequereconcilation = value; }
       
        public ResponseData Get(DbContext[] db)
        {
            //responsedata of bh approve

            return BhApprove(db);
        }

        private ResponseData BhApprove(DbContext[] db)
        {
            try
            {
                //Api for BH approve//

                ModelContext modelContext = (ModelContext)db[0];
                string uniqueKey = TokenManagement.Extract(JwtToken);
                var cache = JsonSerializer.Deserialize<CacheData>(RedisRun.Get(uniqueKey, null));
                SubledgerRequest _subLedgerRequest = new SubledgerRequest();


                 var transId = (int)dep.getSequence(modelContext, (byte)cache.FirmId, (short)cache.BranchId, 54, 6);
               

                var existitem = modelContext.PsdChequereconcilations.FirstOrDefault(x => x.DepositId == _chequereconcilation.DepositId && x.Chequeno == _chequereconcilation.ChequeNo && x.ChequeSeq == _chequereconcilation.SequenceNo && (x.StatusId == 1 || x.StatusId == 2));
                if (existitem == null)
                {
                    //checking null function

                    var result = new { status = "notFound" };
                    var JsonString = JsonSerializer.Serialize(result);
                    _Response.responseCode = 404;

                    _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                    return _Response;
                }
                else
                {
                    //updation and status id change
                    existitem.BhId = _chequereconcilation.BhId;
                    existitem.BhVerifyDate = ModelContext.getDate();
                    existitem.StatusId = 3;

                   
                    var data5 = modelContext.PsdChequereconcilations.Where(x => x.DepositId == _chequereconcilation.DepositId && x.Chequeno == _chequereconcilation.ChequeNo && x.ChequeSeq == _chequereconcilation.SequenceNo).SingleOrDefault();
                    if (_chequereconcilation.DepositId.Length == 16)
                    {


                       

                        var data3 = modelContext.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == _chequereconcilation.DepositId);

                        //insert to PsdDuplicateCheck

                        var Insert = new PsdDuplicateCheck
                        {
                            DepositId = Data.DepositId,
                            DepositAmont = (decimal)data5.Amount,
                            CustId = data3.CustId,
                            Type = "C",
                            TraDt = ModelContext.getDate(),
                        };

                        modelContext.Add(Insert);

                        //insert to PrivilagedSdDepositTran

                        var data1 = new PrivilagedSdDepositTran
                        {
                            FirmId = (byte)data5.FirmId,
                            BranchId = (short)data5.BranchId,
                            DepositId = _chequereconcilation.DepositId,
                            TransNo = 0,
                            Amount = (decimal)data5.Amount,
                            Descr = "BY CHQ RCVD -PSD DEPOSIT- " + data5.BranchId + ",NO - " + data5.Chequeno + ",SEQ-" + data5.ChequeSeq,
                            Type = "C",
                            AccountNo = 40557,//(int)data5.SubsidiarybankAccountno,
                            ContraNo = 32100,
                            VouchId = 0,
                            TraDt=ModelContext.getDate(),
                            ValueDt = DateTime.Parse(_chequereconcilation.ChequeClearDate),
                            TransId = transId,
                            UserId= Convert.ToInt32( _cache.UserId),

                        };
                        modelContext.PrivilagedSdDepositTrans.Add(data1);

                       

                        if (data3 == null)
                        {
                            //null checking
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 404;


                           // Console.WriteLine("not found");
                            return _Response;
                        }
                        else
                        {
                            data3.DepositAmt = (decimal)(data3.DepositAmt + data5.Amount);
                            data3.TransactionDate = ModelContext.getDate();
                                                                          
                            
                            string _clientID = Guid.NewGuid().ToString();


                            SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));

                            _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                            _subLedgerRequest.Header.MessageId = dep.MessageId(modelContext); //unique number generator//MessageId;
                            _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                            _subLedgerRequest.Header.Subject = "cheque approve"; //Subject;
                            _subLedgerRequest.DocumentDetail.FirmId = (short)data3.FirmId; //FirmId;
                            _subLedgerRequest.DocumentDetail.BranchId = (short)_cache.BranchId;
                            _subLedgerRequest.DocumentDetail.ModuleId = 54;
                            _subLedgerRequest.DocumentDetail.DocumentId = data1.DepositId;
                            _subLedgerRequest.DocumentDetail.CustomerId = (string)data3.CustId;
                            _subLedgerRequest.DocumentDetail.CustomerName = (string)data3.CustName;
                            _subLedgerRequest.DocumentDetail.UserId = cache.UserId;
                            // _subLedgerRequest.Notification.SmsBatch.sms.Add(Sms);
                            // _subLedgerRequest.Notification.NotificationType = MACOM.Contracts.NotificationTypes.SMS;//(MACOM.Contracts.Model.NotificationTypes)NotificationType;   //SMS=0   MAIL=1
                            _subLedgerRequest.AccountingVoucher.ChequeDetail.ChequeDate = (DateTime)data5.ChqSubmiteDate;//ChequeDate;
                            _subLedgerRequest.AccountingVoucher.ChequeDetail.CustomerBank = data5.CustomerBank;
                            _subLedgerRequest.AccountingVoucher.ChequeDetail.ChequeNo = data5.Chequeno;
                            _subLedgerRequest.AccountingVoucher.ChequeDetail.BankBranchID = (int)data5.BranchbankId;
                            _subLedgerRequest.AccountingVoucher.ChequeDetail.BranchBank = Convert.ToInt32(data5.SubsidiarybankAccountno);
                            _subLedgerRequest.AccountingVoucher.ChequeDetail.ClearanceDate = DateTime.UtcNow.Date;
                            _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                            _subLedgerRequest.AccountingVoucher.Narration = "BEING CHEQUE CLEARED-PSD DEPOSIT-,CHEQUE NO:-" + data5.Chequeno + "AMOUNT IS " + data5.Amount;
                            if (data5.BranchbankId == data3.BranchId)
                            {


                                var accountEntry1 = new AccountingEntry
                                {
                                    ModuleId = 1, //(short)cacheDetails.ModuleId,
                                    AccountNo = 41241,
                                    SubAccountNo = 200004,
                                    Type = EntryTypes.D,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "CHQ RCVD-PSD-" + data5.BranchId + "," + Data.DepositId.Substring(8, 8) + "-" + ((data3.CustName.Length > 10) ? data3.CustName.Substring(0, 10) : data3.CustName) + ",SEQ-" + data5.ChequeSeq + ",CHQNO-" + data5.Chequeno,
                                    ContraNo = 32103,
                                    SegmentId = 1,
                                    BranchId = (short)data5.BranchbankId,//(short)Chequereconcilation.BranchId,//(short)cache.BranchId,//data3.BranchId,
                                    ReferenceId = data3.DepositId,

                                };
                                var accountEntry2 = new AccountingEntry
                                {
                                    ModuleId = 1,//(short)cacheDetails.ModuleId,
                                    AccountNo = 32103,
                                    SubAccountNo = 100004,
                                    Type = EntryTypes.C,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "CHQ RCVD-PSD-" + data5.BranchId + "," + Data.DepositId.Substring(8, 8) + "-" + ((data3.CustName.Length > 10) ? data3.CustName.Substring(0, 10) : data3.CustName) + ",SEQ-" + data5.ChequeSeq + ",CHQNO-" + data5.Chequeno,
                                    ContraNo = 41241,//40500
                                    SegmentId = 1,
                                    BranchId = (short)data5.BranchbankId,//(short)Chequereconcilation.BranchId,//(short) cache.BranchId,//data3.BranchId,
                                    ReferenceId = data3.DepositId,

                                };

                                var accountEntry3 = new AccountingEntry
                                {
                                    ModuleId = 1, //(short)cacheDetails.ModuleId,
                                    AccountNo = 32100,
                                    SubAccountNo = Convert.ToInt32(data5.SubsidiarybankAccountno),
                                    Type = EntryTypes.D,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "CHQ RCVD-PSD-" + data5.BranchId + "," + Data.DepositId.Substring(8, 8) + "-" + ((data3.CustName.Length > 10) ? data3.CustName.Substring(0, 10) : data3.CustName) + ",SEQ-" + data5.ChequeSeq + ",CHQNO-" + data5.Chequeno,
                                    ContraNo = 40557,//40500
                                    SegmentId = 1,
                                    BranchId = (short)data5.BranchbankId,//(short)Chequereconcilation.BranchId,//data3.BranchId,
                                    ReferenceId = data3.DepositId,

                                };
                                var accountEntry4 = new AccountingEntry
                                {
                                    ModuleId = 54,//(short)cacheDetails.ModuleId,
                                    AccountNo = 40557,//33000
                                    Type = EntryTypes.C,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "BY CHQ CLEARED -PSD DEPOSIT- " + data5.BranchId + ",NO - " + data5.Chequeno + ",SEQ-" + data5.ChequeSeq,
                                    ContraNo = 32100,//40500
                                    SegmentId = 1,
                                    BranchId = (short)data5.BranchbankId,//(short)Chequereconcilation.BranchId,//data3.BranchId,
                                    ReferenceId = data3.DepositId,
                                };


                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);//.AccountingEntries.Add(account);
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);
                            }
                            else
                            {
                                //accounts entry

                                var accountEntry1 = new AccountingEntry
                                {
                                    ModuleId = 1, //(short)cacheDetails.ModuleId,
                                    AccountNo = 41241,
                                    SubAccountNo = 200004,
                                    Type = EntryTypes.D,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "CHQ RCVD-PSD-" + data5.BranchId + "," + Data.DepositId.Substring(8, 8) + "-" + ((data3.CustName.Length > 10) ? data3.CustName.Substring(0, 10) : data3.CustName) + ",SEQ-" + data5.ChequeSeq + ",CHQNO-" + data5.Chequeno,
                                    ContraNo = 32103,
                                    SegmentId = 1,
                                    BranchId = (short)data5.BranchbankId,//(short)Chequereconcilation.BranchId,//(short)cache.BranchId,//data3.BranchId,
                                    ReferenceId = data3.DepositId,

                                };
                                var accountEntry2 = new AccountingEntry
                                {
                                    ModuleId = 1,//(short)cacheDetails.ModuleId,
                                    AccountNo = 32103,
                                    SubAccountNo = 100004,
                                    Type = EntryTypes.C,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "CHQ RCVD-PSD-" + data5.BranchId + "," + Data.DepositId.Substring(8, 8) + "-" + ((data3.CustName.Length > 10) ? data3.CustName.Substring(0, 10) : data3.CustName) + ",SEQ-" + data5.ChequeSeq + ",CHQNO-" + data5.Chequeno,
                                    ContraNo = 41241,//40500
                                    SegmentId = 1,
                                    BranchId = (short)data5.BranchbankId,//(short)Chequereconcilation.BranchId,//(short)cache.BranchId,//data3.BranchId,
                                    ReferenceId = data3.DepositId,

                                };

                                var accountEntry3 = new AccountingEntry
                                {
                                    ModuleId = 1, //(short)cacheDetails.ModuleId,
                                    AccountNo = 32100,
                                    SubAccountNo = Convert.ToInt32( data5.SubsidiarybankAccountno),
                                    Type = EntryTypes.D,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "CHQ RCVD-PSD-" + data5.BranchId + "," + Data.DepositId.Substring(8, 8) + "-" + ((data3.CustName.Length > 10) ? data3.CustName.Substring(0, 10) : data3.CustName) + ",SEQ-" + data5.ChequeSeq + ",CHQNO-" + data5.Chequeno,
                                    ContraNo = 31003,//40500
                                    SegmentId = 1,
                                    BranchId = (short)data5.BranchbankId,//(short)Chequereconcilation.BranchId,//data3.BranchId,
                                    ReferenceId = data3.DepositId,

                                };
                                var accountEntry4 = new AccountingEntry
                                {
                                    ModuleId = 1,//(short)cacheDetails.ModuleId,
                                    AccountNo = 31003,//33000
                                    SubAccountNo = 0,
                                    Type = EntryTypes.C,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "BY CHQ CLEARED -PSD DEPOSIT- " + data5.BranchId + ",NO - " + data5.Chequeno + ",SEQ-" + data5.ChequeSeq,
                                    ContraNo = 32100,//40500
                                    SegmentId = 1,
                                    BranchId = (short)data5.BranchbankId,//(short)Chequereconcilation.BranchId,//data3.BranchId,
                                    ReferenceId = data3.DepositId,
                                };
                                var accountEntry5 = new AccountingEntry
                                {
                                    ModuleId = 1,//(short)cacheDetails.ModuleId,
                                    AccountNo = 31003,//33000
                                    SubAccountNo = 0,
                                    Type = EntryTypes.D,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "BY CHQ CLEARED -PSD DEPOSIT- " + data5.BranchId + ",NO - " + data5.Chequeno + ",SEQ-" + data5.ChequeSeq,
                                    ContraNo = 40557,//40500
                                    SegmentId = 1,
                                    BranchId = data3.BranchId,
                                    ReferenceId = data3.DepositId,
                                };
                                var accountEntry6 = new AccountingEntry
                                {
                                    ModuleId = 54,//(short)cacheDetails.ModuleId,
                                    AccountNo = 40557,//33000
                                    SubAccountNo = 0,
                                    Type = EntryTypes.C,
                                    Amount = (decimal)data5.Amount,
                                    TransactionMode = TransactionModes.CH,
                                    Description = "BY CHQ CLEARED -PSD DEPOSIT- " + data5.BranchId + ",NO - " + data5.Chequeno + ",SEQ-" + data5.ChequeSeq,
                                    ContraNo = 31003,//40500
                                    SegmentId = 1,
                                    BranchId = data3.BranchId,
                                    ReferenceId = data3.DepositId,
                                };

                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                                _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);
                            }
                            _subLedgerRequest.AccountingVoucher.Amount = (decimal)data5.Amount;
                            _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                            _subLedgerRequest.AccountingVoucher.ReferenceNo = transId;
                            _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Receipt;  //Enum
                            _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CHEQUE;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay

                            string transactionMessage = _subLedgerRequest.ToString();


                            var today = ModelContext.getDate();

                            var NewBlock = modelContext.PsdDuplicateChecks.Where(x => x.DepositId == Data.DepositId && x.CustId == data3.CustId &&
                                           x.DepositAmont == data5.Amount && x.Type == "C" && x.TraDt >= today.AddMinutes(-2)).ToList();

                            if (NewBlock.Count() > 1)
                            {
                                //checking the count

                                _Response.responseCode = 404;
                                var JsonString = JsonSerializer.Serialize(new { status = "Duplicate detected.Please avoid repeating the same entry within 2 minutes." });
                                _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                                return _Response;
                            }

                            //************************************

                            modelContext.SaveChanges();


                            _subLedgerClient.PostMessage(transactionMessage);

                            modelContext.SaveChanges();
                            const int visibleCharacters = 4;
                            const int maskLength = 12;
                            string visiblePart = data3.DepositId.Substring(data3.DepositId.Length - visibleCharacters);

                            // Create the masked deposit ID by adding asterisks (*) before the visible part
                            string maskedDepositId = new string('*', maskLength) + visiblePart;

                            //api to api call

                            var hashCodeCash = new CustomerNeftDetailsApi
                            {

                                CustID = data3.CustId,
                                DeviceID = _cache.DeviceId,
                                Jwt = JwtToken
                            };

                            string HashStringIpPsd = JsonSerializer.Serialize<CustomerNeftDetailsApi>(hashCodeCash).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                            string a = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

                           // string a = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));
                           // Console.WriteLine(HashStringIpPsd);

                            var requestCash = new
                            {
                                Type = "CNftDetailsRequest",
                                Ver = 1.0,
                                //Hash = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                                Hash = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                                JwtToken = JwtToken,
                                Data = new
                                {
                                    Data = new CustomerNeftDetailsApi
                                    {
                                        CustID = data3.CustId,
                                        DeviceID = _cache.DeviceId,
                                        Jwt = JwtToken

                                    }
                                }
                            };

                            var responseValue1 = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["NeftCustomerDetails"], JsonSerializer.Serialize<dynamic>(requestCash));
                            var responseJson1 = JsonSerializer.Deserialize<ResponseData>(responseValue1);
                            var datas = responseJson1.data.GetRawText();
                            Root root = JsonSerializer.Deserialize<Root>(datas);

                            CustomerData customerData = root.CustomerData;

                            string PhoneNumber = "1111111111";
                            if (customerData != null)
                            {

                                try
                                {
                                    if (customerData.CustomerPhone1.StartsWith("6") || customerData.CustomerPhone1.StartsWith("7") || customerData.CustomerPhone1.StartsWith("8") || customerData.CustomerPhone1.StartsWith("9") || customerData.CustomerPhone2.StartsWith("6") || customerData.CustomerPhone2.StartsWith("7") || customerData.CustomerPhone2.StartsWith("8") || customerData.CustomerPhone2.StartsWith("9"))
                                    {

                                        if (customerData.CustomerPhone1.Length == 10 || customerData.CustomerPhone2.Length == 10)
                                        {
                                            var showdata = new
                                            {

                                                Phone1 = customerData.CustomerPhone1.Length == 10 ? customerData.CustomerPhone1 : customerData.CustomerPhone2,


                                            };
                                            PhoneNumber = showdata.Phone1;

                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    PhoneNumber = "1111111111";
                                }

                            }

                            if (PhoneNumber != "1111111111")
                            {
                                //send to exact phoneno of customer

                                sms.SendSms("Deposit Message Send To Customer", (byte)data5.FirmId, (short)data5.BranchId, data3.DepositId, 54, data3.CustId, "MABENN", PhoneNumber, String.Format("Dear Member, INR {0}  is credited in your {1}  A/c {2} on {3}. Aval Bal is INR {4} /- MABEN NIDHI LTD", data5.Amount, "PSD", maskedDepositId, /*DateFunctions.sysdatewithouttime(modelContext)*/ModelContext.getDate().Date, data3.DepositAmt.ToString("F2")));
                            }
                            _Response.responseCode = 200;
                            var message = new { status = "Success", transid = transId };
                            var Jsonstring = JsonSerializer.Serialize(message);
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }
                    }
                    else
                    {
                        _Response.responseCode = 400;
                        

                        return _Response;
                    }
                }
            }
            catch (Exception ex)
            {
                //catch block excpetion

                var message = new { Status = "something went wrong" };
                _Response.responseCode = 400;

                return _Response;

            }
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            Data.DeviceID = base._cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<BHapproveData>(Data);
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }

        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here        
            // Initialize a list to hold any validation exceptions that occur

            string uniqueKey = TokenManagement.Extract(JwtToken);
            var cache = JsonSerializer.Deserialize<CacheData>(RedisRun.Get(uniqueKey, null));
            List<Exception> FailedValidations = new List<Exception>();


            return FailedValidations;
        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData _Response = Get(db);
            return _Response;

        }

    }
}







