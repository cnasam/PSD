using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PSDCustomerStatement
{
    public class CustomerStatementApi:VAPTBASEAPI
    {
        private CustomerStatementData _data;
        public CustomerStatementData Data { get => _data; set => _data = value; }

        ResponseData response = new ResponseData();
        public  ResponseData Get(DbContext[] db)
        {
            //function of customer statement

            return customerstatement(db);
        }
        private ResponseData customerstatement(DbContext[] db)
        {


            //api of CustomerStatementApi//


            try
            {
                ModelContext modelContext = (ModelContext)db[0];
                decimal openbalance = (decimal)modelContext.PrivilagedSdDepositTrans.Where(x => x.DepositId == Data.AccountNumber && x.TraDt < DateTime.Parse(Data.fromDate)).Select(x => (x.Type == "C" ? x.Amount : x.Amount * -1)).Sum();
                decimal balance = openbalance;
                var tdtran = modelContext.PrivilagedSdDepositTrans.Where(x => x.DepositId == Data.AccountNumber && x.TraDt >= DateTime.Parse(Data.fromDate) && x.TraDt < (DateTime.Parse(Data.toDate).AddDays(1))).OrderBy(t => t.TraDt).ToList();



                List<dynamic> Tdetl = new List<dynamic>();
                //looping the td tran//

                foreach (var item in tdtran)
                {
                    balance = item.Type == "C" ? (decimal)(balance + item.Amount) : (decimal)(balance - item.Amount);

                    transactionClass td = new transactionClass();
                    {

                        td.TransId = item.TransId;
                        td.TraDt = item.TraDt;
                        td.Descr = item.Descr;
                        td.debit = item.Type == "D" ? item.Amount == 0 ? 0 : Convert.ToDecimal(String.Format("{0:0.##}", item.Type == "D" ? item.Amount : 0)) : 0;
                        td.credit = item.Type == "C" ? item.Amount == 0 ? 0 : Convert.ToDecimal(String.Format("{0:0.##}", item.Type == "C" ? item.Amount : 0)) : 0;
                        td.balance = balance == 0 ? 0 : Convert.ToDecimal(String.Format("{0:0.##}", balance));


                    }
                    Tdetl.Add(td);

                }


                var trandtl =

                          new
                          {
                              openingbalance = openbalance == 0 ? 0 : Convert.ToDecimal(String.Format("{0:0.##}", openbalance)),
                              details = Tdetl,
                              Totaldebit = tdtran.Where(x => x.Type == "D").Sum(x => x.Amount) == 0 ? 0 : Convert.ToDecimal(String.Format("{0:0.##}", tdtran.Where(x => x.Type == "D").Sum(x => x.Amount))),
                              TotalCredit = tdtran.Where(x => x.Type == "C").Sum(x => x.Amount) == 0 ? 0 : Convert.ToDecimal(String.Format("{0:0.##}", tdtran.Where(x => x.Type == "C").Sum(x => x.Amount))),
                              TotalBalance = balance == 0 ? 0 : Convert.ToDecimal(String.Format("{0:0.##}", balance))
                          };


                ResponseData _Response = new ResponseData();
                _Response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(trandtl);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;


            }




            catch (Exception ex)
            {
                //catch implemented other exceptions//

                var message = new { status = "something went wrong" };
                response.responseCode = 400;    

                var Jsonstring = JsonSerializer.Serialize(message);
                response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return response;
            }

        }
        

        protected override List<Exception> CustomisedValidate(DbContext[] db)
        {
            // list of custom validate exception here        
            // Initialize a list to hold any validation exceptions that occur

            ModelContext modelContext = (ModelContext)db[0];

            List<Exception> FailedValidations = new List<Exception>();

            var details = modelContext.PrivilagedSdDepositMsts.Where(x=>x.CustId==Data.CustomerID && x.DepositId ==Data.AccountNumber).ToList();

            if (details.Count() == 0)
            {
                FailedValidations.Add(new ApplicationException("invalid Data"));
            }


            return FailedValidations;
        }
        protected override ResponseData OnValidationSuccess(DbContext[] db)
        {
            // validate success method here        {
            // Call the GetAmount method, passing in the database contexts, to retrieve the response data

            ResponseData _Response = Get(db);
            return _Response;

        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            // serialized block here        {
            // Assign the JWT token to the Data object

            Data.DeviceID = base._cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<CustomerStatementData>(Data);
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }





    }
}
