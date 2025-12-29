
namespace PSDMODULE.PSDModelClass.BHVerfication
{
    public class BHVerificationRequest: Request 
    {
        //request class of BHVerificationRequest
        public BHVerificationRequest()
        {
            //reuesttype of the class
            Requesttype = "BHVerificationRequest";

        }
        public BHVerificationApi Data { get => (BHVerificationApi)base.Data; set => base.Data = (BHVerificationApi)value; }
    }
}
