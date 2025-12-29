using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.DateFormat;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PSDStaementDetails
{
    public class StatementDetailApi : VAPTBASEAPI
    {
        private StatementDetailsData _data;
        public StatementDetailsData Data { get => _data; set => _data = value; }
        ResponseData _Response = new ResponseData();
        public ResponseData Get(DbContext[] db)
        {
            //get functionality of responsedata

            return statement(db);

        }
        private ResponseData statement(DbContext[] db)
        {
            try
            {
                //api of StatementDetailApi//

                ModelContext modelContext = (ModelContext)db[0];

                decimal balance = modelContext.PrivilagedSdDepositTrans.Where(x => x.DepositId == Data.AccountNumber && x.TraDt < DateTime.Parse(Data.fromDate)).Select(x => (x.Type == "C" ? x.Amount : x.Amount * -1)).Sum();


                var user = (from privilagedmst in modelContext.PrivilagedSdDepositMsts
                            join Branch in modelContext.BranchMasters on privilagedmst.BranchId equals Branch.BranchId
                            where privilagedmst.CustId == Data.CustomerID && privilagedmst.DepositId == Data.AccountNumber
                            select new
                            {
                                branchaddress1 = Branch.BranchAdd1!,
                                branchaddress2 = Branch.BranchAdd2!,
                                branchaddress3 = Branch.BranchAdd3!,
                                branchaddress4 = Branch.BranchAdd4!,
                                branchaddress5 = Branch.BranchAdd5!,
                                customerid = privilagedmst.CustId,
                                branchName = Branch.BranchName,
                                currentbalance = Convert.ToDecimal(String.Format("{0:0.##}", privilagedmst.DepositAmt)),
                               
                                accountholdername = DateFunctions.removeSpecialCharname(privilagedmst.CustName == null ? " " : privilagedmst.CustName.Replace(@"\", "").Replace(@"/", "").Replace(@"&", "")),

                                balance = balance,
                                accountType = privilagedmst.DepositType,
                                accountNumber = Data.AccountNumber,
                            }).FirstOrDefault();
                if (user == null)
                {
                    //null checking

                    var results = new
                    {
                        status = "Invalid CustomerId or AccountNumber",
                    };
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(results);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;


                }
                else
                {
                    //else condition

                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(user);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }


            }
            catch (Exception ex)
            {
                //exceptional case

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

            ModelContext modelContext = (ModelContext)db[0];

            ResponseData _Response = Get(db);
            return _Response;
        }


        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object
            Data.DeviceID= base._cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<StatementDetailsData>(Data);
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here        
            // Initialize a list to hold any validation exceptions that occur

            ModelContext modelContext = (ModelContext)db[0];


            List<Exception> FailedValidations = new List<Exception>();
            if (Data.CustomerID == null)
            {
                FailedValidations.Add(new ApplicationException("Customer Id invalid"));
            }

            
            return FailedValidations;
        }

    }
}
