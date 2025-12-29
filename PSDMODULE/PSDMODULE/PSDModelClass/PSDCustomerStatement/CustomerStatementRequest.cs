namespace PSDMODULE.PSDModelClass.PSDCustomerStatement
{
    public class CustomerStatementRequest: Request //class of CustomerStatementRequest inherited from request//
    {
        //constructor name same as class name//
        public CustomerStatementRequest()
        {
            //requesttype of request class

            CustomerStatementRequest.Requesttype = "customerstatementdetails";
        }
        public CustomerStatementApi Data{ get=>(CustomerStatementApi)base.Data; set=>base.Data=(CustomerStatementApi)value; }
    } 
}
