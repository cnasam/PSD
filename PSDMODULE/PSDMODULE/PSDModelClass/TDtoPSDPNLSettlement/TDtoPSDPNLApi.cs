using iText.Layout;
using MACOM.Contracts;
using MACOM.Contracts.Model;
using MACOM.Integrations;
using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.DateFormat;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.TDtoPSDPNLSettlement
{
    public class TDtoPSDPNLApi : BaseApi
    {
        private TDtoPSDPNLData _data;
        public TDtoPSDPNLData Data { get => _data; set => _data = value; }


        public ResponseData Get(DbContext[] db)
        {
            //get of response data

            ModelContext modelContext = (ModelContext)db[0];
            var transactiontimelimit = modelContext.GeneralParameters.Where(x => x.ModuleId == _cache.ModuleId && x.ParmtrId == 211 && x.FirmId == _cache.FirmId).Select(x => x.ParmtrValue).SingleOrDefault();

            var lasttransaction = modelContext.PrivilagedSdDepositTrans.Where(x => x.DepositId == Data.psd_docid).Select(x => new { tradt = x.TraDt, amount = x.Amount, trantype = x.Type }).OrderByDescending(x => x.tradt).FirstOrDefault();
            var finaltranTime = Convert.ToDateTime(lasttransaction.tradt.Value.AddMinutes(Convert.ToDouble(transactiontimelimit)));
            //var today = DateFunctions.sysdatewithtime(modelContext);
            var today = ModelContext.getDate();
            var Amount = Data.Amount > 0 ? Data.Amount : Data.Amount * -1;
            if (lasttransaction.amount == Amount && today.TimeOfDay <= finaltranTime.TimeOfDay && today.Date == lasttransaction.tradt.Value.Date && lasttransaction.trantype == "C")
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
                //else condition

                return PNLtoPSDDetail(db);
            }
        }

        private ResponseData PNLtoPSDDetail(DbContext[] db)
        {
            try
            {
                //pnl to psd seetlemet function



                ModelContext psdcontext = (ModelContext)db[0];

                int tdinttranid = 0;
                //string tranid = Gettransid(db, Data.td_brid);

                SequenceGenerator dep = new SequenceGenerator();
                SubledgerRequest _subLedgerRequest = new SubledgerRequest();

                var customer = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.psd_docid).Select(x => new
                {
                    CustId = x.CustId,
                    CustName = x.CustName,
                }).SingleOrDefault();



                var tranid = dep.getSequence(psdcontext, (byte)_cache.FirmId, (short)Data.psd_brid, 54, 6);

              
                string pnlnumber = Data.pnlnumber;
                string trimmedNumber = new string(pnlnumber.Skip(9).ToArray());
                int trimmedPNLNO = int.Parse(trimmedNumber);


                string narrattopsd = "BEING -" + "TFR TO PSD" + "-" + "PNL-SETTLE " + "-" + Data.psd_docid;
                string narratfrompsd = "BEING -" + "TFR FROM PNL" + "-" + "PNL-SETTLE " + "-" + trimmedPNLNO;





                var recordToUpdate = psdcontext.PrivilagedSdDepositMsts
                                     .FirstOrDefault(a => a.DepositId == Data.psd_docid);

                if (recordToUpdate != null)
                {
                    recordToUpdate.DepositAmt += (Data.Amount * -1);
                    recordToUpdate.TransactionDate = ModelContext.getDate();                            //DateFunctions.sysdatewithtime(psdcontext);
                    // db.SaveChanges(); 
                    // Save changes to the database
                }
                var PsdData = psdcontext.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == Data.psd_docid && x.StatusId == 1);
                var psdTran = new PrivilagedSdDepositTran
                {
                    DepositId = PsdData.DepositId,
                    TransNo = 0,
                    TraDt = ModelContext.getDate(),                         //DateFormat.DateFunctions.sysdatewithtime(psdcontext),
                    Descr = "TFR FROM PNL" + "-" + "PNL-SETTLE " + "-" + trimmedPNLNO,
                    Amount = Data.Amount > 0 ? Data.Amount : Data.Amount * -1,
                    Type = "C",
                    AccountNo = 40557,
                    ContraNo = 34200,
                    ValueDt = ModelContext.getDate().Date,                                             //DateFormat.DateFunctions.sysdatewithouttime(psdcontext),
                    TransId = tranid,
                    VouchId = 0,
                    FirmId = 2,
                    BranchId = PsdData.BranchId,
                };
                psdcontext.PrivilagedSdDepositTrans.Add(psdTran);

                psdcontext.SaveChanges();




                //****************************************************************************************************\\

                string _clientID = Guid.NewGuid().ToString();

                // Console.WriteLine("Client Ready");

                SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));

                _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                _subLedgerRequest.Header.MessageId = dep.MessageId(psdcontext);  //unique number generator//MessageId;
                _subLedgerRequest.Header.MessageDate = ModelContext.getDate().Date;                  //DateFunctions.sysdatewithouttime(psdcontext); //MessageDate;
                _subLedgerRequest.Header.Subject = "Deposit"; //Subject;
                _subLedgerRequest.DocumentDetail.FirmId = (short)_cache.FirmId; //FirmId;
                _subLedgerRequest.DocumentDetail.BranchId = (short)_cache.BranchId;
                _subLedgerRequest.DocumentDetail.ModuleId = 54;
                _subLedgerRequest.DocumentDetail.DocumentId = Data.psd_docid;
                _subLedgerRequest.DocumentDetail.CustomerId = customer.CustId;
                _subLedgerRequest.DocumentDetail.CustomerName = customer.CustName;
                _subLedgerRequest.DocumentDetail.UserId = _cache.UserId;
              
                _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                _subLedgerRequest.AccountingVoucher.Narration = "BEING-" + narrattopsd;
                
                //accounts entry

                if (Data.td_brid != Data.psd_brid)
                {



                    var accountEntry1 = new AccountingEntry
                    {
                        ModuleId = 10,// (short)cacheDetails.ModuleId,
                        AccountNo = 34200,//33000
                        Type = EntryTypes.D,
                        Amount = Data.Amount > 0 ? Data.Amount : (Data.Amount * -1),
                        TransactionMode = TransactionModes.TR,
                        Description = "TFR TO PSD" + " - " + "PNL - SETTLE " + " - " + Data.psd_docid,
                        ContraNo = 31003,//40501
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,

                    };

                    var accountEntry2 = new AccountingEntry
                    {
                        ModuleId = 1,// (short)cacheDetails.ModuleId,
                        AccountNo = 31003,//33000
                        Type = EntryTypes.C,
                        Amount = Data.Amount > 0 ? Data.Amount : (Data.Amount * -1),
                        TransactionMode = TransactionModes.TR,
                        Description = "TFR TO PSD" + " - " + "PNL - SETTLE " + " - " + Data.psd_docid,
                        ContraNo = 34200,//40500   -- 31003 
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };


                    var accountEntry3 = new AccountingEntry
                    {
                        ModuleId = 1, // (short)cacheDetails.ModuleId,
                        AccountNo = 31003,//33000
                        Type = EntryTypes.D,
                        Amount = Data.Amount > 0 ? Data.Amount : (Data.Amount * -1),
                        TransactionMode = TransactionModes.TR,
                        Description = "TFR TO PSD" + " - " + "PNL - SETTLE " + " - " + Data.psd_docid,
                        ContraNo = 40557,//40500
                        SegmentId = 0,
                        BranchId = Data.psd_brid,
                        ReferenceId = Data.psd_docid,
                    };

                    var accountEntry4 = new AccountingEntry
                    {
                        ModuleId = 54,// (short)cacheDetails.ModuleId,
                        AccountNo = 40557,//33000
                        Type = EntryTypes.C,
                        Amount = Data.Amount > 0 ? Data.Amount : (Data.Amount * -1),
                        TransactionMode = TransactionModes.TR,
                        Description = "TFR FROM PNL" + "-" + "PNL-SETTLE " + "-" + trimmedPNLNO,
                        ContraNo = 31003,//40501
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.psd_brid,
                        ReferenceId = Data.psd_docid,

                    };

                    var accountEntry5 = new AccountingEntry
                    {
                        ModuleId = 10,// (short)cacheDetails.ModuleId,
                        AccountNo = 34200,//33000
                        Type = EntryTypes.D,
                        Amount = Data.InterestAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = "INT TFR" + "-" + pnlnumber,
                        ContraNo = 10103,//40500
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };


                    var accountEntry6 = new AccountingEntry
                    {
                        ModuleId = 1, // (short)cacheDetails.ModuleId,
                        AccountNo = 10103,//33000
                        Type = EntryTypes.C,
                        Amount = Data.InterestAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = "INT TFR" + "-" + pnlnumber,
                        ContraNo = 34200,//40500
                        SegmentId = 0,
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };

                    var accountEntry7 = new AccountingEntry
                    {
                        ModuleId = 10,// (short)cacheDetails.ModuleId,
                        AccountNo = 34200,//33000
                        Type = Data.RoundingDiff < 0 ? EntryTypes.D : EntryTypes.C,
                        Amount = Data.RoundingDiff < 0 ? (Data.RoundingDiff * -1) : Data.RoundingDiff,
                        TransactionMode = TransactionModes.TR,
                        Description = "A/C ADJ" + "-" + "TFR PNL NO - " + pnlnumber,
                        ContraNo = 10103,//40501
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,

                    };

                    var accountEntry8 = new AccountingEntry
                    {
                        ModuleId = 1,// (short)cacheDetails.ModuleId,
                        AccountNo = 10103,//33000
                        Type = Data.RoundingDiff < 0 ? EntryTypes.C : EntryTypes.D,
                        Amount = Data.RoundingDiff < 0 ? (Data.RoundingDiff * -1) : Data.RoundingDiff,
                        TransactionMode = TransactionModes.TR,
                        Description = "A/C ADJ" + "-" + "TFR PNL NO - " + pnlnumber,
                        ContraNo = 34200,//40500
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };


                    var accountEntry9 = new AccountingEntry
                    {
                        ModuleId = 10, // (short)cacheDetails.ModuleId,
                        AccountNo = 34200,//33000
                        Type = EntryTypes.D,
                        Amount = Data.OverdueAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = "OVER DUE" + "-" + pnlnumber,
                        ContraNo = 10103,//40500
                        SegmentId = 0,
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };

                    var accountEntry10 = new AccountingEntry
                    {
                        ModuleId = 1, // (short)cacheDetails.ModuleId,
                        AccountNo = 10103,//33000
                        Type = EntryTypes.C,
                        Amount = Data.OverdueAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = "OVER DUE" + "-" + pnlnumber,
                        ContraNo = 34200,//40500
                        SegmentId = 0,
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };


                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);


                

                    if (Data.InterestAmount > 0)
                    {
                     //interstamount>o checking

                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);

                    }
                    if (Data.RoundingDiff != 0)
                    {
                      
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry7);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry8);

                    }
                    if (Data.OverdueAmount > 0 && Data.OverDueStatus == 2)
                    {
                        
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry9);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry10);

                    }



                }
                else
                {
                    //else condition

                    var accountEntry1 = new AccountingEntry
                    {
                        ModuleId = 10,// (short)cacheDetails.ModuleId,
                        AccountNo = 34200,//33000
                        Type = EntryTypes.D,
                        Amount = Data.Amount > 0 ? Data.Amount : (Data.Amount * -1),
                        TransactionMode = TransactionModes.TR,
                        Description = "TFR TO PSD" + " - " + "PNL - SETTLE " + " - " + trimmedPNLNO,
                        ContraNo = 40557,//40501
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,

                    };

                    var accountEntry2 = new AccountingEntry
                    {
                        ModuleId = 54,// (short)cacheDetails.ModuleId,
                        AccountNo = 40557,//33000
                        Type = EntryTypes.C,
                        Amount = Data.Amount > 0 ? Data.Amount : (Data.Amount * -1),
                        TransactionMode = TransactionModes.TR,
                        Description = "TFR FROM PNL" + "-" + "PNL-SETTLE " + "-" + Data.psd_docid,
                        ContraNo = 34200,//40500   -- 31003 
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.psd_brid,
                        ReferenceId = Data.psd_docid,
                    };


                    var accountEntry3 = new AccountingEntry
                    {
                        ModuleId = 10, // (short)cacheDetails.ModuleId,
                        AccountNo = 34200,//33000
                        Type = EntryTypes.D,
                        Amount = Data.InterestAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = "INT TFR" + "-" + pnlnumber,
                        ContraNo = 10103,//40500
                        SegmentId = 0,
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };

                    var accountEntry4 = new AccountingEntry
                    {
                        ModuleId = 1,// (short)cacheDetails.ModuleId,
                        AccountNo = 10103,//33000
                        Type = EntryTypes.C,
                        Amount = Data.InterestAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = "INT TFR" + "-" + pnlnumber,
                        ContraNo = 34200,//40501
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,

                    };

                    var accountEntry5 = new AccountingEntry
                    {
                        ModuleId = 10,// (short)cacheDetails.ModuleId,
                        AccountNo = 34200,//33000
                        Type = Data.RoundingDiff < 0 ? EntryTypes.D : EntryTypes.C,
                        Amount = Data.RoundingDiff < 0 ? (Data.RoundingDiff * -1) : Data.RoundingDiff,
                        TransactionMode = TransactionModes.TR,
                        Description = "A/C ADJ" + "-" + "TFR PNL NO - " + pnlnumber,
                        ContraNo = 10103,//40500
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };


                    var accountEntry6 = new AccountingEntry
                    {
                        ModuleId = 1, // (short)cacheDetails.ModuleId,
                        AccountNo = 10103,//33000
                        Type = Data.RoundingDiff < 0 ? EntryTypes.C : EntryTypes.D,
                        Amount = Data.RoundingDiff < 0 ? (Data.RoundingDiff * -1) : Data.RoundingDiff,
                        TransactionMode = TransactionModes.TR,
                        Description = "A/C ADJ" + "-" + "TFR PNL NO - " + pnlnumber,
                        ContraNo = 34200,//40500
                        SegmentId = 0,
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };

                    var accountEntry7 = new AccountingEntry
                    {
                        ModuleId = 10,// (short)cacheDetails.ModuleId,
                        AccountNo = 34200,//33000
                        Type = EntryTypes.D,
                        Amount = Data.OverdueAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = "OVER DUE" + "-" + pnlnumber,
                        ContraNo = 10103,//40500
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };


                    var accountEntry8 = new AccountingEntry
                    {
                        ModuleId = 1, // (short)cacheDetails.ModuleId,
                        AccountNo = 10103,//33000
                        Type = EntryTypes.C,
                        Amount = Data.OverdueAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = "OVER DUE" + "-" + pnlnumber,
                        ContraNo = 34200,//40500
                        SegmentId = 0,
                        BranchId = Data.td_brid,
                        ReferenceId = Data.pnlnumber,
                    };

                   

                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);


                    if (Data.InterestAmount > 0)
                    {
                       
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);

                    }
                    if (Data.RoundingDiff != 0)
                    {
                       
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);

                    }
                    if (Data.OverdueAmount > 0 && Data.OverDueStatus == 2)
                    {
                       
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry7);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry8);

                    }
                }

                    _subLedgerRequest.AccountingVoucher.Amount = Data.Amount;
                    _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                    _subLedgerRequest.AccountingVoucher.ReferenceNo = tranid;
                    _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Payment;  //Enum
                    _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.OwnAccount;  // Enum CASH, CHEQUE, OwnAccount,Bank,PayU,BillDesk,TechProcess,CCAvenue,RazorPay
                                                                                                          //_subLedgerRequest.AccountingVoucher.TransferDetail.Type = 0;//own account ,bank
                    string transactionMessage = _subLedgerRequest.ToString();

                    _subLedgerClient.PostMessage(transactionMessage);


                    psdcontext.SaveChanges();



                    ResponseData _response = new ResponseData();
                    _response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(tdinttranid);
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _response;





            }
           

            catch (Exception ex)
            {

                //exceptional case//

                var message = new { status = "something went wrong" };
                ResponseData _response = new ResponseData();
                _response.responseCode = 404;
                var Jsonstring = JsonSerializer.Serialize(message);
                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _response;
            }

        }
        
        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // validate success method here        
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<TDtoPSDPNLData>(Data);//.Replace(@"\u002B", "+").Replace(@"\u0026", "&");
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }


        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {

            // serialized block here        
            // Assign the JWT token to the Data object
            ResponseData _Response = PNLtoPSDDetail(db);
            return _Response;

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
