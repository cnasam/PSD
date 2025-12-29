
namespace PSDMODULE.PSDModelClass.PSDAmountChecking
{
    public class AmountCheckingRequest:Request
    {
        public AmountCheckingRequest()
        {
            //requesttype of request class
            Requesttype = "AmountCheckingRequest";
        }
        public AmountCheckingApi Data { get => (AmountCheckingApi)base.Data; set => base.Data = (AmountCheckingApi)value; }


    }
}
