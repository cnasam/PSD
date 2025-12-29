
using MACOM.Contracts;
using MACOM.Contracts.Model;
using MACOM.Integrations;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using PSDMODULE.MessageClass;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using PSDMODULE.PSDModelClass.DateFormat;
using PSDMODULE.PSDModelClass.PSDCustomerSearch;
using PSDMODULE.Redis;
using System.Text.Json;
using static RedisCacheDemo.RedisCacheStore;

namespace PSDMODULE.PSDModelClass.withdrawal
{
    public class withdrawalApi : BaseApi
    {
        public withdrawalData Data { get; set; }
        ResponseData _Response = new ResponseData();
        SequenceGenerator dep = new SequenceGenerator();
        SubledgerRequest subledgerRequest = new SubledgerRequest();
        Message sms = new Message();

        //withdrawal api//

        public ResponseData withdraw(DbContext[] db)
        {
            ModelContext modelContext = (ModelContext)db[0];
            //insert to PsdDuplicateCheck //

            var Insert = new PsdDuplicateCheck
            {
                DepositId = Data.DepositId,
                CustId = Data.Customerid,
                DepositAmont = Data.Amount,
                Type = "D",
                TraDt = ModelContext.getDate(),
            };

            modelContext.Add(Insert);

            modelContext.SaveChanges();

            //******************************

            //cash through withdrawal//
            //

            if (Data.TransactionMethod.ToLower() == "cash")
            {
                return saveCash(db);
            }

            //bank through withdrawal//

            else if (Data.TransactionMethod.ToLower() == "bank")
            {
                return SaveBank(db);
            }
            //cheque through withdrawal

            else if (Data.TransactionMethod.ToLower() == "cheque")
            {
                return SaveCheque(db);
            }

            else
            {
                _Response.responseCode = 404;
                var Jsonstring = JsonSerializer.Serialize(new { status = "There is no other transaction method available" });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                return _Response;
            }

        }
        //cash through withdrwal//

        public ResponseData saveCash(DbContext[] db)
        {
            ModelContext modelContext = (ModelContext)db[0];

            var customerId = modelContext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.DepositId).Select(x => x.CustId).SingleOrDefault();
            var MaxLimit = modelContext.PrivilagedSdDepositMsts.Where(x => x.CustId == customerId && x.StatusId != 0).Select(x => x.DepositAmt).Sum();
            var sdMasterData = modelContext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.DepositId && x.StatusId == 1).SingleOrDefault();

            //api to api call//

            var hashCodeCash = new CashLimitApi
            {
                Depositamount = Data.Amount == 0 ? 0 : Convert.ToDecimal(String.Format("{0:0.##}", Data.Amount)),
                custid = customerId,
                type = "C",
                DeviceID = _cache.DeviceId,
                Jwt = JwtToken
            };

            string HashStringIpPsd = JsonSerializer.Serialize<CashLimitApi>(hashCodeCash).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
           // string a = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

