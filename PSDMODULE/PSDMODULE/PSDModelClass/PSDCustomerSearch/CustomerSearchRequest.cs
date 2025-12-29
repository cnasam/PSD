namespace PSDMODULE.PSDModelClass.PSDCustomerSearch
{
    public class CustomerSearchRequest: Request //class of CustomerSearchRequest inherited from Request//
    {
        //constructor name same as CustomerSearchRequest//

        public CustomerSearchRequest() 
        {
            //requesttype of request class
            Requesttype = "CustomerSearch";
        
        }  

        public CustomerSearchApi Data { get=> (CustomerSearchApi)base.Data ; set=>base.Data=(CustomerSearchApi)value; }
    }
}
