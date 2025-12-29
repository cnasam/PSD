using Microsoft.EntityFrameworkCore;
using PSDMODULE;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.ChequeReconsilation;
using PSDMODULE.PSDModelClass.PSDAccountOpening;
using PSDMODULE.PSDModelClass.PSDUpdation;
using PSDMODULE.PSDModelClass.TDtoPSDInterestPayment;
using PSDMODULE.PSDModelClass.PSDCustomerAccount;
using PSDMODULE.PSDModelClass.PSDCustomerSearch;
using System.Text.Json;
using PSDMODULE.PSDModelClass.ChequeEmployeeVerify;
using PSDMODULE.PSDModelClass.LOGOUT;
using PSDMODULE.PSDModelClass.ReturnCheque;
using PSDMODULE.PSDModelClass.SortedChequeBounce;
using PSDMODULE.PSDModelClass.PutChequeBounce;
using PSDMODULE.PSDModelClass.PutEmployeeBounceCheque;
using PSDMODULE.PSDModelClass.PaymentCard;
using PSDMODULE.PSDModelClass.PSDBHapprove;
using PSDMODULE.PSDModelClass.PSDCustomerStatement;
using PSDMODULE.PSDModelClass.PSDCustomerwiseReport;
using PSDMODULE.PSDModelClass.PSDPaymentCard;
using PSDMODULE.PSDModelClass.PSDStaementDetails;
using PSDMODULE.PSDModelClass.Deposit;
using PSDMODULE.PSDModelClass.withdrawal;
using PSDMODULE.PSDModelClass.BHVerfication;

using Confluent.Kafka;
using PSDMODULE.PSDModelClass.ApplicationFormReprint;


using PSDMODULE.PSDModelClass.Payment_Release;
using PSDMODULE.PSDModelClass.PSDAmountChecking;
using PSDMODULE.PSDModelClass.DateFormat;
using iText.Html2pdf.Css.Resolve;
using PSDMODULE.PSDModelClass.VoucherPdf;
//using PSDMODULE.DataClass;
using PSDMODULE.PSDModelClass.PostEmpCode;
using PSDMODULE.PSDModelClass.mfasplash;
using PSDMODULE.PSDModelClass.mfaqrgenerationint;
using PSDMODULE.PSDModelClass.mfaconfirmotp;
using PSDMODULE.PSDModelClass.mfaverifyotp;
using PSDMODULE.MACUAT;
using PSDMODULE.PSDModelClass.TDtoPSDPNLSettlement;
using PSDMODULE.PSDModelClass.TDtoPSDSettlement;
using Microsoft.EntityFrameworkCore.Infrastructure;





var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddHttpContextAccessor();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ModelContext>();
builder.Services.AddDbContext<CustomerModelContext>();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

/*app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Cache-Control", "no-store");
    context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'");
    context.Response.Headers.Add("Cross-Origin-Embedder-Policy", "require-corp");
    context.Response.Headers.Add("Cross-Origin-Opener-Policy", "same-origin");
    context.Response.Headers.Add("Cross-Origin-Resource-Policy", "same-origin");
    context.Response.Headers.Add("Permissions-Policy", "geolocation=(), camera=()");
    context.Response.Headers.Add("Referrer-Policy", "no-referrer");
    context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode = block");

    context.Response.Headers.Add("X-Frame-Options", "DENY");

    await next();
});*/

app.UsePathBase("/psdpostgre-service");
app.UseRouting();

app.UseCors(p =>

{

    p.WithOrigins("https://localhost:44313", "https://enterprise.flutterflow.io", "https://app.flutterflow.io");

    p.WithMethods("GET", "POST");

    p.AllowAnyHeader();

});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//app.Use(async (context, next) =>
//{
//    context.Response.Headers.Add("X-Frame-Options", "SAMEORIGIN");
//    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
//    context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
//    context.Response.Headers.Add("Content-Security-Policy", "default-src 'self';script-src 'self' https://app.flutterflow.io;  script-src 'self' https://enterprise.flutterflow.io;");
//    context.Response.Headers.Add("Referrer-Policy", "same-origin");
//    context.Response.Headers.Add("Feature-Policy", "geolocation 'self'; microphone 'none'; camera 'none';");

//    await next();
//});


/*app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value;

    // Skip security headers for Swagger endpoints
    if (!path.StartsWith("/swagger"))
    {
        context.Response.Headers.Add("Cache-Control", "no-store");
        context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'");
        context.Response.Headers.Add("Cross-Origin-Embedder-Policy", "require-corp");
        context.Response.Headers.Add("Cross-Origin-Opener-Policy", "same-origin");
        context.Response.Headers.Add("Cross-Origin-Resource-Policy", "same-origin");
        context.Response.Headers.Add("Permissions-Policy", "geolocation=(), camera=()");
        context.Response.Headers.Add("Referrer-Policy", "no-referrer");
        context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
        context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Add("X-XSS-Protection", "1");
        context.Response.Headers.Add("X-Frame-Options", "same-origin");
    }

    await next();
});*/





