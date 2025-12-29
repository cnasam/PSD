
using Newtonsoft.Json.Linq;
using static RedisCacheDemo.RedisCacheStore;
using System.Net;
using TokenManager;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Org.BouncyCastle.Ocsp;
using static StackExchange.Redis.Role;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using PSDMODULE.PSDModel;
using System.Runtime.Intrinsics.Arm;
using PSDMODULE.PSDModelClass.DateFormat;
using MACOM.Contracts.Model;
using MACOM.Contracts;
using MACOM.Integrations;

namespace PSDMODULE.PSDModelClass.TDtoPSDSettlement
{
    public class TD_to_PSD_Settlement_api : BaseApi
    {

        Random rnd = new Random();
        SecurityLogin hash = new SecurityLogin();

        private TD_to_PSD_Settlement_data _Settlement_data;
        // private string _jwtToken;


        public TD_to_PSD_Settlement_data Data { get => _Settlement_data; set => _Settlement_data = value; }


        //get function to td to psd settlement//

        public ResponseData Get(DbContext[] db)
        {
            //get functionality of api class

            ModelContext modelContext = (ModelContext)db[0];
            var transactiontimelimit = modelContext.GeneralParameters.Where(x => x.ModuleId == _cache.ModuleId && x.ParmtrId == 211 && x.FirmId == _cache.FirmId).Select(x => x.ParmtrValue).SingleOrDefault();

            var lasttransaction = modelContext.PrivilagedSdDepositTrans.Where(x => x.DepositId == Data.psd_docid).Select(x => new { tradt = x.TraDt, amount = x.Amount, trantype = x.Type }).OrderByDescending(x => x.tradt).FirstOrDefault();
            var finaltranTime = Convert.ToDateTime(lasttransaction.tradt.Value.AddMinutes(Convert.ToDouble(transactiontimelimit)));
            //var today = DateFunctions.sysdatewithtime(modelContext);
            var today = ModelContext.getDate();
            //two minute transaction checking//

            if (lasttransaction.amount == Data.settlementamt && today.TimeOfDay <= finaltranTime.TimeOfDay && today.Date == lasttransaction.tradt.Value.Date && lasttransaction.trantype == "C")
            {
                //two minute transaction


                ResponseData _Response = new ResponseData();
                _Response.responseCode = 404;
                var JsonString = JsonSerializer.Serialize(new { status = string.Format("Transaction allow only after {0} minute", transactiontimelimit) });
                _Response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return _Response;
            }
            else
            {
                //else stmt of settlement

                return TDtoPSDDetail(db);
            }
        }

        //logic of TDtoPSDDetail//


