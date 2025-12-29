
namespace PSDMODULE.PSDModelClass.PSDStaementDetails
{
    public class StatementDetailsRequest: Request 

    {
        //class of StatementDetailsRequest inherit request calss//

        public StatementDetailsRequest()
        {
            //requesttype of request class
            StatementDetailsRequest.Requesttype = "statementdetails";
        }
        public StatementDetailApi Data { get => (StatementDetailApi)base.Data; set => base.Data = (StatementDetailApi)value; }
    }
}

    

