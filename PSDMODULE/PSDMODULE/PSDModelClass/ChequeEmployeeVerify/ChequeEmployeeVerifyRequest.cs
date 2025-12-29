namespace PSDMODULE.PSDModelClass.ChequeEmployeeVerify
{
    public class ChequeEmployeeVerifyRequest:Request
    {
        public ChequeEmployeeVerifyRequest() 
        {
            //request class of ChequeEmployeeVerifyRequest inherited from request//
            ChequeEmployeeVerifyRequest.Requesttype = "ChequeEmployeeVerify";
        
        
        }
        public ChequeEmployeeVerifyApi Data {  get=>(ChequeEmployeeVerifyApi)base.Data; set=>base.Data=(ChequeEmployeeVerifyApi)value; }


    }

}
