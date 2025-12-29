
namespace PSDMODULE.PSDModelClass.Deposit
{
    public class DepositRequest: Request
    {
        //request of DepositRequest inherited from requset//
        public DepositRequest()
        {
            //request type of class
            Requesttype = "DepositRequest";
        }
        public DepositApi Data { get => (DepositApi)base.Data; set => base.Data = (DepositApi)value; }
    }
}
