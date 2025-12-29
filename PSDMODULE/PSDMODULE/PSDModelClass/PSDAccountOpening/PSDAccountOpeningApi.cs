
using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using System.Text.Json;
using PSDMODULE.PSDModelClass.DateFormat;
using MACOM.Contracts;
using MACOM.Integrations;
using MACOM.Contracts.Model;
using PSDMODULE.MACUAT;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using System.Runtime.Intrinsics.Arm;

namespace PSDMODULE.PSDModelClass.PSDAccountOpening
{
    public class PSDAccountOpeningApi : OnlineBaseApi
    {
        private PSDAccountOpeningData data;
        public PSDAccountOpeningData Data { get => data; set => data = value; }
        SubledgerRequest _subLedgerRequest = new SubledgerRequest();

        OnlineResponseData response = new OnlineResponseData();
        public OnlineResponseData Post(DbContext[] db)
        {
            //function of responsedata
            return PSDAccountOpening(db);
        }
        public OnlineResponseData PSDAccountOpening(DbContext[] db)
        {
            try
            {
                //Api for new psd account opening//

                SequenceGenerator dep = new SequenceGenerator();

                ModelContext psdcontext = (ModelContext)db[0];

                CustomerModelContext mactechcontext = (CustomerModelContext)db[1];

                string padFirmid = Data.FirmId.ToString();
                string pfirmid = padFirmid.PadLeft(2, '0');

                string padBranchid = Data.BranchId.ToString();
                string pbranchid = padBranchid.PadLeft(4, '0');

                string padModuleid = 54.ToString(); //check it.
                string pmoduleid = padModuleid.PadLeft(2, '0');

                var keyvalue = function1.Updatekey(psdcontext, Data.FirmId, Data.BranchId, 54, 1);

                var DocumentId = pfirmid + pbranchid + pmoduleid  + keyvalue.PadLeft(8, '0');

                string? PSDAmount = "0";

                var InterestRate = 4; // Initialized 4  in procedure

                var SchemeId = 1; //  Initialized 1 in procedure.

                dynamic? DeptDate = 0;

                var tranid = dep.getSequence(psdcontext, (byte)Data.FirmId, (short)Data.BranchId, 54, 6);



                //TransidDetails **************************

                

                var PsdNumberCheck = psdcontext.PrivilagedSdDepositMsts.Where(x => x.CustId == Data.CustomerId).Count();

                if (PsdNumberCheck == 0)
                {
                    PSDAmount = psdcontext.GeneralParameters.Where(x => x.ModuleId == 24
                                && x.ParmtrId == 5 && x.FirmId == 2).
                                Select(x => x.ParmtrValue).SingleOrDefault();

                }
                else
                {
                    PSDAmount = "0";
                }

               
                //customer already have psd account


                if (PSDAmount == Convert.ToString(0))
                {
                    //customer already exist

                    var message1 = new { status = "This customer has already PSD Account" };
                    response.responseCode = 404;
                    var JsonString1 = JsonSerializer.Serialize(message1);
                    response.data = JsonSerializer.Deserialize<dynamic>(JsonString1);
                    return response;
                }
                else
                {
                    var GetBranch = psdcontext.BranchMasters.Where(x => x.BranchId == Data.BranchId).Count();

                    if (GetBranch == 1)
                    {
                        DeptDate = psdcontext.BranchMasters.Where(x => x.BranchId == Data.BranchId).
                                   Select(x => x.UptoDate == Convert.ToString('N') ? x.TraDt :
                                   ModelContext.getDate().Date).SingleOrDefault();
                    }
                    else
                    {
                        DeptDate = ModelContext.getDate().Date;
                    }

                    // Insert to privilaged_sd_deposit_mst

                    var InsertDetails = new PrivilagedSdDepositMst
                    {
                        FirmId = Data.FirmId,
                        BranchId = (short)Data.BranchId,
                        ModuleId = 54,
                        DepositId = DocumentId,
                        CustId = Data.CustomerId,
                        CustName = Data.CustomerName,
                        DepositType = "PD",   // PD hard code in procedure.
                        DepositAmt = Convert.ToDecimal(PSDAmount),
                        IntRt = InterestRate,
                        DepositDate = DeptDate, // check the procedure . In procedure, it convert to date.
                        TransactionDate = DeptDate, // Chcek the procedure
                        CloseDate = ModelContext.getDate(),
                        SchemeId = (byte)SchemeId,
                        // EmpId = 0,  // Hard Code in procedure
                        IntTfrType = 1, // Hard Code in procedure
                        StatusId = 1, // Hard Code in procedure
                        Nominee = 0, // Hard Code in procedure
                        Lien = "0", // Hard Code in procedure
                        TdsCode = 0, // Hard Code in procedure
                        Minor = 0, // Hard Code in procedure
                                   //ProcessPrd = 1, // Hard Code in procedure
                                   //TdsStatus = 0 // Hard Code in procedure

                    };

                    psdcontext.PrivilagedSdDepositMsts.Add(InsertDetails);

                    //Entry to   PrivilagedSdDepositTran

                    if (Data.Paymode == 0)    //by cash
                    {

                        var InsertprivilagedDepositTran = new PrivilagedSdDepositTran
                        {
                            FirmId = Data.FirmId,
                            BranchId = (short)Data.BranchId,
                            DepositId = DocumentId,
                            TransNo = 0,
                            TraDt = ModelContext.getDate(),
                            TransId = tranid,
                            Amount = Convert.ToDecimal(PSDAmount),
                            Descr = "PSD DEPOSIT AMOUNT",
                            Type = "C",
                            AccountNo = 40557,
                            ContraNo = 33000,
                            ValueDt = ModelContext.getDate(),
                            VouchId = 0,
                            UserId = Convert.ToInt32(Data.UserId)// Generated in procedure.
                                                                 // TransId = TranscationId
                        };

                        psdcontext.PrivilagedSdDepositTrans.Add(InsertprivilagedDepositTran);


                        //Accounts entry//

                        string _clientID = Guid.NewGuid().ToString();

                        SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));



                        _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                        _subLedgerRequest.Header.MessageId = dep.MessageId(psdcontext); //unique number generator//MessageId;
                        _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                        _subLedgerRequest.Header.Subject = "NEW PSD"; //Subject;
                        _subLedgerRequest.DocumentDetail.FirmId = (short)Data.FirmId; //FirmId;
                        _subLedgerRequest.DocumentDetail.BranchId = (short)Data.BranchId;
                        _subLedgerRequest.DocumentDetail.ModuleId = 54;
                        _subLedgerRequest.DocumentDetail.DocumentId = DocumentId;
                        _subLedgerRequest.DocumentDetail.CustomerId = Data.CustomerId;
                        _subLedgerRequest.DocumentDetail.CustomerName = Data.CustomerName;
                        _subLedgerRequest.DocumentDetail.UserId = Data.UserId;

                        _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                        _subLedgerRequest.AccountingVoucher.Narration = "BEING PSD DEPOSIT AMOUNT OF CUSTOMER :" + Data.CustomerId;



                        

                        var accountEntry1 = new AccountingEntry
                        {
                            ModuleId = 1, //(short)cacheDetails.ModuleId,
                            AccountNo = 33000,//33000
                            Type = EntryTypes.D,
                            Amount = Convert.ToDecimal(PSDAmount),
                            TransactionMode = TransactionModes.CS,
                            Description = InsertprivilagedDepositTran.Descr,
                            ContraNo = 40557,//40500
                            SegmentId = 0,
                            BranchId = (short)Data.BranchId,
                            ReferenceId = DocumentId,


                        };
                        var accountEntry2 = new AccountingEntry
                        {
                            ModuleId = 54,//(short)cacheDetails.ModuleId,
                            AccountNo = 40557,//33000
                            Type = EntryTypes.C,
                            Amount = Convert.ToDecimal(PSDAmount),
                            TransactionMode = TransactionModes.CS,
                            Description = InsertprivilagedDepositTran.Descr,
                            ContraNo = 33000,//40500
                            SegmentId = 0,
                            BranchId = (short)Data.BranchId,
                            ReferenceId = DocumentId,
                        };

                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                        // }

                        _subLedgerRequest.AccountingVoucher.Amount = Convert.ToDecimal(PSDAmount);
                        _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                        _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Receipt;  //Enum
                        _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.CASH;


                        string subledgerstring = _subLedgerRequest.ToString();



                        //api to customergcp
                        


                        var hashCodeCash = new PSDAccountUpdationData
                        {
                            PSDAccountNumber = DocumentId,
                            CustomerId = Data.CustomerId

                        };

                        string HashStringIpPsd = JsonSerializer.Serialize<PSDAccountUpdationData>(hashCodeCash).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                        string a = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")); // For testing (optional)
                         //string a = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")); // For testing (optional)

                        // Console.WriteLine(HashStringIpPsd);

                        var requestCash = new
                        {
                            Type = "PSDAccountUpdation",
                            Ver = 1.0,
                            //Hash = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                            Hash = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                            Data = new
                            {
                                Data = new PSDAccountUpdationData
                                {
                                    PSDAccountNumber = DocumentId,
                                    CustomerId = Data.CustomerId


                                }
                            }
                        };

                        var responseValue1 = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["Customerpsdupdation"], JsonSerializer.Serialize<dynamic>(requestCash));


                        Task.WaitAll(_subLedgerClient.PostMessage(subledgerstring));
                        psdcontext.SaveChanges();
                        var message = new { status = "Success", DocumentNumber = DocumentId };
                        response.responseCode = 200;
                        var JsonString = JsonSerializer.Serialize(message);
                        response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                        return response;
                    }
                    else         //by bank
                    {
                        //Entry to PrivilagedSdDepositTran


                        var InsertprivilagedDepositTran = new PrivilagedSdDepositTran
                        {
                            FirmId = Data.FirmId,
                            BranchId = (short)Data.BranchId,
                            DepositId = DocumentId,
                            TransNo = 0,
                            TraDt = ModelContext.getDate(),
                            TransId = tranid,
                            Amount = Convert.ToDecimal(PSDAmount),
                            //Descr = "BY CASH - " + /*Data.Branchid +*/ "- NEW PSD" + "-" + DocumentId,
                            Descr = "PSD DEPOSIT AMOUNT",
                            Type = "C",
                            AccountNo = 40557,
                            ContraNo = 32100,
                            ValueDt = ModelContext.getDate(),
                            VouchId = 0,
                            UserId = Convert.ToInt32(Data.UserId)// Generated in procedure.
                                                                 // TransId = TranscationId
                        };

                        psdcontext.PrivilagedSdDepositTrans.Add(InsertprivilagedDepositTran);


                        //Accounts entry
                        string _clientID = Guid.NewGuid().ToString();

                        SublegerClient _subLedgerClient = new SublegerClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));



