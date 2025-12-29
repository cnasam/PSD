using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.DateFormat;
using System.Text.Json;

namespace PSDMODULE.PSDModelClass.PSDCustomerwiseReport
{
    public class CustomerwiseReportApi: VAPTBASEAPI //class of CustomerwiseReportApi inherited from VAPTBASEAPI//
    {
        private CustomerwiseReportData _data;
        public CustomerwiseReportData Data{ get => _data;  set =>_data=value; }

        ResponseData _Response = new ResponseData();



        public ResponseData Get(DbContext[] db)
        {
            //fucntion of report api

            return Report(db);
        }
        private ResponseData Report(DbContext[] db)
        {

            var Status = new
            {
                status = "failed"
            };
            
            try
            {
                //api of Report

                ModelContext modelContext = (ModelContext)db[0];


                if (Data.Branchid == 0)
                {
                    var reports = (//from report in db.SdTrans
                              from customer in modelContext.PrivilagedSdDepositMsts// on report.DepositId equals customer.DepositId
                              where customer.FirmId == Data.Firmid && customer.StatusId == 1 && customer.DepositDate >= ModelContext.getDate().Date.AddMonths(-6)
                              orderby customer.BranchId descending
                              select new
                              {
                                  type = "PSD",
                                  docId = customer.DepositId,
                                  customerName = DateFunctions.removeSpecialCharname(customer.CustName == null ? "Nil" : customer.CustName.Replace(@"\", "").Replace(@"/", "").Replace(@"&", "")), /* DateFunctions.RemoveSpecialCharacter. customer.CustName.TrimStart(new char[] { '0', '1', '2', '3', }),*/
                                  amount = Convert.ToDecimal(String.Format("{0:0.##}", customer.DepositAmt)) ,
                                  intDate = customer.CloseDate,
                                  intRate = Convert.ToDecimal(String.Format("{0:0.##}", customer.IntRt)),
                              }).ToList();
                    if (reports == null)
                    {
                        
                        _Response.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(Status);
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                       
                        return _Response;
                    }
                    else
                    {
                      
                        _Response.responseCode = 200;
                        var Jsonstring = JsonSerializer.Serialize(reports);
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;
                    }





                }
               
                else
                {
                    //else stmnt//
                    var reports = (//from report in db.SdTrans
                              from customer in modelContext.PrivilagedSdDepositMsts// on report.DepositId equals customer.DepositId
                              where customer.FirmId == Data.Firmid && customer.BranchId == Data.Branchid && customer.StatusId == 1 && customer.DepositDate >= ModelContext.getDate().Date.AddMonths(-6)
                              orderby customer.DepositDate descending
                              select new
                              {
                                  type = "PSD",
                                  docId = customer.DepositId,
                                  customerName = DateFunctions.removeSpecialCharname(customer.CustName == null ? "Nil" : customer.CustName.Replace(@"\", "").Replace(@"/", "").Replace(@"&", "")), /* DateFunctions.RemoveSpecialCharacter. customer.CustName.TrimStart(new char[] { '0', '1', '2', '3', }),*/
                                  amount = Convert.ToDecimal(String.Format("{0:0.##}", customer.DepositAmt)),
                                  intDate = customer.CloseDate,
                                  intRate = Convert.ToDecimal(String.Format("{0:0.##}", customer.IntRt)),
                              }).ToList();
                    if (reports == null)
                    {
                        _Response.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(Status);
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;

                    }
                    else
                    {
                        _Response.responseCode = 200;
                        var Jsonstring = JsonSerializer.Serialize(reports);
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;
                    }
                }




            }



            catch (Exception ex)
            {
                //catch exception for any other error//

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
            Data.DeviceID = base._cache.DeviceId;
            Data.Jwt=JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<CustomerwiseReportData>(Data);
            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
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
