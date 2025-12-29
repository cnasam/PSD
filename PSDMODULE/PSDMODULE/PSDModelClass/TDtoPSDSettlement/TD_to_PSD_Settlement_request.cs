
namespace PSDMODULE.PSDModelClass.TDtoPSDSettlement
{
    public class TD_to_PSD_Settlement_request: Request //class of TD_to_PSD_Settlement_request inherited from request//
    {

        public TD_to_PSD_Settlement_request()
        {
            //request type of requestclass
            TD_to_PSD_Settlement_request.Requesttype = "TD_to_PSD_Settlement";
        }
        public TD_to_PSD_Settlement_api Data { get => (TD_to_PSD_Settlement_api)base.Data; set => base.Data = (TD_to_PSD_Settlement_api)value; }
    }
}
