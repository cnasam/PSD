namespace PSDMODULE.PSDModelClass.PutEmployeeBounceCheque
{
    public class PutEmployeeBounceRequest: Request //request class of PutEmployeeBounceRequestinherited from request//
    {
        public PutEmployeeBounceRequest() 
        {
            //requesttype of request class

            PutEmployeeBounceRequest.Requesttype = "PutEmployeeBounceRequest";

        }
        public PutEmployeeBounceApi Data { get=>(PutEmployeeBounceApi)base.Data; set=>base.Data=(PutEmployeeBounceApi)value; }
    }
}
