namespace PSDMODULE.PSDModelClass.withdrawal
{
    public class withdrawalRequest : Request //class of withdrawalRequest inherited from request//
    {
        public withdrawalRequest()
        {
            //requesttype of request class

            Requesttype = "withdrawalRequest";
        }

        public withdrawalApi Data { get=> (withdrawalApi)base.Data; set=>base.Data = (withdrawalApi)value; }
    }
}