        private ResponseData TDtoPSDDetail(DbContext[] db)
        {
            //Api of TDtoPSD

            try
            {


                ModelContext psdcontext = (ModelContext)db[0];
                SequenceGenerator dep = new SequenceGenerator();
                SubledgerRequest _subLedgerRequest = new SubledgerRequest();


                int settlementDatatdBranchId = int.Parse(Data.brid_td);
                int settlementDatapsdBranchId = int.Parse(Data.brid_psd);
                string settlementDatatddocid = Data.td_docid;
                string settlementDatapsddocid = Data.psd_docid;
                decimal settlementAmount = Data.settlementamt;
                decimal interestamt = Data.interest;
                decimal rndamt = (Data.roundoff);
                decimal tdint = Data.tds_int;
                decimal tdsamt = Data.tds;
                string userid = Data.usrid;

                string descrtopsd = "SETMT : TFR TO PSD " + settlementDatapsddocid + "";
                string narrattopsd = "BEING SETMT : TFR TO PSD " + settlementDatapsddocid + "";
                string descrfrompsd = "SETMT :TFR FROM " + settlementDatatddocid + "";
                string narratfrompsd = "BEING SETMT : TFR FROM PSD " + settlementDatatddocid + "";


                var tranid = dep.getSequence(psdcontext, (byte)_cache.FirmId, (short)settlementDatapsdBranchId, 54, 6);

                var customer = psdcontext.PrivilagedSdDepositMsts.Where(x => x.DepositId == Data.psd_docid).Select(x => new
                {
                    CustId = x.CustId,
                    CustName = x.CustName,
                }).SingleOrDefault();


                var recordToUpdate = psdcontext.PrivilagedSdDepositMsts
                  .FirstOrDefault(a => a.DepositId == settlementDatapsddocid);

                if (recordToUpdate != null)
                {
                    recordToUpdate.DepositAmt += settlementAmount;
                    recordToUpdate.CloseDate = ModelContext.getDate().Date;                      //DateFormat.DateFunctions.sysdatewithouttime(psdcontext);
                }
                 //entry to psd tran//

                var PsdData = psdcontext.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == Data.psd_docid && (x.StatusId == 1));

                //insertion to PrivilagedSdDepositTran//

                var psdTran = new PrivilagedSdDepositTran
                {
                    DepositId = settlementDatapsddocid,
                    TransNo = 0,
                    TraDt =   ModelContext.getDate(),                       //DateFormat.DateFunctions.sysdatewithtime(psdcontext),
                    Descr = descrfrompsd,
                    Amount = settlementAmount,
                    Type = "C",
                    AccountNo = 40557,
                    ContraNo = 40501,
                    ValueDt =  ModelContext.getDate().Date,                                 //DateFormat.DateFunctions.sysdatewithouttime(psdcontext),
                    TransId = tranid,
                    VouchId = 0,
                    FirmId = 2,
                    BranchId = (short)settlementDatapsdBranchId,
                };
                psdcontext.PrivilagedSdDepositTrans.Add(psdTran);


                //*******************************************************************************************************\\


                string _clientID = Guid.NewGuid().ToString();


                SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));

                _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                _subLedgerRequest.Header.MessageId = dep.MessageId(psdcontext);  //unique number generator//MessageId;
                _subLedgerRequest.Header.MessageDate = ModelContext.getDate().Date;                      //DateFunctions.sysdatewithouttime(psdcontext); //MessageDate;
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

                //ACCOUNTS ENTRY//

