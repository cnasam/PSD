using MACOM.Contracts.Model;
using MACOM.Contracts;
using MACOM.Integrations;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.DateFormat;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PSDMODULE.Redis;
using static RedisCacheDemo.RedisCacheStore;
using PSDMODULE.MessageClass;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using PSDMODULE.PSDModelClass.PSDCustomerSearch;


namespace PSDMODULE.PSDModelClass.Deposit
{
    public class DepositApi:VAPTBASEAPI
    {
        public DepositData Data { get; set; }
        ResponseData _response = new ResponseData();
        SubledgerRequest _subLedgerRequest = new SubledgerRequest();
        SequenceGenerator dep = new SequenceGenerator();
        Message sms = new Message();


        public ResponseData Post(DbContext[] db)
        {

            ModelContext modelContext = (ModelContext)db[0];



           // related to cash through deposit//


            if (Data.TransactionMethod.ToUpper() == "cash".ToUpper())
            {
                return Cashdeposit(db);
            }
            else //realted to deposit through cheque//

            {
                return  Chequedeposit(db);
               
            }

        }
        //deposit through cash//

        public ResponseData Cashdeposit(DbContext[] db)
        {
                ModelContext psdcontext = (ModelContext)db[0];

                var psdmaster = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.DocumentId && x.StatusId == 1).FirstOrDefault();
                if (psdmaster == null)
                {
                    _response.responseCode = 400;
                    var Jsonstrings = JsonSerializer.Serialize(new { status = "This Account is not active" });
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstrings);
                    return _response;

                }

            //insertion to PsdDuplicateCheck//

            var Insert = new PsdDuplicateCheck
            {
                DepositId = Data.DocumentId,
                CustId = Data.CustId,
                DepositAmont = Data.Amount,
                Type = "C",
                TraDt = ModelContext.getDate()

            };
            psdcontext.Add(Insert);
            psdcontext.SaveChanges();



                psdmaster.StatusId = 10;
                psdcontext.SaveChanges();

                using(var begintransaction = psdcontext.Database.BeginTransaction(System.Data.IsolationLevel.Serializable))
                {
                    begintransaction.CreateSavepoint("transaction");
                try
                {

                    

                    var psdminamount = psdcontext.GeneralParameters.Where(x => x.ParmtrId == 7 && _cache.ModuleId == x.ModuleId).Select(x => x.ParmtrValue).SingleOrDefault();
                    var maxamount = psdcontext.GeneralParameters.Where(x => x.ParmtrId == 18 && _cache.ModuleId == x.ModuleId).Select(x => x.ParmtrValue).SingleOrDefault();
                    if (DateFunctions.ValidateAmount(psdcontext, Data.Amount, Data.DocumentId, "C"))
                    {
                        _response.responseCode = 404;
                        psdmaster.StatusId = 1;
                        psdcontext.SaveChanges();
                        begintransaction.Commit();

                        var Jsontostring = JsonSerializer.Serialize(new { status = "Cash limit is exceeded" });
                        _response.data = JsonSerializer.Deserialize<dynamic>(Jsontostring);
                        return _response;

                    }

                    //sequence generation //

                    var tranid = dep.getSequence(psdcontext, Data.FirmId, Data.BranchId, (byte)Data.ModuleId, 6);
                    //insertion to PrivilagedSdDepositTran//

                    var tran = new PrivilagedSdDepositTran
                    {
                        DepositId = Data.DocumentId,
                        TransId = tranid,
                        //TraDt = DateFunctions.sysdatewithtime(psdcontext),
                        TraDt = ModelContext.getDate(),
                        Descr = "PSD DEPOSIT AMOUNT",
                        Amount = Data.Amount,
                        Type = "C",
                        AccountNo = 40557,
                        ContraNo = 33000,
                        ValueDt = ModelContext.getDate().Date,
                        //ValueDt = DateFunctions.sysdatewithouttime(psdcontext),
                        TransNo = 0,
                        VouchId = 0,
                        FirmId = Data.FirmId,
                        BranchId = Data.BranchId,
                        UserId = Convert.ToInt32(_cache.UserId),

                    };
                    psdcontext.PrivilagedSdDepositTrans.Add(tran);
                    psdmaster.DepositAmt = Data.Amount + psdmaster.DepositAmt;
                    //psdmaster.TransactionDate = DateFunctions.sysdatewithtime(psdcontext);
                    psdmaster.TransactionDate = ModelContext.getDate();
                    psdmaster.StatusId = 1;
                    string _clientID = Guid.NewGuid().ToString();


                    SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));

