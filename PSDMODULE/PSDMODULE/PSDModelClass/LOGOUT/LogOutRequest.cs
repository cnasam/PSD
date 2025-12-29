namespace PSDMODULE.PSDModelClass.LOGOUT
{
    public class LogOutRequest: Request 
    {
        public LogOutRequest() 
        {
            //request class of LogOutRequest inherited from Request//

            LogOutRequest.Requesttype = "LogOutRequest";        
        }  
        public LogOutApi Data { get=>(LogOutApi)base.Data; set=>base.Data=(LogOutApi)value; }
    }
}
