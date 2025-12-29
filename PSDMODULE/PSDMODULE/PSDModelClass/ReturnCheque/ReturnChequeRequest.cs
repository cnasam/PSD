namespace PSDMODULE.PSDModelClass.ReturnCheque
{
    public class ReturnChequeRequest: Request //class of ReturnChequeRequestinherited from basedata//
    {
        public ReturnChequeRequest() 
        {
            //requesttype of api class


            ReturnChequeRequest.Requesttype = "ReturnChequeRequest";
        
        }
        public ReturnChequeApi Data { get=>(ReturnChequeApi)base.Data; set=>base.Data=(ReturnChequeApi)value; }
    }
}
