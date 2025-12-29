using PSDMODULE.PSDModel;

using System.Text.Json;
using TokenManager;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.Arm;
using PSDMODULE.PSDModelClass.DateFormat;
using MACOM.Contracts;
using MACOM.Integrations;
using MACOM.Contracts.Model;

namespace PSDMODULE.PSDModelClass.TDtoPSDInterestPayment
{
    public class TDtoPSDInterestPaymentApi : BaseApi
    {
        Random rnd = new Random();
        SecurityLogin hash = new SecurityLogin();

        private TDtoPSDInterestPaymentData _Settlement_data;


        public TDtoPSDInterestPaymentData Data { get => _Settlement_data; set => _Settlement_data = value; }



        public ResponseData Get(DbContext[] db)
        {
            //get responsedata class

            ModelContext modelContext = (ModelContext)db[0];
            var transactiontimelimit = modelContext.GeneralParameters.Where(x => x.ModuleId == _cache.ModuleId && x.ParmtrId == 211 && x.FirmId == _cache.FirmId).Select(x => x.ParmtrValue).SingleOrDefault();

            var lasttransaction = modelContext.PrivilagedSdDepositTrans.Where(x => x.DepositId == Data.psd_docid).Select(x => new { tradt = x.TraDt, amount = x.Amount, trantype = x.Type }).OrderByDescending(x => x.tradt).FirstOrDefault();
            var finaltranTime = Convert.ToDateTime(lasttransaction.tradt.Value.AddMinutes(Convert.ToDouble(transactiontimelimit)));
            var today = ModelContext.getDate();


            decimal cus_amt = 0;
            decimal tot_cus_amt = 0;

            foreach (var item in Data.Data)
            {
                //foreach functionality

                cus_amt = Data.Data.Where(x => x.docId == item.docId).Sum(x => x.amt);
                tot_cus_amt = tot_cus_amt + cus_amt;

            }
            decimal TotalWithdrawalAmt = tot_cus_amt;

            if (lasttransaction.amount == TotalWithdrawalAmt && today.TimeOfDay <= finaltranTime.TimeOfDay && today.Date == lasttransaction.tradt.Value.Date && lasttransaction.trantype == "C")
            {
                //two minute condition

                ResponseData _Response = new ResponseData();
                _Response.responseCode = 404;
                var JsonString = JsonSerializer.Serialize(new { status = string.Format("Transaction allow only after {0} minute", transactiontimelimit) });
                _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return _Response;
            }
            else
            {
                //else case

                return TDtoPSDDetail(db);
            }
        }


        private ResponseData TDtoPSDDetail(DbContext[] db)
        {
            //api of TDtoPSD
            try
            {

                //try catch block



                ModelContext psdcontext = (ModelContext)db[0];
                SequenceGenerator dep = new SequenceGenerator();
                SubledgerRequest _subLedgerRequest = new SubledgerRequest();

                int tdBranchId = int.Parse(Data.brid_td);
                int psdBranchId = int.Parse(Data.brid_psd);
                string psddocid = Data.psd_docid;

                string userid = Data.usrid;
                int tdinttranid = 0;

                string descrtopsd = "INT : TFR TO PSD " + psddocid + "";
                string narrattopsd = "BEING INTEREST PAYMENT : TFR TO PSD " + psddocid + "";


                decimal cus_amt = 0;
                decimal tot_cus_amt = 0;

                

                foreach (var item in Data.Data)
                {
                    //entry of loop

                    cus_amt = Data.Data.Where(x => x.docId == item.docId).Sum(x => x.amt);
                    tot_cus_amt = tot_cus_amt + cus_amt;

                }
                decimal TotalWithdrawalAmt = tot_cus_amt;

                var tranid = dep.getSequence(psdcontext, (byte)_cache.FirmId, (short)psdBranchId, 54, 6);

                tdinttranid = tranid;

                var customer = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.psd_docid).Select(x => new
                {
                    CustId = x.CustId,
                    CustName = x.CustName,
                }).SingleOrDefault();


                //******************************************************************************************************\\


                string _clientID = Guid.NewGuid().ToString();


                SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));

                _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                _subLedgerRequest.Header.MessageId = dep.MessageId(psdcontext);  //unique number generator//MessageId;
                _subLedgerRequest.Header.MessageDate = ModelContext.getDate().Date;                              //DateFunctions.sysdatewithouttime(psdcontext); //MessageDate;
                _subLedgerRequest.Header.Subject = "Deposit"; //Subject;
                _subLedgerRequest.DocumentDetail.FirmId = (short)_cache.FirmId; //FirmId;
                _subLedgerRequest.DocumentDetail.BranchId = (short)_cache.BranchId;
                _subLedgerRequest.DocumentDetail.ModuleId = 54;
                _subLedgerRequest.DocumentDetail.DocumentId = Data.psd_docid;
                _subLedgerRequest.DocumentDetail.CustomerId = customer.CustId;
                _subLedgerRequest.DocumentDetail.CustomerName = customer.CustName;
                _subLedgerRequest.DocumentDetail.UserId = _cache.UserId;
                
