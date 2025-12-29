namespace PSDMODULE.PSDModelClass.PSDCustomerwiseReport
{
    public class CustomerwiseReportRequest: Request //request class of CustomerwiseReportRequest inherited from request class//
    {
        //constructor name as class name//

        public CustomerwiseReportRequest()
        {
            //requesttype of request class

            CustomerwiseReportRequest.Requesttype = "CustomerwiseReport";
        }
        public CustomerwiseReportApi Data { get => (CustomerwiseReportApi)base.Data; set => base.Data = (CustomerwiseReportApi)value; }
    }
}

    