                    _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                    _subLedgerRequest.Header.MessageId = dep.MessageId(psdcontext);  //unique number generator//MessageId;
                    //_subLedgerRequest.Header.MessageDate = DateFunctions.sysdatewithouttime(psdcontext); //MessageDate;
                    _subLedgerRequest.Header.MessageDate = ModelContext.getDate().Date;
                    _subLedgerRequest.Header.Subject = "Deposit"; //Subject;
                    _subLedgerRequest.DocumentDetail.FirmId = Data.FirmId; //FirmId;
                    _subLedgerRequest.DocumentDetail.BranchId = (short)_cache.BranchId;
                    _subLedgerRequest.DocumentDetail.ModuleId = 54;
                    _subLedgerRequest.DocumentDetail.DocumentId = Data.DocumentId;
                    _subLedgerRequest.DocumentDetail.CustomerId = Data.CustId;
                    _subLedgerRequest.DocumentDetail.CustomerName = Data.CustName;
                    _subLedgerRequest.DocumentDetail.UserId = _cache.UserId;
                    
                    _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                    _subLedgerRequest.AccountingVoucher.Narration = "BEING-" + tran.Descr;
                    if (_cache.BranchId == Data.BranchId)
                    {

                        var accountEntry1 = new AccountingEntry
                        {
                            ModuleId = 1, //(short)cacheDetails.ModuleId,
                            AccountNo = 33000,//33000
                            Type = EntryTypes.D,
                            Amount = tran.Amount,
                            TransactionMode = TransactionModes.CS,
                            Description = tran.Descr,
                            ContraNo = 40557,//40500
                            SegmentId = 1,
                            BranchId = Data.BranchId,
                            ReferenceId = tran.DepositId,

                        };
                        var accountEntry2 = new AccountingEntry
                        {
                            ModuleId = 54,//(short)cacheDetails.ModuleId,
                            AccountNo = 40557,//33000
                            Type = EntryTypes.C,
                            Amount = tran.Amount,
                            TransactionMode = TransactionModes.CS,
                            Description = tran.Descr,
                            ContraNo = 33000,//40500
                            SegmentId = 1,
                            BranchId = (short)_cache.BranchId,
                            ReferenceId = tran.DepositId,

                        };

                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                    }
                    if (_cache.BranchId != Data.BranchId)
                    {
                        var accountEntry3 = new AccountingEntry
                        {
                            ModuleId = 1,//(short)cacheDetails.ModuleId,
                            AccountNo = 33000,//33000
                            Type = EntryTypes.D,
                            Amount = tran.Amount,
                            TransactionMode = TransactionModes.CS,
                            Description = tran.Descr,
                            ContraNo = 31003,//40500
                            SegmentId = 1,
                            BranchId = (short)_cache.BranchId,
                            ReferenceId = tran.DepositId,

                        };
                        var accountEntry4 = new AccountingEntry
                        {
                            ModuleId = 1,// (short)cacheDetails.ModuleId,
                            AccountNo = 31003,//33000
                            Type = EntryTypes.C,
                            Amount = tran.Amount,
                            TransactionMode = TransactionModes.CS,
                            Description = tran.Descr,
                            ContraNo = 33000,//40500
                            SegmentId = 1,
                            //branchid must insert
                            BranchId = (short)_cache.BranchId,
                            ReferenceId = tran.DepositId,

                        };

                        var accountEntry5 = new AccountingEntry
                        {
                            ModuleId = 1,// (short)cacheDetails.ModuleId,
                            AccountNo = 31003,//33000
                            Type = EntryTypes.D,
                            Amount = tran.Amount,
                            TransactionMode = TransactionModes.CS,
                            Description = tran.Descr,
                            ContraNo = 40557,//40500
                            SegmentId = 1,
                            //branchid must insert
                            BranchId = Data.BranchId,
                            ReferenceId = tran.DepositId,
                        };


                        var accountEntry6 = new AccountingEntry
                        {
                            ModuleId = 54, // (short)cacheDetails.ModuleId,
                            AccountNo = 40557,//33000
                            Type = EntryTypes.C,
                            Amount = tran.Amount,
                            TransactionMode = TransactionModes.CS,
                            Description = tran.Descr,
                            ContraNo = 31003,//40500
                            SegmentId = 1,
                            BranchId = Data.BranchId,
                            ReferenceId = tran.DepositId,
                        };

                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);
                    }


                    _subLedgerRequest.AccountingVoucher.Amount = tran.Amount;
                    _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                    _subLedgerRequest.AccountingVoucher.ReferenceNo = tranid;
                    _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Receipt;  //Enum
                    _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CASH;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay
                                                                                                    //_subLedgerRequest.AccountingVoucher.TransferDetail.Type = 0;//own account ,bank
                   // Console.WriteLine(_subLedgerRequest.ToString());                                                                              //_subLedgerRequest.AccountingVoucher.
                    string transactionMessage = _subLedgerRequest.ToString();
                  //  Console.WriteLine(transactionMessage);




                    var today = ModelContext.getDate();

                   // Console.WriteLine("Date and Time Today : " + today);

                    var NewBlock = psdcontext.PsdDuplicateChecks.Where(x => x.DepositId == Data.DocumentId && x.CustId == Data.CustId &&
                                   x.DepositAmont == Data.Amount && x.Type == "C" && x.TraDt >= today.AddMinutes(-2)).ToList();

                    if (NewBlock.Count > 1)
                    {
                        _response.responseCode = 404;
                        psdmaster.StatusId = 1;
                        psdcontext.SaveChanges();
                        begintransaction.Commit();
                        var Jsontostring = JsonSerializer.Serialize(new { status = "Duplicate detected.Please avoid repeating the same entry within 2 minutes." });
                        _response.data = JsonSerializer.Deserialize<dynamic>(Jsontostring);
                        return _response;
                    }


                    _subLedgerClient.PostMessage(transactionMessage);
                   // Console.WriteLine("Success");


                    psdcontext.SaveChanges();
                    begintransaction.Commit();


                            //api to api call//

                    var hashCodeCash = new CustomerNeftDetailsApi
                    {

                        CustID = Data.CustId,
                        DeviceID = _cache.DeviceId,
                        Jwt = JwtToken
                    };

                    string HashStringIpPsd = JsonSerializer.Serialize<CustomerNeftDetailsApi>(hashCodeCash).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                   // string a = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));


                    string a = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

                    var requestCash = new
                    {
                        Type = "CNftDetailsRequest",
                        Ver = 1.0,
                        Hash = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                        //Hash = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                        JwtToken = JwtToken,
                        Data = new
                        {
                            Data = new CustomerNeftDetailsApi
                            {
                                CustID = Data.CustId,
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

                        sms.SendSms("Deposit Message Send To Customer", Data.FirmId, Data.BranchId, Data.DocumentId, 54, Data.CustId, "MABENN", PhoneNumber, String.Format("Dear Member, INR {0} is credited in your {1} A/c {2} on {3}. Aval Bal is INR {4} /- MABEN NIDHI LTD", Data.Amount, "PSD", Data.DocumentId, DateTime.Now.ToString(), psdmaster.DepositAmt));
                    }
                    _response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "Success", type = "Cash", transid = tranid });
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _response;

                }
                catch (Exception ex)
                {

                    var message = new { Status = "something went wrong" };
                    psdcontext.ChangeTracker.Clear();
                    var data4 = psdcontext.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == Data.DocumentId);
                    data4.StatusId = 1;
                    psdcontext.SaveChanges();
                    begintransaction.Commit();
                    _response.responseCode = 400;
                    var Jsonstring1 = JsonSerializer.Serialize(message);
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring1);
                    return _response;
                
                }  

        }
          
}              //deposit through cheque//

              public ResponseData Chequedeposit(DbContext[] db)
              {
                 ModelContext psdcontext = (ModelContext)db[0];

                 var cheque =psdcontext.PsdChequereconcilations.Where(x=>x.DepositId == Data.DocumentId &&( x.StatusId ==0 || x.StatusId==1 ||x.StatusId==2) ).FirstOrDefault();
                 if (cheque != null) {

                    _response.responseCode = 404;
                    var json = JsonSerializer.Serialize(new { status = "Already a request is pending for approval" });
                    _response.data = JsonSerializer.Deserialize<dynamic>(json);
                    return _response;

                 }
              var psdmasrercheque = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.DocumentId && x.StatusId == 1).SingleOrDefault();
              if(psdmasrercheque == null)
              {
                    _response.responseCode = 404;
                    var json = JsonSerializer.Serialize(new { status = "Account is not active" });
                    _response.data = JsonSerializer.Deserialize<dynamic>(json);
                    return _response;
              }

                var chequesequence =dep.getSequence(psdcontext, (byte) Data.FirmId,(short)Data.BranchId,(byte)Data.ModuleId,5);

               psdmasrercheque.StatusId = 10;
               psdcontext.SaveChanges();
               using (var begintransaction = psdcontext.Database.BeginTransaction(System.Data.IsolationLevel.Serializable))
               {
                begintransaction.CreateSavepoint("transaction");
                try
                {
                    var uniqueKey = TokenManager.TokenManagement.Extract(JwtToken);
                    var cacheDetails = JsonSerializer.Deserialize<CacheData>(RedisRun.Get(uniqueKey, null));

                    //insertion to PsdChequereconcilation//
                    var chequereconcilation = new PsdChequereconcilation
                    {
                        FirmId = (byte)_cache.FirmId,
                        BranchId = (short)_cache.BranchId,
                        ModuleId=_cache.ModuleId,
                        Chequeno = Data.Chequeno,
                        CustomerName = Data.CustName,
                        CustomerBank = Data.CustBank,
                        ChqSubmiteDate = DateTime.Parse(Data.ChequeSubmitDate),
                        Amount = Data.Amount,
                        DepositId = Data.DocumentId,
                        SubsidiarybankAccountno =Data.SubsidiaryBankAccountNo,

                        SubsidiarybankName = Data.SubsidiaryBankName,
                        RealizationDate = DateTime.Parse(Data.RealizationDate),
                        EmployeeCode = Data.EmployeeCode,
                        ChequeSeq = chequesequence,
                        StatusId = 0,
                        BranchbankId =(short)Data.BranchBankid,

                    };
                    psdcontext.PsdChequereconcilations.Add(chequereconcilation);
                    chequereconcilation.StatusId = 0;
                    psdmasrercheque.StatusId = 1;
                    string _clientID = Guid.NewGuid().ToString();

                    SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));
                    _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                    _subLedgerRequest.Header.MessageId = dep.MessageId(psdcontext); //unique number generator//MessageId;
                    _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                    _subLedgerRequest.Header.Subject = "Cheque submit"; //Subject;
                    _subLedgerRequest.DocumentDetail.FirmId = Data.FirmId; //FirmId;
                    _subLedgerRequest.DocumentDetail.BranchId = (short)_cache.BranchId;
                    _subLedgerRequest.DocumentDetail.ModuleId = 54;
                    _subLedgerRequest.DocumentDetail.DocumentId = Data.DocumentId;
                    _subLedgerRequest.DocumentDetail.CustomerId = Data.CustId;
                    _subLedgerRequest.DocumentDetail.CustomerName = Data.CustName;
                    _subLedgerRequest.DocumentDetail.UserId = _cache.UserId;
                    _subLedgerRequest.AccountingVoucher.ChequeDetail.ChequeDate = DateTime.Parse(Data.RealizationDate).Date;// Data.RealizationDate;//ChequeDate;
                    _subLedgerRequest.AccountingVoucher.ChequeDetail.ChequeNo = Data.Chequeno;
                    _subLedgerRequest.AccountingVoucher.ChequeDetail.BankBranchID = (int)Data.BranchBankid;
                    _subLedgerRequest.AccountingVoucher.ChequeDetail.BranchBank = Convert.ToInt32(Data.SubsidiaryBankAccountNo);
                    _subLedgerRequest.AccountingVoucher.ChequeDetail.CustomerBank = Data.CustBank;
                    _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                    _subLedgerRequest.AccountingVoucher.Narration = "BEING CHQ RCVD - " + _cache.BranchId + ",NO - " + Data.Chequeno + " - " + chequesequence + "FOR " + Data.DocumentId + " AMOUNT IS " + Data.Amount;//CQ Rcvd for " +Data.DepositId+"Amount is "+Data.Amount;

                    var accountEntry1 = new AccountingEntry
                    {
                        ModuleId = 1, //(short)cacheDetails.ModuleId,
                        AccountNo = 32103,
                        SubAccountNo = 100004,
                        Type = EntryTypes.D,
                        Amount = Data.Amount,
                        TransactionMode = TransactionModes.CH,
                        Description = "CHQ RCVD-PSD-" + _cache.BranchId + "," + Data.DocumentId.Substring(8, 8) + "-" + ((Data.CustName.Length > 10) ? Data.CustName.Substring(0, 10) : Data.CustName) + ",SEQ-" + chequesequence + ",CHQNO-" + Data.Chequeno, //CHQ RCVD-"+Data.ChequeNo+"-"+Data.DepositId,
                        ContraNo = 41241,//40500
                        SegmentId = 1,
                        BranchId = (short)Data.BranchBankid,//(short)cacheDetails.BranchId,
                        ReferenceId = Data.DocumentId,

                    };
                    var accountEntry2 = new AccountingEntry
                    {
                        ModuleId = 1,//(short)cacheDetails.ModuleId,
                        AccountNo = 41241,
                        SubAccountNo = 200004,
                        Type = EntryTypes.C,
                        Amount = Data.Amount,
                        TransactionMode = TransactionModes.CH,
                        Description = "CHQ RCVD-PSD-" + _cache.BranchId + "," + Data.DocumentId.Substring(8, 8) + "-" + ((Data.CustName.Length > 10) ? Data.CustName.Substring(0, 10) : Data.CustName) + ",SEQ-" + chequesequence + ",CHQNO-" + Data.Chequeno,
                        ContraNo = 32103,//40500
                        SegmentId = 1,
                        BranchId = (short)Data.BranchBankid,//(short)cacheDetails.BranchId,
                        ReferenceId = Data.DocumentId,
                    };

                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);

                    _subLedgerRequest.AccountingVoucher.Amount = Data.Amount;
                    _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                    _subLedgerRequest.AccountingVoucher.ReferenceNo = chequesequence;//Convert.ToInt64(Data.DepositId);
                    _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Receipt;  //Enum
                    _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CHEQUE;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay
                                                                                                      //_subLedgerRequest.AccountingVoucher.
                    string transactionMessage = _subLedgerRequest.ToString();
                    _subLedgerClient.PostMessage(transactionMessage);


                  

                    _response.responseCode = 200;
                    psdcontext.SaveChanges();
                    begintransaction.Commit();
                    var Jsonstring = JsonSerializer.Serialize(new { status = "Success", type = "Cheque", transId = chequesequence });
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _response;



                }
               

                   catch (Exception ex)
                   {
                    //exception//
                    var message = new { Status = "something went wrong" };
                    _response.responseCode = 400;
                    psdcontext.ChangeTracker.Clear();
                    var data4 = psdcontext.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == Data.DocumentId);
                    data4.StatusId = 1;
                    psdcontext.SaveChanges();
                    begintransaction.Commit();
                    var Jsonstring = JsonSerializer.Serialize(message);
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _response;

                   }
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
            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<DepositData>(Data);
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
    