app.MapPost("/PSDAccountOpening", async (ModelContext db, CustomerModelContext db1,string RequestJson) =>
{

    try
    {
        //Console.WriteLine("RequestJson");
        DbContext[] dbContexts = { db ,db1};
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        PSDAccountOpeningRequest modeoftransferreq = new PSDAccountOpeningRequest();
        if (_request.Type == PSDAccountOpeningRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            modeoftransferreq = JsonSerializer.Deserialize<PSDAccountOpeningRequest>(RequestJson);
            PSDAccountOpeningApi modeoftransferApi = new PSDAccountOpeningApi();
            modeoftransferApi.Hash = modeoftransferreq.Hash;
            modeoftransferApi.Data = modeoftransferreq.Data.Data;
            return modeoftransferApi.Validate(dbContexts);
        }
        else
        {
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("PSDAccountOpening");



app.MapPost("/PostEmpCode", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt=VAPTBASEAPI.decrypt(RequestJson.Replace(" ","+"));
        DbContext[] dbContexts = { db };
      //  Console.WriteLine($"{DateTime.Now.ToString("YYYY/MM/dd HH:mm:ss:fff")},/ChequeReconsiledListRD program cs Entry /ChequeReconsiledList/RD");

        Request _request = JsonSerializer.Deserialize<Request>(decrypt);

        PostEmpCodeRequest postEmpCodeRequest = new PostEmpCodeRequest();

        if (_request.Type == PostEmpCodeRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            postEmpCodeRequest = JsonSerializer.Deserialize<PostEmpCodeRequest>(decrypt);

            PostEmpCodeApi postEmpCodeApi = new PostEmpCodeApi();
            postEmpCodeApi.JwtToken = postEmpCodeRequest.JwtToken;
            postEmpCodeApi.Data = postEmpCodeRequest.Data.Data;
            postEmpCodeApi.Hash = postEmpCodeRequest.Hash;
            return postEmpCodeApi.Validate(dbContexts);

        }
        else
        {
            //Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }
    }
    catch (Exception ex)
    {

       // Console.WriteLine(ex.Message);
        // Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }

}).WithTags("New CRF");





app.MapGet("CustomerAccount", async (ModelContext db, string RequestJson) =>
{
    try 
    {
       

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson);

        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        CustomerAccountRequest customeraccountrequest = new CustomerAccountRequest();
        if (_request.Type == CustomerAccountRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            customeraccountrequest = JsonSerializer.Deserialize<CustomerAccountRequest>(decrypt);
            CustomerAccountApi customeraccountapi = new CustomerAccountApi();
            customeraccountapi.JwtToken = customeraccountrequest.JwtToken;
            customeraccountapi.Hash = customeraccountrequest.Hash;
            customeraccountapi.Data = customeraccountrequest.Data.Data;
            return customeraccountapi.Validate(dbContexts);

        }
        else 
        {
            //Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });

        }
       
       
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }



    }


});
app.MapGet("CustomerSearch", async (ModelContext db, string RequestJson) =>
{
    try 
    {


        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson);


        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        CustomerSearchRequest customersearchrequest = new CustomerSearchRequest();
        if (_request.Type == CustomerSearchRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            customersearchrequest= JsonSerializer.Deserialize<CustomerSearchRequest>(decrypt);
            CustomerSearchApi customersearchapi = new CustomerSearchApi();
            customersearchapi.JwtToken = customersearchrequest.JwtToken;
            customersearchapi.Hash = customersearchrequest.Hash;
            customersearchapi.Data = customersearchrequest.Data.Data;
            return customersearchapi.Validate(dbContexts);


        }
        else
        {

           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });


        }



    } 
    catch (Exception ex) 
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


});

app.MapGet("/PSDChequeReconsilation", async (ModelContext db, string RequestJson) =>
{
   // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Entry /PSDChequeReconsilation");
    try 
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson);

        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(decrypt);

        ChequeReconsilationRequest _putemployeebouncerequest = new ChequeReconsilationRequest();

        if (_request.Type == ChequeReconsilationRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            _putemployeebouncerequest = JsonSerializer.Deserialize<ChequeReconsilationRequest>(decrypt);

            ChequeReconsilationApi _employee = new ChequeReconsilationApi();
            _employee.JwtToken = _putemployeebouncerequest.JwtToken;// _AccountDetailrequest.JwtToken;
            _employee.Hash = _putemployeebouncerequest.Hash;

            _employee.Data = _putemployeebouncerequest.Data.Data;

            return _employee.Validate(dbContexts);

        }
        else
        {
            // Log.Warning("invalid request");
           // Console.WriteLine("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }





    } 
    catch (Exception ex)
    {

        // Log.Error(ex.Message);
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }


    }
    //finally
    //{
       
    //   // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Exit /PSDChequeReconsilation");
    //}


});