                _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                _subLedgerRequest.AccountingVoucher.Narration = "BEING-" + descrtopsd;

                if (Data.brid_td != Data.brid_psd)
                {


                    foreach (var item in Data.Data)
                    {

                        //entry of loop

                        var accountEntry1 = new AccountingEntry
                        {
                            ModuleId = 2,//(short)cacheDetails.ModuleId,
                            AccountNo = 40501,//33000
                            Type = EntryTypes.D,
                            Amount = item.amt,
                            TransactionMode = TransactionModes.TR,
                            Description = descrtopsd,
                            ContraNo = 31003,//40500
                            SegmentId = 0,
                            BranchId =(short) tdBranchId,
                            ReferenceId = item.docId,

                        };


                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);
                    }

                    var accountEntry2 = new AccountingEntry
                    {
                        ModuleId = 1,// (short)cacheDetails.ModuleId,
                        AccountNo = 31003,//33000
                        Type = EntryTypes.C,
                        Amount = TotalWithdrawalAmt,
                        TransactionMode = TransactionModes.TR,
                        Description = descrtopsd,
                        ContraNo = 40501,//40501
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = (short)tdBranchId,
                        ReferenceId = Data.td_docid,

                    };

                    var accountEntry3 = new     AccountingEntry
                    {
                        ModuleId = 1,// (short)cacheDetails.ModuleId,
                        AccountNo = 31003,//33000
                        Type = EntryTypes.D,
                        Amount = TotalWithdrawalAmt,
                        TransactionMode = TransactionModes.TR,
                        Description = descrtopsd,
                        ContraNo = 40557,//40500
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = (short)psdBranchId,
                        ReferenceId = psddocid,
                    };