                if (Data.brid_td != Data.brid_psd)
                {

                    //Console.WriteLine("================TD to PSD Diff branch==================");

                    var accountEntry1 = new AccountingEntry
                    {
                        ModuleId = 2,//(short)cacheDetails.ModuleId,
                        AccountNo = 40501,//33000
                        Type = EntryTypes.D,
                        Amount = settlementAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = descrtopsd,
                        ContraNo = 31003,//40500
                        SegmentId = 0,
                        BranchId = (short)settlementDatatdBranchId,
                        ReferenceId = settlementDatatddocid,

                    };
                    var accountEntry2 = new AccountingEntry
                    {
                        ModuleId = 1,// (short)cacheDetails.ModuleId,
                        AccountNo = 31003,//33000
                        Type = EntryTypes.C,
                        Amount = settlementAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = descrtopsd,
                        ContraNo = 40501,//40501
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = (short)settlementDatatdBranchId,
                        ReferenceId = settlementDatatddocid,

                    };

                    var accountEntry3 = new AccountingEntry
                    {
                        ModuleId = 1,// (short)cacheDetails.ModuleId,
                        AccountNo = 31003,//33000
                        Type = EntryTypes.D,
                        Amount = settlementAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = descrtopsd,
                        ContraNo = 40557,//40500
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = (short)settlementDatapsdBranchId,
                        ReferenceId = settlementDatapsddocid,
                    };


                    var accountEntry4 = new AccountingEntry
                    {
                        ModuleId = 54, // (short)cacheDetails.ModuleId,
                        AccountNo = 40557,//33000
                        Type = EntryTypes.C,
                        Amount = settlementAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = descrfrompsd,
                        ContraNo = 31003,//40500
                        SegmentId = 0,
                        BranchId = (short)settlementDatapsdBranchId,
                        ReferenceId = settlementDatapsddocid,
                    };

                    if (settlementAmount != 0)
                    {
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry3);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry4);
                    }


                }

                else
                {


                    var accountEntry5 = new AccountingEntry
                    {
                        ModuleId = 2,// (short)cacheDetails.ModuleId,
                        AccountNo = 40501,//33000
                        Type = EntryTypes.D,
                        Amount = settlementAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = descrtopsd,
                        ContraNo = 40557,//40500
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = (short)settlementDatatdBranchId,
                        ReferenceId = settlementDatatddocid,
                    };


                    var accountEntry6 = new AccountingEntry
                    {
                        ModuleId = 54, // (short)cacheDetails.ModuleId,
                        AccountNo = 40557,//33000
                        Type = EntryTypes.C,
                        Amount = settlementAmount,
                        TransactionMode = TransactionModes.TR,
                        Description = descrfrompsd,
                        ContraNo = 40501,//40500
                        SegmentId = 0,
                        BranchId = (short)settlementDatapsdBranchId,
                        ReferenceId = settlementDatapsddocid,
                    };


                    //if settlement 


                    if (settlementAmount != 0)
                    {
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);

                    }

                }

               


                if (Data.renewamount != 0)

                {


                    var accountEntry5 = new AccountingEntry
                    {
                        ModuleId = 54,// (short)cacheDetails.ModuleId,
                        AccountNo = 40501,//33000
                        Type = EntryTypes.D,
                        Amount = Data.renewamount,
                        TransactionMode = TransactionModes.TR,
                        Description = "RENEWED TO" + "-" + Data.renewdocid,
                        ContraNo = 40501,//40500
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = (short)settlementDatatdBranchId,
                        ReferenceId = settlementDatatddocid,
                    };


                    var accountEntry6 = new AccountingEntry
                    {
                        ModuleId = 2, // (short)cacheDetails.ModuleId,
                        AccountNo = 40501,//33000
                        Type = EntryTypes.C,
                        Amount = Data.renewamount,
                        TransactionMode = TransactionModes.TR,
                        Description = "RENEWED FROM" + "-" + settlementDatatddocid,
                        ContraNo = 40501,//40500
                        SegmentId = 0,
                        BranchId = (short)settlementDatatdBranchId,
                        ReferenceId = Data.renewdocid,
                    };


                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);

                }
                

                

                if (tdsamt > 0)
                {

                   //tdsamt validation

                    string tdsdescr = "INT.TDS TFR - " + settlementDatatddocid + "";
                    string tdsnarration = "BEING INT.TDS TFR - " + settlementDatatddocid + "";



                    var accountEntry5 = new AccountingEntry
                    {
                        ModuleId = 2,// (short)cacheDetails.ModuleId,
                        AccountNo = 40501,//33000
                        Type = EntryTypes.D,
                        Amount = tdsamt,
                        TransactionMode = TransactionModes.TR,
                        Description = tdsdescr,
                        ContraNo = 41109,//40500
                        SegmentId = 0,
                        //branchid must insert
                        BranchId = (short)settlementDatatdBranchId,
                        ReferenceId = settlementDatatddocid,
                    };


                    var accountEntry6 = new AccountingEntry
                    {
                        ModuleId = 1, // (short)cacheDetails.ModuleId,
                        AccountNo = 41109,//33000
                        SubAccountNo =40005,
                        Type = EntryTypes.C,
                        Amount = tdsamt,
                        TransactionMode = TransactionModes.TR,
                        Description = tdsdescr,
                        ContraNo = 40501,//40500
                        SegmentId = 0,
                        BranchId = (short)settlementDatatdBranchId,
                        ReferenceId = settlementDatatddocid,
                    };




                    if (tdsamt != 0)
                    {
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry5);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry6);

                    }


                }
               
                    string intdescr = "INT.SETTLED-" + settlementDatatddocid + "";
                    string intnarration = "BEING INT.SETTLED-" + settlementDatatddocid + "";


                var accountEntry7 = new AccountingEntry
                {
                    ModuleId = 1,// (short)cacheDetails.ModuleId,
                    AccountNo = 25001,//33000
                    SubAccountNo = (Data.deptype == "FD")? 25002 : 25003,
                    Type = (interestamt>0) ? EntryTypes.D:EntryTypes.C,
                    Amount = (interestamt>0) ?interestamt:(interestamt * -1),
                    TransactionMode = TransactionModes.TR,
                    Description = intdescr,
                    ContraNo = 40501,//40500
                    SegmentId = 0,
                    //branchid must insert
                    BranchId = (short)settlementDatatdBranchId,
                    ReferenceId = settlementDatatddocid,
                };


                var accountEntry8 = new AccountingEntry
                {
                    ModuleId = 2, // (short)cacheDetails.ModuleId,
                    AccountNo = 40501,//33000
                    Type =(interestamt>0)? EntryTypes.C : EntryTypes.D,
                    Amount = (interestamt > 0) ? interestamt : (interestamt * -1),
                    TransactionMode = TransactionModes.TR,
                    Description = intdescr,
                    ContraNo = 25001,//40500
                    SegmentId = 0,
                    BranchId = (short)settlementDatatdBranchId,
                    ReferenceId = settlementDatatddocid,
                };


                
                if (interestamt!=0)
                    {
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry7);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry8);
                }
              

            
                string rnddescr = "ROUNDING DIFFERENC.SETTLED-" + settlementDatatddocid + "";
                string rndnarration = "ROUNDING DIFFERENCE ADJUSTED-" + settlementDatatddocid + "";

                //Accounts Entry//


                var accountEntry9 = new AccountingEntry
                {
                    ModuleId = 1,// (short)cacheDetails.ModuleId,
                    AccountNo = 25001,//33000
                    SubAccountNo = (Data.deptype == "FD") ? 25002 : 25003,
                    Type = (rndamt > 0) ? EntryTypes.D : EntryTypes.C,
                    Amount = (rndamt > 0)? rndamt : (rndamt * -1),
                    TransactionMode = TransactionModes.TR,
                    Description = rnddescr,
                    ContraNo = 40501,//40500
                    SegmentId = 0,
                    //branchid must insert
                    BranchId = (short)settlementDatatdBranchId,
                    ReferenceId = settlementDatatddocid,
                };


                var accountEntry10 = new AccountingEntry
                {
                    ModuleId = 2, // (short)cacheDetails.ModuleId,
                    AccountNo = 40501,//33000
                    Type = (rndamt > 0) ? EntryTypes.C : EntryTypes.D,
                    Amount = (rndamt > 0) ? rndamt : (rndamt * -1),
                    TransactionMode = TransactionModes.TR,
                    Description = rnddescr,
                    ContraNo = 25001,//40500
                    SegmentId = 0,
                    BranchId = (short)settlementDatatdBranchId,
                    ReferenceId = settlementDatatddocid,
                };




                if (rndamt != 0)
                {
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry9);
                    _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry10);
                }

                _subLedgerRequest.AccountingVoucher.Amount = settlementAmount;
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
                var Jsonstring = JsonSerializer.Serialize(tranid);
                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _response;
            }
            

            catch (Exception ex)
            {
                //exception of catch block//
                var message = new { status = "something went wrong" };
                ResponseData _response = new ResponseData();
                _response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(message);
                _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _response;
            }
        }



       

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<TD_to_PSD_Settlement_data>(Data);//.Replace(@"\u002B", "+").Replace(@"\u0026", "&");
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }


        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            ResponseData _Response = TDtoPSDDetail(db);
            return _Response;

        }




        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here        {
            // Initialize a list to hold any validation exceptions that occur

            List<Exception> FailedValidations = new List<Exception>();
            return FailedValidations;
        }






    }
}