             string a = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));//--cast

            var requestCash = new
            {
                Type = "LimitChecking",
                Ver = 1.0,
              //  Hash = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                Hash = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                JwtToken = JwtToken,
                Data = new
                {
                    Data = new CashLimitApi
                    {
                        Depositamount = Data.Amount == 0 ? 0 : Convert.ToDecimal(String.Format("{0:0.##}", Data.Amount)),
                        custid = customerId,
                        type = "C",
                    }
                }
            };

            HandlerApi handler = new HandlerApi();
            var respone = handler.InvokeHttpClient<ResponseData>("CustomerLimitChecking", requestCash);
            var data5 = respone.data.ToString();
            dynamic userobj = JObject.Parse(data5);
            string response = userobj.status;
            if (response != "Success")
            {
                _Response.responseCode = 404;
                var Jsonstring1 = JsonSerializer.Serialize(new { status = response });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring1);
                return _Response;
            }


            var hashCodeYear = new YearlyChecking
            {
                //yearly checking

                DepositId = Data.DepositId,
                DepositAmount = Data.Amount,
                DeviceID = _cache.DeviceId,
                Jwt = JwtToken
            };

            string HashStringIpYear = JsonSerializer.Serialize<YearlyChecking>(hashCodeYear).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
            string b = ApiToApi.CreateSHA512(HashStringIpYear.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));//--cast
           // string b = ApiToApi.CreateMD5(HashStringIpYear.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

            var requestYear = new
            {
                Type = "OneYearCheck",
                Ver = 1.0,
              //  Hash = ApiToApi.CreateMD5(HashStringIpYear.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                Hash = ApiToApi.CreateSHA512(HashStringIpYear.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                JwtToken = JwtToken,
                Data = new
                {
                    Data = new YearlyChecking
                    {
                        DepositId = Data.DepositId,
                        DepositAmount = Data.Amount,
                    }
                }
            };
            HandlerApi handler1 = new HandlerApi();
            var respone1 = handler.InvokeHttpClient<ResponseData>("OneYearChecking", requestYear);
            var data4 = respone1.data.ToString();
            dynamic userobj1 = JObject.Parse(data4);
            dynamic response1 = userobj1.status;

            if (response1 != "Success")
            {
                _Response.responseCode = 404;
                var Jsonstring2 = JsonSerializer.Serialize(new { status = response1 });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                return _Response;
            }


            if (sdMasterData == null)
            {
                //checking its null

                _Response.responseCode = 404;
                var Jsonstring = JsonSerializer.Serialize(new { status = "There is no account" });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;
            }

            sdMasterData.StatusId = 10;
            modelContext.SaveChanges();

            using (var begintransaction = modelContext.Database.BeginTransaction(System.Data.IsolationLevel.Serializable))
            {
                begintransaction.CreateSavepoint("transaction");
                try
                {
                    var transId = (int)dep.getSequence(modelContext, Data.FirmId, (short)_cache.BranchId, Data.ModuleId, 6);
                    if (Data.StartDate == ModelContext.getDate().Date.ToString("yyyy-MM-dd") && // today transaction
                         Data.EndDate == ModelContext.getDate().Date.ToString("yyyy-MM-dd") && Data.NoOfOccurence == 1 && Data.UserType == 0)

                    {
                        if (sdMasterData != null)
                        {
                            if (DateFunctions.ValidateAmount(modelContext, Data.Amount, Data.DepositId, "D") == false)
                            {
                                if (sdMasterData.DepositAmt - Data.Amount > 2)
                                {
                                    var withdrawData = new PrivilagedSdDepositTran
                                    {
                                        FirmId = Data.FirmId,
                                        BranchId = (short)_cache.BranchId,
                                        DepositId = Data.DepositId,
                                        TransId = transId,
                                        UserId = Convert.ToInt32(_cache.UserId),
                                        TransNo = 0,
                                        TraDt = ModelContext.getDate(),
                                        Descr = "BY CASH-PSD WITHDRAWAL" + " - " + _cache.BranchId + " - " + Data.DepositId,

                                        Amount = Data.Amount,
                                        Type = "D",
                                        AccountNo = 40557,
                                        ContraNo = 33000,
                                        ValueDt = ModelContext.getDate().Date,
                                        VouchId = 0,
                                    };
                                    modelContext.PrivilagedSdDepositTrans.Add(withdrawData);

                                    sdMasterData.DepositAmt = sdMasterData.DepositAmt - Data.Amount;


                                    sdMasterData.StatusId = 1;
                                    sdMasterData.TransactionDate = ModelContext.getDate();
                                    



                                    var hashCode1 = new CustomerNeftDetailsApi
                                    {

                                        CustID = sdMasterData.CustId,
                                        DeviceID = _cache.DeviceId,
                                        Jwt = JwtToken
                                    };

                                    string HashStringIpPSD = JsonSerializer.Serialize<CustomerNeftDetailsApi>(hashCode1).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                                   // string A = ApiToApi.CreateMD5(HashStringIpPSD.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

                                    string A = ApiToApi.CreateSHA512(HashStringIpPSD.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));
                                    //   Console.WriteLine(HashStringIpPSD);

                                    var Getphone = new
                                    {
                                        Type = "CNftDetailsRequest",
                                        Ver = 1.0,
                                       // Hash = ApiToApi.CreateMD5(HashStringIpPSD.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                                        Hash = ApiToApi.CreateSHA512(HashStringIpPSD.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                                        JwtToken = JwtToken,
                                        Data = new
                                        {
                                            Data = new CustomerNeftDetailsApi
                                            {
                                                CustID = sdMasterData.CustId,
                                                DeviceID = _cache.DeviceId,
                                                Jwt = JwtToken

                                            }
                                        }
                                    };

                                    var responseValue1 = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["NeftCustomerDetails"], JsonSerializer.Serialize<dynamic>(Getphone));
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

                                        sms.SendSms("Withdrawal", Data.FirmId, Data.BranchId, Data.DepositId, 54, sdMasterData.CustId, "MABENN", PhoneNumber, String.Format("Dear Member, INR {0} is debited from your MABEN Nidhi {1} A/c {2} on {3}. Aval Bal is INR {4} - MABEN NIDHI LTD.", Data.Amount, "PSD", Data.DepositId, DateTime.Now, sdMasterData.DepositAmt));
                                    }



                                    string _clientID = Guid.NewGuid().ToString();

                                    SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));
                                    SubledgerRequest _subLedgerRequest = new SubledgerRequest();

                                    _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                                    _subLedgerRequest.Header.MessageId = dep.MessageId(modelContext); //unique number generator//MessageId;
                                    _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                                    _subLedgerRequest.Header.Subject = "Withdrawal"; //Subject;
                                    _subLedgerRequest.DocumentDetail.FirmId = Data.FirmId; //FirmId;
                                    _subLedgerRequest.DocumentDetail.BranchId = (short)_cache.BranchId;
                                    _subLedgerRequest.DocumentDetail.ModuleId = Data.ModuleId;
                                    _subLedgerRequest.DocumentDetail.DocumentId = Data.DepositId;
                                    _subLedgerRequest.DocumentDetail.CustomerId = sdMasterData.CustId;
                                    _subLedgerRequest.DocumentDetail.CustomerName = sdMasterData.CustName;
                                    _subLedgerRequest.DocumentDetail.UserId = _cache.UserId;

                                    _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                                    _subLedgerRequest.AccountingVoucher.Narration = "BEING - " + withdrawData.Descr;

                                    if (_cache.BranchId == sdMasterData.BranchId)
                                    {
                                        var accountEntry1 = new AccountingEntry
                                        {
                                            ModuleId = 54, //(short)cacheDetails.ModuleId,
                                            AccountNo = 40557,//33000
                                            Type = EntryTypes.D,
                                            SubAccountNo = 0,
                                            Amount = withdrawData.Amount,
                                            TransactionMode = TransactionModes.CS,
                                            Description = withdrawData.Descr,
                                            ContraNo = 33000,//40500
                                            SegmentId = 1,
                                            BranchId = Data.BranchId,
                                            ReferenceId = withdrawData.DepositId,
                                        };

                                        var accountEntry2 = new AccountingEntry
                                        {
                                            ModuleId = 1,//(short)cacheDetails.ModuleId,
                                            AccountNo = 33000,//33000
                                            Type = EntryTypes.C,
                                            SubAccountNo = 0,
                                            Amount = withdrawData.Amount,
                                            TransactionMode = TransactionModes.CS,
                                            Description = withdrawData.Descr,
                                            ContraNo = 40557,
                                            SegmentId = 1,
                                            BranchId = Data.BranchId,
                                            ReferenceId = withdrawData.DepositId,

                                        };

                                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                                    }

                                    else
                                    {
                                        var accountEntry3 = new AccountingEntry
                                        {
                                            ModuleId = 54, //(short)cacheDetails.ModuleId,
                                            AccountNo = 40557,//33000
                                            Type = EntryTypes.D,
                                            SubAccountNo = 0,
                                            Amount = withdrawData.Amount,
                                            TransactionMode = TransactionModes.CS,
                                            Description = withdrawData.Descr,
                                            ContraNo = 31003,//40500
                                            SegmentId = 1,
                                            BranchId = (short)sdMasterData.BranchId,
                                            ReferenceId = withdrawData.DepositId,
                                        };
                                        var accountEntry4 = new AccountingEntry
                                        {
                                            ModuleId = 1,//(short)cacheDetails.ModuleId,
                                            AccountNo = 31003,//33000
                                            Type = EntryTypes.C,
                                            SubAccountNo = 0,
                                            Amount = withdrawData.Amount,
                                            TransactionMode = TransactionModes.CS,
                                            Description = withdrawData.Descr,
                                            ContraNo = 40557,
                                            SegmentId = 1,
                                            BranchId = (short)sdMasterData.BranchId,
                                            ReferenceId = withdrawData.DepositId,

                                        };

                                        var accountEntry5 = new AccountingEntry
                                        {
                                            ModuleId = 1,// (short)cacheDetails.ModuleId,
                                            AccountNo = 31003,//33000
                                            Type = EntryTypes.D,
                                            SubAccountNo = 0,
                                            Amount = withdrawData.Amount,
                                            TransactionMode = TransactionModes.CS,
                                            Description = withdrawData.Descr,
                                            ContraNo = 33000,//40500
                                            SegmentId = 1,
                                            //branchid must insert
                                            BranchId = Data.BranchId,
                                            ReferenceId = withdrawData.DepositId,

                                        };

                                        var accountEntry6 = new AccountingEntry
                                        {
                                            ModuleId = 1, // (short)cacheDetails.ModuleId,
                                            AccountNo = 33000,//33000
                                            Type = EntryTypes.C,
                                            SubAccountNo = 0,
                                            Amount = withdrawData.Amount,
                                            TransactionMode = TransactionModes.CS,
                                            Description = withdrawData.Descr,
                                            ContraNo = 31003,//40500
                                            SegmentId = 1,
                                            BranchId = Data.BranchId,
                                            ReferenceId = withdrawData.DepositId,
                                        };

                                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);
                                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);
                                    }

                                    _subLedgerRequest.AccountingVoucher.Amount = withdrawData.Amount;
                                    _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                                    _subLedgerRequest.AccountingVoucher.ReferenceNo = transId;
                                    _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                                    _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CASH;
                                    //_subLedgerRequest.AccountingVoucher.
                                    string transactionMessage = _subLedgerRequest.ToString();

                                    var today = ModelContext.getDate();
                                  //  Console.WriteLine("Date and Time Today : " + today);

                                    var NewBlock = modelContext.PsdDuplicateChecks.Where(x => x.DepositId == Data.DepositId && x.CustId == Data.Customerid &&
                                                   x.DepositAmont == Data.Amount && x.Type == "D" && x.TraDt >= today.AddMinutes(-2)).ToList();

                                    if (NewBlock.Count() > 1)
                                    {
                                        _Response.responseCode = 404;
                                        sdMasterData.StatusId = 1;
                                        modelContext.SaveChanges();
                                        begintransaction.Commit();
                                        var JsonString = JsonSerializer.Serialize(new { status = "Duplicate detected.Please avoid repeating the same entry within 2 minutes." });
                                        _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                                        return _Response;
                                    }


                                    modelContext.SaveChanges();
                                    begintransaction.Commit();
                                    _subLedgerClient.PostMessage(transactionMessage);
                                    _Response.responseCode = 200;
                                    var Jsonstring = JsonSerializer.Serialize(new { status = "Success", type = "cash", transId = withdrawData.TransId });
                                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                                    return _Response;

                                }

                                else
                                {
                                    _Response.responseCode = 404;
                                    sdMasterData.StatusId = 1;
                                    modelContext.SaveChanges();
                                    begintransaction.Commit();
                                    var Jsonstring = JsonSerializer.Serialize(new { status = "This amount is less than of zero" });
                                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                                    return _Response;
                                }
                            }

                            else
                            {
                                _Response.responseCode = 404;
                                sdMasterData.StatusId = 1;
                                modelContext.SaveChanges();
                                begintransaction.Commit();
                                var Jsonstring = JsonSerializer.Serialize(new { status = "This amount is reached" });
                                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                                return _Response;
                            }
                        }
                        else
                        {
                            _Response.responseCode = 404;
                            sdMasterData.StatusId = 1;
                            modelContext.SaveChanges();
                            begintransaction.Commit();
                            var Jsonstring = JsonSerializer.Serialize(new { status = "There is no account" });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                            return _Response;
                        }
                    }

                    else
                    {
                        _Response.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(new { status = "This method is not applicable" });
                        sdMasterData.StatusId = 1;
                        modelContext.SaveChanges();
                        begintransaction.Commit();
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;
                    }

                }

                catch (Exception ex)
                {

                    //Exception//

                    _Response.responseCode = 400;
                    modelContext.ChangeTracker.Clear();
                    var data2 = modelContext.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == Data.DepositId);
                    
                    data2.StatusId = 1;
                    modelContext.SaveChanges();
                    begintransaction.Commit();
                    var Jsonstring = JsonSerializer.Serialize(new { status = "something went wrong" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }

            }

        }

        public ResponseData SaveBank(DbContext[] db)
        {
            //Bank through withdrawal//


            ModelContext modelContext = (ModelContext)db[0];
            var sdMasterData = modelContext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.DepositId && x.StatusId == 1).SingleOrDefault();
            //Account checking of psd//

            if (sdMasterData == null)
            {
                //checking null


                _Response.responseCode = 404;
                var Jsonstring = JsonSerializer.Serialize(new { status = "There is no account" });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;

            }
            sdMasterData.StatusId = 10;
            modelContext.SaveChanges();

            using (var begintransaction = modelContext.Database.BeginTransaction(System.Data.IsolationLevel.Serializable))
            {
                begintransaction.CreateSavepoint("transaction");

                try
                {
                    //transaction begin

                    var bankCommission = modelContext.GeneralParameters.Where(x => x.ModuleId == 54 && x.ParmtrId == 30).FirstOrDefault();
                    if (bankCommission.ParmtrValue == null)
                        bankCommission.ParmtrValue = 0.ToString();

                    var uniqueKey = TokenManager.TokenManagement.Extract(JwtToken);
                    decimal bankCharges = Convert.ToDecimal( bankCommission.ParmtrValue);
                    var cacheDetails = JsonSerializer.Deserialize<CacheData>(RedisRun.Get(uniqueKey, null));
                    var transId = (int)dep.getSequence(modelContext, Data.FirmId, (short)cacheDetails.BranchId, Data.ModuleId, 6);


                    if (Data.StartDate == ModelContext.getDate().Date.ToString("yyyy-MM-dd") &&   //bank
                        Data.EndDate == ModelContext.getDate().Date.ToString("yyyy-MM-dd") && Data.NoOfOccurence == 1)
                    {
                        var transNo = 0;

                        if (sdMasterData.DepositAmt - (Data.Amount + bankCharges) < 2)
                        {
                          //  Console.WriteLine("This Amount is exeeded");
                            sdMasterData.StatusId = 1;
                            modelContext.SaveChanges();
                            begintransaction.Commit();
                            _Response.responseCode = 404;
                            var Jsonstring = JsonSerializer.Serialize(new { status = "This amount is exeeded " });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                            return _Response;
                        }

                        if (sdMasterData.DepositAmt - Data.Amount > 2)
                        {
                            //insertion to PrivilagedSdDepositTran
                            var withdrawData = new PrivilagedSdDepositTran
                            {
                                FirmId = Data.FirmId,
                                BranchId = (short)cacheDetails.BranchId,
                                DepositId = Data.DepositId,
                                TransId = transId,
                                TransNo = transNo,
                                TraDt = ModelContext.getDate(),
                                Descr = "ONLINE PSD WITHDRAWAL  - " + Data.DepositId,
                                Amount = Data.Amount,
                                Type = "D",
                                AccountNo = 40557,
                                ContraNo = 40602,
                                ValueDt = ModelContext.getDate(),
                                VouchId = 0,
                                UserId = Convert.ToInt32(_cache.UserId),
                            };

                            var Commission = new PrivilagedSdDepositTran
                            {
                                FirmId = Data.FirmId,
                                BranchId = Data.BranchId,
                                DepositId = Data.DepositId,
                                TransId = transId,
                                TransNo = transNo,
                                TraDt = ModelContext.getDate(),
                                Descr = "ONLINE PSD WITHDRAWAL CHARGE - " + Data.DepositId,
                                Amount = bankCharges,
                                Type = "D",
                                AccountNo = 40557,
                                ContraNo = 40602,
                                ValueDt = ModelContext.getDate().Date,
                                VouchId = 0,
                                UserId = Convert.ToInt32(_cache.UserId),
                            };

                            modelContext.PrivilagedSdDepositTrans.Add(withdrawData);
                            modelContext.PrivilagedSdDepositTrans.Add(Commission);

                            sdMasterData.DepositAmt = sdMasterData.DepositAmt - (Data.Amount + bankCharges);
                            sdMasterData.TransactionDate = ModelContext.getDate();
                            sdMasterData.StatusId = 1;

                            var today = ModelContext.getDate();

                            var NewBlock = modelContext.PsdDuplicateChecks.Where(x => x.DepositId == Data.DepositId && x.CustId == Data.Customerid &&
                                           x.DepositAmont == Data.Amount && x.Type == "D" && x.TraDt >= today.AddMinutes(-2)).ToList();

                            if (NewBlock.Count() > 1)
                            {
                                _Response.responseCode = 404;
                                sdMasterData.StatusId = 1;
                                modelContext.SaveChanges();
                                begintransaction.Commit();
                                var JsonString = JsonSerializer.Serialize(new { status = "Duplicate detected.Please avoid repeating the same entry within 2 minutes." });
                                _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                                return _Response;
                            }


                            modelContext.SaveChanges();
                            begintransaction.Commit();


                          

                            var hashCodeCash2 = new CustomerNeftDetailsApi
                            {

                                CustID = sdMasterData.CustId,
                                DeviceID = _cache.DeviceId,
                                Jwt = JwtToken
                            };

                            string HashStringipPsd = JsonSerializer.Serialize<CustomerNeftDetailsApi>(hashCodeCash2).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                            //string a = ApiToApi.CreateMD5(HashStringipPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

                            string a = ApiToApi.CreateSHA512(HashStringipPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));//-----cast
                            //  Console.WriteLine(HashStringipPsd);

                            var requestCASH = new
                            {
                                Type = "CNftDetailsRequest",
                                Ver = 1.0,
                               // Hash = ApiToApi.CreateMD5(HashStringipPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                                Hash = ApiToApi.CreateSHA512(HashStringipPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                                JwtToken = JwtToken,
                                Data = new
                                {
                                    Data = new CustomerNeftDetailsApi
                                    {
                                        CustID = sdMasterData.CustId,
                                        DeviceID = _cache.DeviceId,
                                        Jwt = JwtToken

                                    }
                                }
                            };

                            var responseValues = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["NeftCustomerDetails"], JsonSerializer.Serialize<dynamic>(requestCASH));
                            var responseJSON = JsonSerializer.Deserialize<ResponseData>(responseValues);
                            var datas = responseJSON.data.GetRawText();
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
                                    //Exception//

                                    PhoneNumber = "1111111111";
                                }

                            }

                            if (PhoneNumber != "1111111111")
                            {
                                //send sms through specified phonenno//

                                sms.SendSms("Withdrawal", Data.FirmId, Data.BranchId, Data.DepositId, 54, sdMasterData.CustId, "MABENN", PhoneNumber, String.Format("Dear Member, INR {0} is debited from your MABEN Nidhi {1} A/c {2} on {3}. Aval Bal is INR {4} - MABEN NIDHI LTD.", Data.Amount, "PSD", Data.DepositId, DateFunctions.sysdatewithtime(modelContext), sdMasterData.DepositAmt));
                            }


                            string _clientID = Guid.NewGuid().ToString();
                            SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));
                            SubledgerRequest _subLedgerRequest = new SubledgerRequest();

                            _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                            _subLedgerRequest.Header.MessageId = dep.MessageId(modelContext); //unique number generator//MessageId;
                            _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                            _subLedgerRequest.Header.Subject = "Withdrawal"; //Subject;
                            _subLedgerRequest.DocumentDetail.FirmId = Data.FirmId; //FirmId;
                            _subLedgerRequest.DocumentDetail.BranchId = (short)cacheDetails.BranchId;
                            _subLedgerRequest.DocumentDetail.ModuleId = Data.ModuleId;
                            _subLedgerRequest.DocumentDetail.DocumentId = Data.DepositId;
                            _subLedgerRequest.DocumentDetail.CustomerId = sdMasterData.CustId;
                            _subLedgerRequest.DocumentDetail.CustomerName = sdMasterData.CustName;
                            _subLedgerRequest.DocumentDetail.UserId = cacheDetails.UserType.ToLower() == "customer" ? "online" : cacheDetails.UserId;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.ModuleId = (short)Data.ModuleId;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.AccountNo = Data.AccountNumber;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.IFSC = Data.Ifsc;
                            _subLedgerRequest.AccountingVoucher.TransferDetail.Type = OutwardTransferTypes.Bank;
                            _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                            _subLedgerRequest.AccountingVoucher.Narration = "BEING - " + withdrawData.Descr;

                            //accounts entry//

                            var accountEntry1 = new AccountingEntry
                            {
                                ModuleId = 54,//(short)cacheDetails.ModuleId,
                                AccountNo = 40557,
                                SubAccountNo = 0,
                                Type = EntryTypes.D,
                                Amount = withdrawData.Amount,
                                TransactionMode = TransactionModes.TR,
                                Description = withdrawData.Descr,
                                ContraNo = 31003,
                                SegmentId = 1,
                                BranchId = (short)sdMasterData.BranchId,
                                ReferenceId = withdrawData.DepositId,
                            };

                            var accountEntry2 = new AccountingEntry
                            {
                                ModuleId = 1,// (short)cacheDetails.ModuleId,
                                AccountNo = 31003,
                                SubAccountNo = 0,
                                Type = EntryTypes.C,
                                Amount = withdrawData.Amount,
                                TransactionMode = TransactionModes.TR,
                                Description = withdrawData.Descr,
                                ContraNo = 40557,
                                SegmentId = 1,
                                BranchId = (short)sdMasterData.BranchId,
                                ReferenceId = withdrawData.DepositId,
                            };

                            var accountEntry3 = new AccountingEntry
                            {
                                ModuleId = 54,// (short)cacheDetails.ModuleId,
                                AccountNo = 40557,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.D,
                                Amount =Convert.ToDecimal( bankCommission.ParmtrValue ),
                                TransactionMode = TransactionModes.TR,
                                Description = Commission.Descr,
                                ContraNo = 31003,//40500
                                SegmentId = 1,
                                //branchid must insert
                                BranchId = (short)sdMasterData.BranchId,
                                ReferenceId = withdrawData.DepositId,
                            };
                            var accountEntry4 = new AccountingEntry
                            {
                                ModuleId = 1, // (short)cacheDetails.ModuleId,
                                AccountNo = 31003,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.C,
                                Amount = Convert.ToDecimal(bankCommission.ParmtrValue),
                                TransactionMode = TransactionModes.TR,
                                Description = Commission.Descr,
                                ContraNo = 40557,
                                SegmentId = 1,
                                BranchId = (short)sdMasterData.BranchId,
                                ReferenceId = withdrawData.DepositId,
                            };
                            var accountEntry5 = new AccountingEntry
                            {
                                ModuleId = 1, // (short)cacheDetails.ModuleId,
                                AccountNo = 31003,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.D,
                                Amount = withdrawData.Amount,
                                TransactionMode = TransactionModes.TR,
                                Description = withdrawData.Descr,
                                ContraNo = 40602,
                                SegmentId = 1,
                                BranchId = 0,
                                ReferenceId = withdrawData.DepositId,
                            };
                            var accountEntry6 = new AccountingEntry
                            {
                                ModuleId = 1, // (short)cacheDetails.ModuleId,
                                AccountNo = 40602,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.C,
                                Amount = withdrawData.Amount,
                                TransactionMode = TransactionModes.TR,
                                Description = withdrawData.Descr,
                                ContraNo = 31003,
                                SegmentId = 1,
                                BranchId = 0,
                                ReferenceId = withdrawData.DepositId,
                            };
                            var accountEntry7 = new AccountingEntry
                            {
                                ModuleId = 1, // (short)cacheDetails.ModuleId,
                                AccountNo = 31003,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.D,
                                Amount = Convert.ToDecimal(bankCommission.ParmtrValue),
                                TransactionMode = TransactionModes.TR,
                                Description = Commission.Descr,
                                ContraNo = 40602,
                                SegmentId = 1,
                                BranchId = 0,
                                ReferenceId = withdrawData.DepositId,
                            };
                            var accountEntry8 = new AccountingEntry
                            {
                                ModuleId = 1, // (short)cacheDetails.ModuleId,
                                AccountNo = 40602,//33000
                                SubAccountNo = 0,
                                Type = EntryTypes.C,
                                Amount = Convert.ToDecimal(bankCommission.ParmtrValue),
                                TransactionMode = TransactionModes.TR,
                                Description = Commission.Descr,
                                ContraNo = 31003,
                                SegmentId = 1,
                                BranchId = 0,
                                ReferenceId = withdrawData.DepositId,
                            };
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);

                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry7);
                            _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry8);

                            _subLedgerRequest.AccountingVoucher.Amount = withdrawData.Amount;
                            _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                            _subLedgerRequest.AccountingVoucher.ReferenceNo = transId;
                            _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                            _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.Bank;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay

                            string transactionMessage = _subLedgerRequest.ToString();

                          //  Console.WriteLine(transactionMessage);

                            _subLedgerClient.PostMessage(transactionMessage);

                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = "Success", type = Data.TransactionMethod, transId = withdrawData.TransId });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                            return _Response;
                        }

                        else
                        {
                            //Minimum amount validation//
                            _Response.responseCode = 404;
                            sdMasterData.StatusId = 1;
                            modelContext.SaveChanges();
                            begintransaction.Commit();
                            var Jsonstring = JsonSerializer.Serialize(new { status = "This amount is smaller than the minimum amount" });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                            return _Response;
                        }

                    }

                    else
                    {
                        //correct format//

                        var message = new { status = "Please select correct date format" };
                        sdMasterData.StatusId = 1;
                        modelContext.SaveChanges();
                        begintransaction.Commit();
                        _Response.responseCode = 404;
                        var JsonString = JsonSerializer.Serialize(message);
                        _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                        return _Response;
                    }
                }
               

                catch (Exception ex)
                {
                    //exceptional case//
                    _Response.responseCode = 400;
                    modelContext.ChangeTracker.Clear();
                    var data4 = modelContext.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == Data.DepositId);
                    data4.StatusId = 1;
                    modelContext.SaveChanges();
                    begintransaction.Commit();
                    var Jsonstring = JsonSerializer.Serialize(new { status = "something went wrong" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }
            }
        }
       

        public ResponseData SaveCheque(DbContext[] db)
        {
            //Cheque through withdrawal

            ModelContext modelContext = (ModelContext)db[0];

            var sdMasterData = modelContext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.DepositId && x.StatusId == 1).SingleOrDefault();

            if (sdMasterData == null)
            {
                _Response.responseCode = 404;
                var Jsonstring = JsonSerializer.Serialize(new { status = "There is no account" });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;
            }
            sdMasterData.StatusId = 10;
            modelContext.SaveChanges();

            using (var begintransaction = modelContext.Database.BeginTransaction(System.Data.IsolationLevel.Serializable))

            {

                try
                {
                    //api logic stands here

                    var uniqueKey = TokenManager.TokenManagement.Extract(JwtToken);

                    var cacheDetails = JsonSerializer.Deserialize<CacheData>(RedisRun.Get(uniqueKey, null));
                    var transId = (int)dep.getSequence(modelContext, Data.FirmId, Data.BranchId, (byte)Data.ModuleId, 6);


                    string _clientID = Guid.NewGuid().ToString();
                    SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));
                    SubledgerRequest _subLedgerRequest = new SubledgerRequest();



                    if (DateTime.Parse(Data.StartDate) == ModelContext.getDate().Date &&  ////Today transaction
                    DateTime.Parse(Data.EndDate) == ModelContext.getDate().Date && Data.NoOfOccurence == 1 && Data.UserType == 0)


                    {
                        if (sdMasterData != null)
                        {
                            //minimum amount > 2 then insert to PrivilagedSdDepositTran
                            if (sdMasterData.DepositAmt - Data.Amount > 2)
                            {
                                var withdrawData = new PrivilagedSdDepositTran
                                {
                                    FirmId = Data.FirmId,
                                    BranchId = (short)cacheDetails.BranchId,
                                    UserId = Convert.ToInt32(_cache.UserId),
                                    DepositId = Data.DepositId,
                                    TransId = transId,
                                    TransNo = 0,
                                    TraDt = ModelContext.getDate(),
                                    //TraDt = DateFunctions.sysdatewithtime(modelContext),
                                    Descr = "BY CHQ " + "-" + cacheDetails.BranchId + "-" + Data.ChequNo + "-" + "PSD WITHDRAWAL" + " - " + Data.DepositId,

                                    Amount = Data.Amount,
                                    Type = "D",
                                    AccountNo = 40557,
                                    ContraNo = 32100,
                                    //ValueDt = DateFunctions.sysdatewithouttime(modelContext),
                                    ValueDt = ModelContext.getDate().Date,
                                    VouchId = 0,
                                };
                                modelContext.PrivilagedSdDepositTrans.Add(withdrawData);

                                sdMasterData.DepositAmt = sdMasterData.DepositAmt - Data.Amount;

                                //sdMasterData.TransactionDate = DateFunctions.sysdatewithtime(modelContext);
                                sdMasterData.TransactionDate = ModelContext.getDate();
                                sdMasterData.StatusId = 1;


                                var today = ModelContext.getDate();

                                var NewBlock = modelContext.PsdDuplicateChecks.Where(x => x.DepositId == Data.DepositId && x.CustId == Data.Customerid &&
                                               x.DepositAmont == Data.Amount && x.Type == "D" && x.TraDt >= today.AddMinutes(-2)).ToList();

                                if (NewBlock.Count() > 1)
                                {
                                    _Response.responseCode = 404;
                                    sdMasterData.StatusId = 1;
                                    modelContext.SaveChanges();
                                    begintransaction.Commit();
                                    var JsonString = JsonSerializer.Serialize(new { status = "Duplicate detected.Please avoid repeating the same entry within 2 minutes." });
                                    _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                                    return _Response;
                                }

                                modelContext.SaveChanges();
                                begintransaction.Commit();
                                Message sms = new Message();

                                //api to api call

                                var hashCodeC = new CustomerNeftDetailsApi
                                {

                                    CustID = sdMasterData.CustId,
                                    DeviceID = _cache.DeviceId,
                                    Jwt = JwtToken
                                };

                                string HashStringIPPsd = JsonSerializer.Serialize<CustomerNeftDetailsApi>(hashCodeC).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                                //string a = ApiToApi.CreateMD5(HashStringIPPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));

                                string a = ApiToApi.CreateSHA512(HashStringIPPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", ""));//--cast

                                var request = new
                                {
                                    Type = "CNftDetailsRequest",
                                    Ver = 1.0,
                                  //  Hash = ApiToApi.CreateMD5(HashStringIPPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                                    Hash = ApiToApi.CreateSHA512(HashStringIPPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                                    JwtToken = JwtToken,
                                    Data = new
                                    {
                                        Data = new CustomerNeftDetailsApi
                                        {
                                            CustID = sdMasterData.CustId,
                                            DeviceID = _cache.DeviceId,
                                            Jwt = JwtToken

                                        }
                                    }
                                };

                                var responseVALUE = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["NeftCustomerDetails"], JsonSerializer.Serialize<dynamic>(request));
                                var responseJson0 = JsonSerializer.Deserialize<ResponseData>(responseVALUE);
                                var data0 = responseJson0.data.GetRawText();
                                Root root = JsonSerializer.Deserialize<Root>(data0);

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
                                        //exceptional case //
                                        PhoneNumber = "1111111111";
                                    }

                                }

                                if (PhoneNumber != "1111111111")
                                {
                                    //send to exact customer


                                    sms.SendSms("Withdrawal", Data.FirmId, Data.BranchId, Data.DepositId, 54, sdMasterData.CustId, "MABENN", PhoneNumber, String.Format("Dear Member, INR {0} is debited from your MABEN Nidhi PSD A/c {1}  on {2}. Aval Bal is INR {3} - MABEN NIDHI LTD.", Data.Amount, Data.DepositId, DateTime.Now, sdMasterData.DepositAmt));
                                }



                                _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                                _subLedgerRequest.Header.MessageId = dep.MessageId(modelContext); //unique number generator//MessageId;
                                _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                                _subLedgerRequest.Header.Subject = "Cheque submit"; //Subject;
                                _subLedgerRequest.DocumentDetail.FirmId = Data.FirmId; //FirmId;
                                _subLedgerRequest.DocumentDetail.BranchId = (short)cacheDetails.BranchId;
                                _subLedgerRequest.DocumentDetail.ModuleId = 54;
                                _subLedgerRequest.DocumentDetail.DocumentId = Data.DepositId;
                                _subLedgerRequest.DocumentDetail.CustomerId = sdMasterData.CustId;
                                _subLedgerRequest.DocumentDetail.CustomerName = Data.CustomerName;
                                _subLedgerRequest.DocumentDetail.UserId = cacheDetails.UserId;
                                _subLedgerRequest.AccountingVoucher.ChequeDetail.ChequeDate = DateTime.Parse(Data.RealizationDate).Date;// Data.RealizationDate;//ChequeDate;
                                _subLedgerRequest.AccountingVoucher.ChequeDetail.ChequeNo = Data.ChequNo;
                                _subLedgerRequest.AccountingVoucher.ChequeDetail.BankBranchID = (int)Data.BranchBankid;
                                _subLedgerRequest.AccountingVoucher.ChequeDetail.BranchBank = (int)Data.SubsidiaryBankAccountno;
                                _subLedgerRequest.AccountingVoucher.ChequeDetail.CustomerBank = Data.CustomerBank;
                                _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                                _subLedgerRequest.AccountingVoucher.Narration = "BEING CHQ PSD WITHDRAWAL" + "-" + Data.ChequNo + "-" + "for" + "-" + Data.DepositId + "-" + "Amount is " + " " + Data.Amount;
                                if (sdMasterData.BranchId == Data.BranchBankid)
                                {
                                    //accounts entry//

                                    var accountEntry1 = new AccountingEntry
                                    {
                                        ModuleId = 54, //(short)cacheDetails.ModuleId,
                                        AccountNo = 40557,
                                        SubAccountNo = 0,
                                        Type = EntryTypes.D,
                                        Amount = Data.Amount,
                                        TransactionMode = TransactionModes.CH,
                                        Description = "BY CHQ " + "-" + cacheDetails.BranchId + "-" + Data.ChequNo + "-" + "PSD WITHDRAWAL" + " - " + Data.DepositId,
                                        ContraNo = 32100,//40500
                                        SegmentId = 1,
                                        BranchId = (short)Data.BranchBankid,//(short)cacheDetails.BranchId,
                                        ReferenceId = Data.DepositId,

                                    };
                                    var accountEntry2 = new AccountingEntry
                                    {
                                        ModuleId = 1,//(short)cacheDetails.ModuleId,
                                        AccountNo = 32100,
                                        SubAccountNo = (int)Data.SubsidiaryBankAccountno,
                                        Type = EntryTypes.C,
                                        Amount = Data.Amount,
                                        TransactionMode = TransactionModes.CH,
                                        Description = "CHQ PSD WITHDRAWAL-" + cacheDetails.BranchId + "," + Data.DepositId.Substring(8, 8) + "-" + ((Data.CustomerName.Length > 10) ? Data.CustomerName.Substring(0, 10) : Data.CustomerName) + ",CHQNO-" + Data.ChequNo,
                                        ContraNo = 40557,//40500
                                        SegmentId = 1,
                                        BranchId = (short)Data.BranchBankid,//(short)cacheDetails.BranchId,
                                        ReferenceId = Data.DepositId,
                                    };

                                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                                    _subLedgerRequest.AccountingVoucher.Amount = Data.Amount;
                                    _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                                    _subLedgerRequest.AccountingVoucher.ReferenceNo = transId;
                                    _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;
                                    _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CHEQUE;



                                }
                                else
                                {
                                    // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay

                                    var accountEntry3 = new AccountingEntry
                                    {
                                        ModuleId = 1, //(short)cacheDetails.ModuleId,
                                        AccountNo = 32100,
                                        SubAccountNo = (int)Data.SubsidiaryBankAccountno,
                                        Type = EntryTypes.C,
                                        Amount = Data.Amount,
                                        TransactionMode = TransactionModes.CH,
                                        Description = "CHQ PSD WITHDRAWAL-" + cacheDetails.BranchId + "," + Data.DepositId.Substring(8, 8) + "-" + ((Data.CustomerName.Length > 10) ? Data.CustomerName.Substring(0, 10) : Data.CustomerName) + ",CHQNO-" + Data.ChequNo,
                                        ContraNo = 31003,//40500
                                        SegmentId = 1,
                                        BranchId = (short)Data.BranchBankid,//(short)cacheDetails.BranchId,
                                        ReferenceId = Data.DepositId,

                                    };
                                    var accountEntry4 = new AccountingEntry
                                    {
                                        ModuleId = 1,//(short)cacheDetails.ModuleId,
                                        AccountNo = 31003,
                                        SubAccountNo = 0,
                                        Type = EntryTypes.D,
                                        Amount = Data.Amount,
                                        TransactionMode = TransactionModes.CH,
                                        Description = "BY CHQ " + "-" + cacheDetails.BranchId + "-" + Data.ChequNo + "-" + "PSD WITHDRAWAL" + " - " + Data.DepositId,
                                        ContraNo = 32100,//40500
                                        SegmentId = 1,
                                        BranchId = (short)Data.BranchBankid,//(short)cacheDetails.BranchId,
                                        ReferenceId = Data.DepositId,
                                    };
                                    var accountEntry5 = new AccountingEntry
                                    {
                                        ModuleId = 54, //(short)cacheDetails.ModuleId,
                                        AccountNo = 40557,
                                        SubAccountNo = 0,
                                        Type = EntryTypes.D,
                                        Amount = Data.Amount,
                                        TransactionMode = TransactionModes.CH,
                                        Description = "BY CHQ " + "-" + cacheDetails.BranchId + "-" + Data.ChequNo + "-" + "PSD WITHDRAWAL" + " - " + Data.DepositId,
                                        ContraNo = 31003,//40500
                                        SegmentId = 1,
                                        //correction after discussion on 02-MAY-2023
                                        BranchId = (short)sdMasterData.BranchId,//(short)cacheDetails.BranchId,
                                        ReferenceId = Data.DepositId,

                                    };
                                    var accountEntry6 = new AccountingEntry
                                    {
                                        ModuleId = 1,//(short)cacheDetails.ModuleId,
                                        AccountNo = 31003,
                                        SubAccountNo = 0,
                                        Type = EntryTypes.C,
                                        Amount = Data.Amount,
                                        TransactionMode = TransactionModes.CH,
                                        Description = "BY CHQ " + "-" + cacheDetails.BranchId + "-" + Data.ChequNo + "-" + "PSD WITHDRAWAL" + " - " + Data.DepositId,
                                        ContraNo = 40557,
                                        SegmentId = 1,
                                        //correction after discussion on 02-MAY-2023
                                        BranchId = (short)sdMasterData.BranchId,//(short)cacheDetails.BranchId,
                                        ReferenceId = Data.DepositId,
                                    };
                                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);
                                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);



                                    _subLedgerRequest.AccountingVoucher.Amount = Data.Amount;
                                    _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                                    _subLedgerRequest.AccountingVoucher.ReferenceNo = transId;
                                    _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;
                                    _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CHEQUE;
                                }                                                                                  //_subLedgerRequest.AccountingVoucher.TransferDetail.ModuleId = TransferDetailModuleId;
                                                                                                                   //_subLedgerRequest.AccountingVoucher.TransferDetail.IFSC = TransferDetailIfsc;
                                                                                                                   //_subLedgerRequest.AccountingVoucher.TransferDetail.AccountNo = TransferDetailAccountNo;
                                                                                                                   //_subLedgerRequest.AccountingVoucher.TransferDetail.Type = 0;//own account ,bank
                                                                                                                   //_subLedgerRequest.AccountingVoucher.
                                string transactionMessage = _subLedgerRequest.ToString();



                                _subLedgerClient.PostMessage(transactionMessage);


                                modelContext.SaveChanges();



                                _Response.responseCode = 200;
                                var Jsonstring = JsonSerializer.Serialize(new { status = "Success", type = "Cheque", transId = transId });
                                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                                return _Response;



                            }
                            else
                            {
                                sdMasterData.StatusId = 1;
                                modelContext.SaveChanges();
                                begintransaction.Commit();
                                _Response.responseCode = 404;
                                var Jsonstring = JsonSerializer.Serialize(new { status = "This amount is exceeded" });
                                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                                return _Response;
                            }
                        }
                        else
                        {
                            sdMasterData.StatusId = 1;
                            modelContext.SaveChanges();
                            begintransaction.Commit();
                            _Response.responseCode = 404;
                            var Jsonstring = JsonSerializer.Serialize(new { status = "There is no account" });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                            return _Response;
                        }
                    }
                    else
                    {
                        //else condition

                        _Response.responseCode = 404;
                        sdMasterData.StatusId = 1;
                        modelContext.SaveChanges();
                        begintransaction.Commit();
                        var Jsonstring = JsonSerializer.Serialize(new { status = "This method is not applicable" });
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;
                    }
                }
               

                catch (Exception ex)
                {
                    //exceptional case//

                    modelContext.ChangeTracker.Clear();
                    var data4 = modelContext.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == Data.DepositId);
                    data4.StatusId = 1;
                    modelContext.SaveChanges();
                    begintransaction.Commit();


                    _Response.responseCode = 400;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "something went wrong" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }
            }
        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here
            ResponseData _Response = withdraw(db);
            return _Response;
        }
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here 
            Data.DeviceID = base._cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<withdrawalData>(Data);
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }

        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here

            List<Exception> FailedValidations = new List<Exception>();

            return FailedValidations;
        }
    }
}