                    var accountEntry4 = new AccountingEntry
                    {
                        ModuleId = 54, // (short)cacheDetails.ModuleId,
                        AccountNo = 40557,//33000
                        Type = EntryTypes.C,
                        Amount = TotalWithdrawalAmt,
                        TransactionMode = TransactionModes.TR,
                        Description = "INT :TFR FROM TD" + Data.td_docid + "",
                        ContraNo = 31003,//40500
                        SegmentId = 0,
                        BranchId = (short)psdBranchId,
                        ReferenceId = psddocid,
                    };

                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);
                    _subLedgerRequest.AccountingVoucher.Amount = TotalWithdrawalAmt;
                    _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                    _subLedgerRequest.AccountingVoucher.ReferenceNo = tranid;
                    _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                    _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.OwnAccount;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay
                                                                                                          //_subLedgerRequest.AccountingVoucher.TransferDetail.Type = 0;//own account ,bank
                    string transactionMessage = _subLedgerRequest.ToString();

                    _subLedgerClient.PostMessage(transactionMessage);
                    //insertion to psd tran

                    var InsertToPSDTran = new PrivilagedSdDepositTran
                    {
                        DepositId =Data.psd_docid,
                        TransNo = 0,
                        TraDt = ModelContext.getDate(),                                              //DateFormat.DateFunctions.sysdatewithouttime(psdcontext),
                        Amount = TotalWithdrawalAmt,
                        Descr = "INT :TFR FROM TD" + Data.td_docid + "",
                        Type = "C",
                        AccountNo = 40557,
                        ContraNo = 40501,
                        ValueDt = ModelContext.getDate().Date,                                           //DateFormat.DateFunctions.sysdatewithouttime(psdcontext),
                        VouchId = 0,
                        TransId = tranid,
                        FirmId = 2,
                        BranchId = (short)psdBranchId,


                    };

                    psdcontext.PrivilagedSdDepositTrans.Add(InsertToPSDTran);



                    var recordToUpdate = psdcontext.PrivilagedSdDepositMsts
                     .FirstOrDefault(a => a.DepositId == psddocid);

                    if (recordToUpdate != null)
                    {
                        recordToUpdate.DepositAmt += TotalWithdrawalAmt;
                        recordToUpdate.TransactionDate = ModelContext.getDate();                              // DateFunctions.sysdatewithtime(psdcontext);
                    }

                    psdcontext.SaveChanges();
                    ResponseData _response = new ResponseData();
                    _response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(tdinttranid);
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _response;
                }
                else
                {
                    foreach (var item in Data.Data)
                    {

                        //entry of loop
                        var accountEntry1 = new AccountingEntry
                        {
                            ModuleId = 2,//(short)cacheDetails.ModuleId,
                            AccountNo = 40501,//33000
                            Type = EntryTypes.D,
                            Amount = item.amt,
                            TransactionMode = TransactionModes.TR,
                            Description = descrtopsd,
                            ContraNo = 40557,//40500
                            SegmentId = 0,
                            BranchId = (short)tdBranchId,
                            ReferenceId = item.docId,

                        };

                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);


                    }



                    var accountEntry2 = new AccountingEntry
                    {
                        ModuleId = 54,//(short)cacheDetails.ModuleId,
                        AccountNo = 40557,//33000
                        Type = EntryTypes.C,
                        Amount = TotalWithdrawalAmt,
                        TransactionMode = TransactionModes.TR,
                        Description = descrtopsd,
                        ContraNo = 40501,//40500
                        SegmentId = 0,
                        BranchId = (short)psdBranchId,
                        ReferenceId = psddocid,

                    };


                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);


                    _subLedgerRequest.AccountingVoucher.Amount = TotalWithdrawalAmt;
                    _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                    _subLedgerRequest.AccountingVoucher.ReferenceNo = tranid;
                    _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                    _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.OwnAccount;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay
                                                                                                          //_subLedgerRequest.AccountingVoucher.TransferDetail.Type = 0;//own account ,bank
                  //  Console.WriteLine(_subLedgerRequest.ToString());                                                                              //_subLedgerRequest.AccountingVoucher.
                    string transactionMessage = _subLedgerRequest.ToString();

                    _subLedgerClient.PostMessage(transactionMessage);

                    //entry to PrivilagedSdDepositTran

                    var InsertToPSDTran = new PrivilagedSdDepositTran
                    {
                        DepositId = psddocid,
                        TransNo = 0,
                        TraDt = ModelContext.getDate(),                //DateFormat.DateFunctions.sysdatewithouttime(psdcontext),
                        Amount = TotalWithdrawalAmt,
                        Descr = "INT :TFR FROM TD" + Data.td_docid + "",
                        Type = "C",
                        AccountNo = 40557,
                        ContraNo = 40501,
                        ValueDt = ModelContext.getDate().Date,                                    //DateFormat.DateFunctions.sysdatewithouttime(psdcontext),
                        VouchId = 0,
                        TransId = tranid,
                        FirmId = 2,
                        BranchId = (short)psdBranchId,

                    };

                    psdcontext.PrivilagedSdDepositTrans.Add(InsertToPSDTran);

                    var recordToUpdate = psdcontext.PrivilagedSdDepositMsts
                     .FirstOrDefault(a => a.DepositId == psddocid);

                    if (recordToUpdate != null)
                    {
                        recordToUpdate.DepositAmt += TotalWithdrawalAmt;
                        recordToUpdate.TransactionDate = ModelContext.getDate();                    // DateFunctions.sysdatewithtime(psdcontext);
                    }

                    psdcontext.SaveChanges();
                    ResponseData _response = new ResponseData();
                    _response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(tdinttranid);
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _response;
                }



            }

            catch (Exception ex)
            {
                //exceptional case

                var message = new { status = "something went wrong" };
                ResponseData _response = new ResponseData();
                _response.responseCode = 404;
                var Jsonstring = JsonSerializer.Serialize(message);
                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _response;
            }
        }
        protected override bool ValidToken()
        {
            //validate  token using token management

            var id = TokenManagement.ValidateToken(JwtToken);
            bool TokenValid = _cache.UserId == TokenManager.TokenManagement.ValidateToken(JwtToken);
            return TokenValid;
        }
        public string Gettransid(ModelContext db, int brid)
        {
            //transid generation

            var tranid = db.TransidDetails
                   .Where(td => td.BranchId == brid && td.FirmId == 2)
                     .Select(td => td.VouchId)
                      .FirstOrDefault();
            var entitiesToUpdate = db.TransidDetails
                        .Where(td => td.BranchId == brid && td.FirmId == 2)
                        .ToList();
            foreach (var entity in entitiesToUpdate)
            {
                entity.VouchId += 1;
            }

            db.SaveChanges();

            return tranid.ToString();

        }
        public string GetVoucherid(ModelContext db, int brid)
        {
            // Assuming you expect a single result


            var queryResult = db.GeneralParameters
             .Where(gp => gp.ParmtrId == 1 && gp.ModuleId == 2 && gp.FirmId == 2)
             .Select(gp => gp.ParmtrValue)
                    .FirstOrDefault(); 

            // Check if queryResult is null and convert it to a number, otherwise, use 0 as the default value
            int parm_val = queryResult != null ? int.Parse(queryResult) : 0;
            return parm_val.ToString();

        }

        public string GetVoucheridtds(ModelContext db, int brid)
        {

            //vouchid generation

            var queryResult = db.GeneralParameters
             .Where(gp => gp.ParmtrId == 4 && gp.ModuleId == 2 && gp.FirmId == 2)
             .Select(gp => gp.ParmtrValue)
                    .FirstOrDefault(); 
            // Assuming you expect a single result

            // Check if queryResult is null and convert it to a number, otherwise, use 0 as the default value
            int parm_val = queryResult != null ? int.Parse(queryResult) : 0;
            return parm_val.ToString();

        }

        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // serialized block here        
            // Assign the JWT token to the Data object
            ResponseData Response = TDtoPSDDetail(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // validate success method here        
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data
            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<TDtoPSDInterestPaymentData>(Data);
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