                        _subLedgerRequest.Header.ReplyAddress = " "; //ReplyAddress;  
                        _subLedgerRequest.Header.MessageId = dep.MessageId(psdcontext); //unique number generator//MessageId;
                        _subLedgerRequest.Header.MessageDate = DateTime.UtcNow; //MessageDate;
                        _subLedgerRequest.Header.Subject = "NEW PSD"; //Subject;
                        _subLedgerRequest.DocumentDetail.FirmId = (short)Data.FirmId; //FirmId;
                        _subLedgerRequest.DocumentDetail.BranchId = (short)Data.BranchId;
                        _subLedgerRequest.DocumentDetail.ModuleId = 54;
                        _subLedgerRequest.DocumentDetail.DocumentId = DocumentId;
                        _subLedgerRequest.DocumentDetail.CustomerId = Data.CustomerId;
                        _subLedgerRequest.DocumentDetail.CustomerName = Data.CustomerName;
                        _subLedgerRequest.DocumentDetail.UserId = Data.UserId;

                       
                        _subLedgerRequest.AccountingVoucher.CurrencyId = 1;
                        _subLedgerRequest.AccountingVoucher.Narration = "BEING PSD DEPOSIT AMOUNT OF CUSTOMER :" + Data.CustomerId;

                        var accountEntry1 = new AccountingEntry
                        {
                            ModuleId = 1, //(short)cacheDetails.ModuleId,
                            AccountNo = 32100,//33000
                            SubAccountNo=Data.Accountno,
                            Type = EntryTypes.D,
                            Amount = Convert.ToDecimal(PSDAmount),
                            TransactionMode = TransactionModes.TR,
                            Description = InsertprivilagedDepositTran.Descr,
                            ContraNo = 40557,//40500
                            SegmentId = 0,
                            BranchId = (short)Data.BranchId,
                            ReferenceId = DocumentId,


                        };
                        var accountEntry2 = new AccountingEntry
                        {
                            ModuleId = 54,//(short)cacheDetails.ModuleId,
                            AccountNo = 40557,//33000
                            Type = EntryTypes.C,
                            Amount = Convert.ToDecimal(PSDAmount),
                            TransactionMode = TransactionModes.TR,
                            Description = InsertprivilagedDepositTran.Descr,
                            ContraNo = 32100,//40500
                            SegmentId = 0,
                            BranchId = (short)Data.BranchId,
                            ReferenceId = DocumentId,
                        };

                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry1);//.AccountingEntries.Add(account);
                        _subLedgerRequest.AccountingVoucher.AccountingEntries.Add(accountEntry2);
                        

                        _subLedgerRequest.AccountingVoucher.Amount = Convert.ToDecimal(PSDAmount);
                        _subLedgerRequest.AccountingVoucher.CashCounter = 1;
                        _subLedgerRequest.AccountingVoucher.ReferenceNo = tranid;// Convert.ToInt64(Verifyid);
                        _subLedgerRequest.AccountingVoucher.TransactionType = TransactionTypes.Receipt;  //Enum
                        _subLedgerRequest.AccountingVoucher.TransactionMode = ModesOfTransaction.Bank;
                        _subLedgerRequest.AccountingVoucher.TransferDetail.IFSC = string.Empty;
                        _subLedgerRequest.AccountingVoucher.TransferDetail.AccountNo = string.Empty;
                       
                        string subledgerstring = _subLedgerRequest.ToString();



                        //api to customergcp


                        var hashCodeCash = new PSDAccountUpdationData
                        {
                            PSDAccountNumber = DocumentId,
                            CustomerId = Data.CustomerId

                        };

                        string HashStringIpPsd = JsonSerializer.Serialize<PSDAccountUpdationData>(hashCodeCash).Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "");
                         string a = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")); // For testing (optional)
                       // string a = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")); // For testing (optional)

                        var requestCash = new
                        {
                            Type = "PSDAccountUpdation",
                            Ver = 1.0,
                           Hash = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                           // Hash = ApiToApi.CreateMD5(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),

                            //Hash = ApiToApi.CreateSHA512(HashStringIpPsd.Replace(@"\u002B", "+").Replace(@"\u0026", "&").Replace(@"\", "")),
                            // JwtToken = JwtToken,
                            Data = new
                            {
                                Data = new PSDAccountUpdationData
                                {
                                    PSDAccountNumber = DocumentId,
                                    CustomerId = Data.CustomerId


                                }
                            }
                        };

                        var responseValue1 = ApiToApi.ApiToApiPSD(HttpMethod.Get, System.Configuration.ConfigurationManager.AppSettings["Customerpsdupdation"], JsonSerializer.Serialize<dynamic>(requestCash));


                        Task.WaitAll(_subLedgerClient.PostMessage(subledgerstring));
                        psdcontext.SaveChanges();
                        var message = new { status = "Success", DocumentNumber = DocumentId };
                        response.responseCode = 200;
                        var JsonString = JsonSerializer.Serialize(message);
                        response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                        return response;


                    }

                }

            }
         

            catch (Exception ex)
            {
                //Catch Exception//

                var message = new { status = "Something went wrong" };
                response.responseCode = 400;
                var JsonString = JsonSerializer.Serialize(message);
                response.data = JsonSerializer.Deserialize<dynamic>(JsonString);
                return response;
            }
        }

        protected override OnlineResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            OnlineResponseData Response = Post(db);
            return Response;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object

            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PSDAccountOpeningData>(Data);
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