app.MapPost("/TDtoPSDInterestpayment", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        TDtoPSDInterestPaymentRequest modeoftransferreq = new TDtoPSDInterestPaymentRequest();
        if (_request.Type == PSDAccountOpeningRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            modeoftransferreq = JsonSerializer.Deserialize<TDtoPSDInterestPaymentRequest>(RequestJson);
            TDtoPSDInterestPaymentApi modeoftransferApi = new TDtoPSDInterestPaymentApi();
            modeoftransferApi.JwtToken = modeoftransferreq.JwtToken;
            modeoftransferApi.Hash = modeoftransferreq.Hash;
            modeoftransferApi.Data = modeoftransferreq.Data.Data;
            return modeoftransferApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("TDtoPSDInterestpayment");

app.MapPost("/PSDUpdation", async (ModelContext db, string RequestJson) =>
{

    try
    {


        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ", "+"));

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        PSDUpdationRequest modeoftransferreq = new PSDUpdationRequest();
        if (_request.Type == PSDUpdationRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            modeoftransferreq = JsonSerializer.Deserialize<PSDUpdationRequest>(decrypt);
            PSDUpdationApi modeoftransferApi = new PSDUpdationApi();
            modeoftransferApi.JwtToken = modeoftransferreq.JwtToken;
            modeoftransferApi.Hash = modeoftransferreq.Hash;
            modeoftransferApi.Data = modeoftransferreq.Data.Data;
            return modeoftransferApi.Validate(dbContexts);
        }
        else
        {
            //Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("PSDUpdation");

app.MapPut("/ChequeEmployeeVerification", async (ModelContext db, string RequestJson) => 
{
  
   // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Entry /ChequeEmployeeVerification");

    try
    {


        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ","+"));

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(decrypt);

        ChequeEmployeeVerifyRequest _checkemployeerequest = new ChequeEmployeeVerifyRequest();

        if (_request.Type == ChequeEmployeeVerifyRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            _checkemployeerequest = JsonSerializer.Deserialize<ChequeEmployeeVerifyRequest>(decrypt);

            ChequeEmployeeVerifyApi _employee = new ChequeEmployeeVerifyApi();
            _employee.JwtToken = _checkemployeerequest.JwtToken;
            _employee.Hash = _checkemployeerequest.Hash;

            _employee.Data = _checkemployeerequest.Data.Data;

            return _employee.Validate(dbContexts);

        }
        else
        {
           // Console.WriteLine("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }




    }
    catch (Exception ex)
    {

      //  Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {

            return Results.UnprocessableEntity(new { status = "session timeout" });
       
        }
        else
        {

            return Results.BadRequest(new { status = "something went wrong" });
       
        }




    }
    //finally
    //{
    //    Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Exit /ChequeEmployeeVerification");
    //}



});



app.MapGet("/LogOut", async (ModelContext db, string RequestJson) => 
{
   // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Entry /LogOut");
    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        var decrypt = VAPTBASEAPI.decrypt(RequestJson);

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(decrypt);

        LogOutRequest logOutRequest = new LogOutRequest();
        if (_request.Type == LogOutRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            logOutRequest = JsonSerializer.Deserialize<LogOutRequest>(decrypt);
            LogOutApi _logout = new LogOutApi();
            _logout.JwtToken = logOutRequest.JwtToken;
            _logout.Hash = logOutRequest.Hash;

            return _logout.Validate(dbContexts);

        }
        else
        {
           // Console.WriteLine("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        //Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }


    }
    //finally
    //{
    //    Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Exit /LogOut");
    //}
});

app.MapPut("/ReturnCheque", async (ModelContext db, string RequestJson) => 
{
   // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Entry /ReturnCheque");
    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}



        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ","+"));

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(decrypt);

        ReturnChequeRequest returnchequerequest = new ReturnChequeRequest();
        if (_request.Type == ReturnChequeRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            returnchequerequest = JsonSerializer.Deserialize<ReturnChequeRequest>(decrypt);

            ReturnChequeApi returnchequeapi = new ReturnChequeApi();
            returnchequeapi.JwtToken = returnchequerequest.JwtToken;
            returnchequeapi.Hash = returnchequerequest.Hash;

            returnchequeapi.Data = returnchequerequest.Data.Data;

            return returnchequeapi.Validate(dbContexts);

        }
        else
        {
           // Console.WriteLine("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
      //  Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }
    //finally
    //{
    //    Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Exit /ReturnCheque");   
    //}

});

app.MapGet("/SortedBounceCheque", async (ModelContext db, string RequestJson) => 
{
   // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Entry /LogOut");
    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        var decrypt = VAPTBASEAPI.decrypt(RequestJson);

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        SortedChequeBounceRequest chequebouncerequest = new SortedChequeBounceRequest();
        if (_request.Type == SortedChequeBounceRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            chequebouncerequest = JsonSerializer.Deserialize<SortedChequeBounceRequest>(decrypt);
            SortedChequeBounceApi chequebounceapi = new SortedChequeBounceApi();
            chequebounceapi.JwtToken = chequebouncerequest.JwtToken;
            chequebounceapi.Hash = chequebouncerequest.Hash;
            chequebounceapi.Data = chequebouncerequest.Data.Data;

            return chequebounceapi.Validate(dbContexts);
        
        }
        else
        {
           // Console.WriteLine("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {

            return Results.UnprocessableEntity(new { status = "session timeout" });

        }
        else 
        {
            return Results.BadRequest(new { status = "something went wrong" });

                
        }
    
    }
    //finally
    //{
    //    Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Exit /LogOut");
    //}



});

app.MapPut("/ChequeBounce", async (ModelContext db, string RequestJson) => 
{
   // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Entry /ChequeBounce");
    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ","+"));

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        ChequeBounceRequest chequebouncerequest = new ChequeBounceRequest();
        if (_request.Type == ChequeBounceRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            chequebouncerequest = JsonSerializer.Deserialize<ChequeBounceRequest>(decrypt);
            ChequeBounceApi chequebounceapi = new ChequeBounceApi();
            chequebounceapi.JwtToken = chequebouncerequest.JwtToken;
            chequebounceapi.Hash = chequebouncerequest.Hash;
            chequebounceapi.Data = chequebouncerequest.Data.Data;
            return chequebounceapi.Validate(dbContexts);
        }
        else 
        {
           // Console.WriteLine("invalid request");
            return Results.NotFound(new { status = "invalid request" });

        }


    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {

            return Results.UnprocessableEntity(new { status = "session timeout" });

        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });


        }


    }
    //finally
    //{
    //    Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Exit /ChequeBounce");
    //}

});

app.MapPut("/EmployeeBounceCheque", async (ModelContext db, string RequestJson) => 
{
    //Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Entry /EmployeeBounceCheque");
    try 
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //  //  Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ", "+"));

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        PutEmployeeBounceRequest employeebouncerequest = new PutEmployeeBounceRequest();
        if (_request.Type == PutEmployeeBounceRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            employeebouncerequest = JsonSerializer.Deserialize<PutEmployeeBounceRequest>(decrypt);
            PutEmployeeBounceApi employeebounceApi = new PutEmployeeBounceApi();
            employeebounceApi.JwtToken = employeebouncerequest.JwtToken;
            employeebounceApi.Hash = employeebouncerequest.Hash;
            employeebounceApi.Data = employeebouncerequest.Data.Data;
            return employeebounceApi.Validate(dbContexts);

        }
        else 
        {
            //Console.WriteLine("invalid request");
            return Results.NotFound(new { status = "invalid request" });

        }

    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {

            return Results.UnprocessableEntity(new { status = "session timeout" });

        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });


        }

    }
    //finally
    //{
    //    Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Exit /EmployeeBounceCheque");
    //}

});
app.MapPost("/CustomerStatementdetails", async (/*DbContext[] db*/ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ", "+"));



        DbContext[] dbContexts = { db };


        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        CustomerStatementRequest modeoftransferreq = new CustomerStatementRequest();
        //if (_request.Type == PSDAccountOpeningRequest.Requesttype && _request.Ver == (decimal)1.0)

        if (_request.Type == CustomerStatementRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            modeoftransferreq = JsonSerializer.Deserialize<CustomerStatementRequest>(decrypt);
            CustomerStatementApi modeoftransferApi = new CustomerStatementApi();
            modeoftransferApi.JwtToken = modeoftransferreq.JwtToken;
            modeoftransferApi.Hash = modeoftransferreq.Hash;
            modeoftransferApi.Data = modeoftransferreq.Data.Data;
            return modeoftransferApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("customerstatements");

app.MapPost("Statementdetails", async (/*DbContext[] db*/ModelContext db, string RequestJson) =>
{

    try
    {


        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ", "+"));

        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        StatementDetailsRequest modeoftransferreq = new StatementDetailsRequest();
        //if (_request.Type == PSDAccountOpeningRequest.Requesttype && _request.Ver == (decimal)1.0)
        if (_request.Type == StatementDetailsRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            modeoftransferreq = JsonSerializer.Deserialize<StatementDetailsRequest>(decrypt);
            StatementDetailApi modeoftransferApi = new StatementDetailApi();
            modeoftransferApi.JwtToken = modeoftransferreq.JwtToken;
            modeoftransferApi.Hash = modeoftransferreq.Hash;
            modeoftransferApi.Data = modeoftransferreq.Data.Data;
            return modeoftransferApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("customerstatements");
app.MapPost("/PaymentCard", async (/*DbContext[] db*/ModelContext db, string RequestJson) =>

{
   // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Entry /GetPaymentGetwayMaster");
    try
    {

        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ", "+"));

        var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        if (httpContext == null)
        {
            return Results.BadRequest(new { status = "Unable to access HttpContext" });
        }

        var query = httpContext.Request.Query;

        // ?? Reject if there are extra query parameters
        if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        {
            //Console.WriteLine("Invalid query parameters in URL");
            return Results.BadRequest(new { status = "Invalid query parameters" });
        }

        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);

        PaymentCardRequest _paymentrequest = new PaymentCardRequest();

        if (_request.Type == PaymentCardRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            _paymentrequest = JsonSerializer.Deserialize<PaymentCardRequest>(RequestJson);

            PaymentcardApi _payment = new PaymentcardApi();
            _payment.JwtToken = _paymentrequest.JwtToken;// _AccountDetailrequest.JwtToken;
            _payment.Hash = _paymentrequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            _payment.Data = _paymentrequest.Data.Data;

            return _payment.Validate(dbContexts);

        }
        else
        {
            //Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }
    }
    catch (Exception ex)
    {
        //Log.Error(ex.Message);
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }
    //finally
    //{
    //    Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Exit /GetPaymentGetwayMaster");
    //}



}).WithTags("not check");

app.MapGet("CustomerwiseReport", async (ModelContext db, string RequestJson) =>
{
    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        var decrypt = VAPTBASEAPI.decrypt(RequestJson);

        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(decrypt);

        CustomerwiseReportRequest _branchrequest = new CustomerwiseReportRequest();

        if (_request.Type == CustomerwiseReportRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            _branchrequest = JsonSerializer.Deserialize<CustomerwiseReportRequest>(decrypt);

            CustomerwiseReportApi _reportbranch = new CustomerwiseReportApi();
            _reportbranch.JwtToken = _branchrequest.JwtToken;// _AccountDetailrequest.JwtToken;
            _reportbranch.Hash = _branchrequest.Hash;

            _reportbranch.Data = _branchrequest.Data.Data;
            return _reportbranch.Validate(dbContexts);


        }
        else
        {
            // Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }
    }
    catch (Exception ex)
    {
        //Log.Error(ex.Message);
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }
    // finally
    // {
    // Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Exit /Reports/Branch");
    //}




}).WithTags("not check");


app.MapPut("PutBhApprove", async (ModelContext db, String RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ", "+"));

        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(decrypt);

        BHapproveRequest _bhapproverequest = new BHapproveRequest();

        if (_request.Type == BHapproveRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            _bhapproverequest = JsonSerializer.Deserialize<BHapproveRequest>(decrypt);

            BHapproveApi _approval = new BHapproveApi();
            _approval.JwtToken = _bhapproverequest.JwtToken;// _AccountDetailrequest.JwtToken;
            _approval.Hash = _bhapproverequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            _approval.Data = _bhapproverequest.Data.Data;

            return _approval.Validate(dbContexts);

        }
        else
        {
           // Console.WriteLine("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }
}).WithName("update Bh approve").WithTags("Completed");//Jwt Token included  //baseapi


app.MapPost("/PSDeposit", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //    //Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        //var name = Environment.GetEnvironmentVariable("GCS_PROJECT_ID");
        //Console.WriteLine("*******************************************************************");
        //Console.WriteLine("subledger-client----------------------------------------------------");
        //Console.WriteLine(name);
        //Console.WriteLine("*******************************************************************");


        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ", "+"));

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        DepositRequest depositrequest = new DepositRequest();
        if (_request.Type == DepositRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            depositrequest = JsonSerializer.Deserialize<DepositRequest>(decrypt);
            DepositApi depositApi = new DepositApi();
            depositApi.JwtToken = depositrequest.JwtToken;
            depositApi.Hash = depositrequest.Hash;
            depositApi.Data = depositrequest.Data.Data;
            return depositApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("PSDdeposit");


app.MapGet("/kafkalistner", (string userid) =>
{
    var config = new ConsumerConfig
    {
        BootstrapServers = Environment.GetEnvironmentVariable("GCS_PROJECT_ID"),
        GroupId = "Combined Lag",
        AutoOffsetReset = AutoOffsetReset.Earliest
    };

    using (var consumer = new ConsumerBuilder<Ignore, string>(config).Build())
    {
        consumer.Subscribe($"customer_onboarding");

        try
        {
            while (true)
            {
                var cr = consumer.Consume();
                var JsonResponse = KafkaProcessMessage.ProcessMessage(cr.Message.Value);
               // Console.WriteLine(JsonResponse);
                return Results.Ok(JsonResponse);
            }
        }
        catch (ConsumeException ex)
        {
           // Console.WriteLine($"Error occurred: {ex.Error.Reason}");
            return Results.BadRequest("Failed");
        }
    }
});





app.MapPost("/PSDWithdrawal", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        withdrawalRequest withdrawalrequest = new withdrawalRequest();
        if (_request.Type == withdrawalRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            withdrawalrequest = JsonSerializer.Deserialize<withdrawalRequest>(RequestJson);
            withdrawalApi withdrawalApi = new withdrawalApi();
            withdrawalApi.JwtToken = withdrawalrequest.JwtToken;
            withdrawalApi.Hash = withdrawalrequest.Hash;
            withdrawalApi.Data = withdrawalrequest.Data.Data;
            return withdrawalApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("PSDwithdrawal");


app.MapPost("PSDBHVerification", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ", "+"));

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        BHVerificationRequest bhverificationrequest = new BHVerificationRequest();
        if (_request.Type == BHVerificationRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            bhverificationrequest = JsonSerializer.Deserialize<BHVerificationRequest>(decrypt);
            BHVerificationApi  bhverificationapi= new BHVerificationApi();
            bhverificationapi.JwtToken = bhverificationrequest.JwtToken;
            bhverificationapi.Hash = bhverificationrequest.Hash;
            bhverificationapi.Data = bhverificationrequest.Data.Data;
            return bhverificationapi.Validate(dbContexts);
        }
        else
        {
            //Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("PSDbhverification");

app.MapGet("reprintApplication", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        PsdReprintRequest psdReprintRequest = new PsdReprintRequest();
        if (_request.Type == PsdReprintRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            psdReprintRequest = JsonSerializer.Deserialize<PsdReprintRequest>(RequestJson);
            PsdReprintApi psdReprintApi = new PsdReprintApi();
            psdReprintApi.JwtToken = psdReprintRequest.JwtToken;
            psdReprintApi.Hash = psdReprintRequest.Hash;
            psdReprintApi.Data = psdReprintRequest.Data.Data;
            return psdReprintApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("ReprintForm");




app.MapPost("PSDscheduler", async (ModelContext db, int moduleId, string customerId , int firmId, int branchId, decimal amount , int contraNo, string MatureAccount) => {

    // unclaimed checking pending (select h.doc_id from mactech.privilaged_sd_tran_all h where h.doc_id=t.doc_id and h.descr not like '%UNCLAIMED DIVIDEND%');
    
 var PSDdepositId = db.PrivilagedSdDepositMsts.Where(x => x.CustId == customerId && firmId == 2 && x.ModuleId ==54 && (x.StatusId != 0 || x.StatusId != 5)).Select(x => x.DepositId).SingleOrDefault();

   // PrivilagedSdDepositTran tran = new PrivilagedSdDepositTran();

    if(moduleId == 3)
    {
        contraNo = 40504;

    }
    else if (moduleId ==8)
    {
        contraNo = 40545;
    }
    else if (moduleId == 2)
    {
        contraNo = 40501;
    }
    var TransactionUpdateCondition = db.TransidDetails.Where(x => x.BranchId ==branchId
                                                 && x.FirmId == firmId).Select(x=>x.VouchId).SingleOrDefault();
    var transid = TransactionUpdateCondition + 1;

    var data = new PrivilagedSdDepositTran
    {
        AccountNo= 40557,
        ContraNo= contraNo,
        Descr = "SETMT:TFR FROM " + MatureAccount,
        DepositId= PSDdepositId,
        Amount= amount,
        TraDt = DateFunctions.sysdatewithouttime(db),
        Type="C",
        ValueDt= DateFunctions.sysdatewithouttime(db),
        TransId=transid,
        VouchId=0,
        BranchId =(short) branchId,
        TransNo=0,


    };


});








app.MapPost("paymentrelease", async (/*DbContext[] db*/ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        var decrypt = VAPTBASEAPI.decrypt(RequestJson.Replace(" ", "+"));


        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        PaymentReleaseRequest paymentreleaserequest = new PaymentReleaseRequest();
        if (_request.Type == PaymentReleaseRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            paymentreleaserequest = JsonSerializer.Deserialize<PaymentReleaseRequest>(decrypt);
            PaymentReleaseApi paymentreleaseApi = new PaymentReleaseApi();
            paymentreleaseApi.JwtToken = paymentreleaserequest.JwtToken;
            paymentreleaseApi.Hash = paymentreleaserequest.Hash;
            paymentreleaseApi.Data = paymentreleaserequest.Data.Data;
            return paymentreleaseApi.Validate(dbContexts);
        }
        else
        {
            //Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
        //Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("customerstatements");

app.MapGet("PsdAmountChecking", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        var decrypt = VAPTBASEAPI.decrypt(RequestJson);


        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(decrypt);
        AmountCheckingRequest amountcheckingrequest = new AmountCheckingRequest();
        if (_request.Type == AmountCheckingRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            amountcheckingrequest = JsonSerializer.Deserialize<AmountCheckingRequest>(decrypt);
            AmountCheckingApi amountcheckingApi = new AmountCheckingApi();
            amountcheckingApi.JwtToken = amountcheckingrequest.JwtToken;
            amountcheckingApi.Hash = amountcheckingrequest.Hash;
            amountcheckingApi.Data = amountcheckingrequest.Data.Data;
            return amountcheckingApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("customerstatements");


app.MapGet("Voucher", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        DbContext[] dbContexts = { db };

        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        VoucherPdfRequest voucherPdfRequest = new VoucherPdfRequest();
        if (_request.Type == VoucherPdfRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            voucherPdfRequest = JsonSerializer.Deserialize<VoucherPdfRequest>(RequestJson);
            VoucherPdfApi voucherPdfApi = new VoucherPdfApi();
            voucherPdfApi.JwtToken = voucherPdfRequest.JwtToken;
            voucherPdfApi.Hash = voucherPdfRequest.Hash;
            voucherPdfApi.Data = voucherPdfRequest.Data.Data;
            return voucherPdfApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("voucher");


app.MapPost("mfasplashintRequest", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        mfasplashintReq mfasplashrequest = new mfasplashintReq();
        if (_request.Type == mfasplashintReq.Requesttype && _request.Ver == (decimal)1.0)
        {
            mfasplashrequest = JsonSerializer.Deserialize<mfasplashintReq>(RequestJson);
            mfasplashintApi mfasplashintApi = new mfasplashintApi();
            mfasplashintApi.JwtToken = mfasplashrequest.JwtToken;
            mfasplashintApi.Hash = mfasplashrequest.Hash;
            mfasplashintApi.Data = mfasplashrequest.Data.Data;
            return mfasplashintApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("Psdmfaintegration");


app.MapPost("mfaqrgenerationintRequest", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        mfaqrgenerationintReq mfaqrgenerationintRequest = new mfaqrgenerationintReq();
        if (_request.Type == mfaqrgenerationintReq.Requesttype && _request.Ver == (decimal)1.0)
        {
            mfaqrgenerationintRequest = JsonSerializer.Deserialize<mfaqrgenerationintReq>(RequestJson);
            mfaqrgenerationintAPI mfaqrgenerationintAPI = new mfaqrgenerationintAPI();
            mfaqrgenerationintAPI.JwtToken = mfaqrgenerationintRequest.JwtToken;
            mfaqrgenerationintAPI.Hash = mfaqrgenerationintRequest.Hash;
            mfaqrgenerationintAPI.Data = mfaqrgenerationintRequest.Data.Data;
            return mfaqrgenerationintAPI.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("Psdmfaintegration");


app.MapPost("mfaconfirmotpRequest", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        mfaconfirmotpReq mfaconfirmotpRequest = new mfaconfirmotpReq();
        if (_request.Type == mfaconfirmotpReq.Requesttype && _request.Ver == (decimal)1.0)
        {
            mfaconfirmotpRequest = JsonSerializer.Deserialize<mfaconfirmotpReq>(RequestJson);
            mfaconfirmotpApi mfaconfirmotpApi = new mfaconfirmotpApi();
            mfaconfirmotpApi.JwtToken = mfaconfirmotpRequest.JwtToken;
            mfaconfirmotpApi.Hash = mfaconfirmotpRequest.Hash;
            mfaconfirmotpApi.Data = mfaconfirmotpRequest.Data.Data;
            return mfaconfirmotpApi.Validate(dbContexts);
        }
        else
        {
            //Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("Psdmfaintegration");


app.MapPost("mfaverifyotpRequest", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        mfaverifyotpReq mfaverifyotpRequest = new mfaverifyotpReq();
        if (_request.Type == mfaverifyotpReq.Requesttype && _request.Ver == (decimal)1.0)
        {
            mfaverifyotpRequest = JsonSerializer.Deserialize<mfaverifyotpReq>(RequestJson);
            mfaverifyotpApi mfaverifyotpApi = new mfaverifyotpApi();
            mfaverifyotpApi.JwtToken = mfaverifyotpRequest.JwtToken;
            mfaverifyotpApi.Hash = mfaverifyotpRequest.Hash;
            mfaverifyotpApi.Data = mfaverifyotpRequest.Data.Data;
            return mfaverifyotpApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
      //  Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("Psdmfaintegration");

app.MapPost("RD_MATURITY_TFRTO_PSD", async (ModelContext db, string doc_id, decimal Amount, short branch_id, byte module_id, byte firm_id, string refId) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

       // Console.WriteLine($"{DateTime.Now.ToString("YYYY/MM/dd HH:mm:ss:fff")}, /RD_VRD MTRTY TRNSFER TO PSD");
        var PsdData = db.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == refId);
        SequenceGenerator sequenceGenerator = new SequenceGenerator();
        int transId = (int)sequenceGenerator.getSequence(db, firm_id, branch_id, module_id, 6);//check on procedure about transid


        var PsdDetails = new PrivilagedSdDepositTran
        {
            DepositId = refId,
            TransNo = 0,//AlwaysZero
            TraDt = DateFunctions.sysdatewithtime(db),
            Descr = "TFR FROM " + doc_id,
            Amount = Amount,
            Type = "C",
            AccountNo = 40557,//psd
            ContraNo = 40504,//RD
            ValueDt = DateFunctions.sysdatewithtime(db),
            TransId = transId,
            VouchId = 0,//AlwaysZero
            BranchId = PsdData.BranchId,
            FirmId = PsdData.FirmId
        };
        db.PrivilagedSdDepositTrans.Add(PsdDetails);

      

        PsdData.DepositAmt = PsdData.DepositAmt + Amount;
        PsdData.TransactionDate = DateFunctions.sysdatewithtime(db);

        db.SaveChanges();
        return Results.Ok("SUCCESS");
       // Console.WriteLine("success");





    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);

        return Results.BadRequest(new { status = "something went wrong" });

    }

});



app.MapPost("TDtoPSDPNLSettlement", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        TDtoPSDPNLRequest mfaverifyotpRequest = new TDtoPSDPNLRequest();
        if (_request.Type == TDtoPSDPNLRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            mfaverifyotpRequest = JsonSerializer.Deserialize<TDtoPSDPNLRequest>(RequestJson);
            TDtoPSDPNLApi mfaverifyotpApi = new TDtoPSDPNLApi();
            mfaverifyotpApi.JwtToken = mfaverifyotpRequest.JwtToken;
            mfaverifyotpApi.Hash = mfaverifyotpRequest.Hash;
            mfaverifyotpApi.Data = mfaverifyotpRequest.Data.Data;
            return mfaverifyotpApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("TD To PSD");




app.MapPost("TDtoPSDSettlement", async (ModelContext db, string RequestJson) =>
{

    try
    {

        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}


        DbContext[] dbContexts = { db };
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);
        TD_to_PSD_Settlement_request mfaverifyotpRequest = new TD_to_PSD_Settlement_request();
        if (_request.Type == TD_to_PSD_Settlement_request.Requesttype && _request.Ver == (decimal)1.0)
        {
            mfaverifyotpRequest = JsonSerializer.Deserialize<TD_to_PSD_Settlement_request>(RequestJson);
            TD_to_PSD_Settlement_api mfaverifyotpApi = new TD_to_PSD_Settlement_api();
            mfaverifyotpApi.JwtToken = mfaverifyotpRequest.JwtToken;
            mfaverifyotpApi.Hash = mfaverifyotpRequest.Hash;
            mfaverifyotpApi.Data = mfaverifyotpRequest.Data.Data;
            return mfaverifyotpApi.Validate(dbContexts);
        }
        else
        {
           // Console.WriteLine("Invalid Request");
            return Results.NotFound(new { status = "Invalid Request" });
        }
    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }
    }
}).WithTags("TD To PSD");


app.MapPost("RD_MATURUTY_TFRTO_PSD", async (ModelContext db, string doc_id, decimal Amount, short branch_id, byte module_id, byte firm_id, string refId) =>
{

    try
    {
        //var httpContext = db.GetService<IHttpContextAccessor>()?.HttpContext;

        //if (httpContext == null)
        //{
        //    return Results.BadRequest(new { status = "Unable to access HttpContext" });
        //}

        //var query = httpContext.Request.Query;

        //// ?? Reject if there are extra query parameters
        //if (query.Count != 1 || !query.ContainsKey("RequestJson"))
        //{
        //   // Console.WriteLine("Invalid query parameters in URL");
        //    return Results.BadRequest(new { status = "Invalid query parameters" });
        //}

       // Console.WriteLine($"{DateTime.Now.ToString("YYYY/MM/dd HH:mm:ss:fff")}, /PostSdSettlement  program cs Entry/PNL");
        var PsdData = db.PrivilagedSdDepositMsts.FirstOrDefault(x => x.DepositId == refId);
        SequenceGenerator sequenceGenerator = new SequenceGenerator();
        int transId = (int)sequenceGenerator.getSequence(db, firm_id, branch_id, module_id, 4);//check on procedure about transid


        var PsdDetails = new PrivilagedSdDepositTran
        {
            DepositId = refId,
            TransNo = 0,//AlwaysZero
            TraDt = DateFunctions.sysdatewithtime(db),
            Descr = "TFR FROM " + doc_id,
            Amount = Amount,
            Type = "C",
            AccountNo = 40557,//psd
            ContraNo = 31003,//fund in transit
            ValueDt = DateFunctions.sysdatewithtime(db),
            TransId = transId,
            VouchId = 0,//AlwaysZero
            BranchId = PsdData.BranchId,
            FirmId = PsdData.FirmId
        };
        db.PrivilagedSdDepositTrans.Add(PsdDetails);


        PsdData.DepositAmt = PsdData.DepositAmt + Amount;
        PsdData.TransactionDate = DateFunctions.sysdatewithtime(db);

        db.SaveChanges();
        return Results.Ok("SUCCESS");
       // Console.WriteLine("success");





    }
    catch (Exception ex)
    {
       // Console.WriteLine(ex.Message);

        return Results.BadRequest(new { status = "something went wrong" });

    }

});


app.MapGet("datesample", () =>
{
    var date = ModelContext.getDate().Date;
    return date;
});

//app.MapGet("datetime", (ModelContext db) =>
//{
//    var timer = DateFunctions.sysdatewithtime(db);
//    var times = timer.Date.ToShortDateString();
//    var timeinclue = timer.TimeOfDay;
//    var finl = times + " " + timeinclue;
//    return Results.Ok(finl);


//});





app.Run();
