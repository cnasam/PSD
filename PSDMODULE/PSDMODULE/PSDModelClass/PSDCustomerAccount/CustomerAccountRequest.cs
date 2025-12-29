namespace PSDMODULE.PSDModelClass.PSDCustomerAccount
{
    public class CustomerAccountRequest: Request//request class of CustomerAccountRequest inherited from request//
    {
        //constructor name same as class name//
       public CustomerAccountRequest() 
       {
            //requesttype of request class

            Requesttype = "CustomerAccount";
        
        
       }
        public CustomerAccountApi Data {  get=>(CustomerAccountApi)base.Data; set=>base.Data=(CustomerAccountApi)value; }

    }
}
