namespace PSDMODULE.PSDModelClass.TDtoPSDPNLSettlement
{
    public class TDtoPSDPNLRequest : Request //class of TDtoPSDPNLRequest inherited from Request//
    {
        public TDtoPSDPNLRequest()
        {
            //requesetype of requestclass

            TDtoPSDPNLRequest.Requesttype = "TD_to_PSD_PNL_Settlement";
        }
        public TDtoPSDPNLApi Data { get => (TDtoPSDPNLApi)base.Data; set => base.Data = (TDtoPSDPNLApi)value; }

    }
}
