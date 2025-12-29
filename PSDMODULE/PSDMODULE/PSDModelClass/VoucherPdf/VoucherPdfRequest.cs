namespace PSDMODULE.PSDModelClass.VoucherPdf
{
    public class VoucherPdfRequest : Request 
    {
        //class of  VoucherPdfRequest inherited from request//

        public VoucherPdfRequest()
        {
            //vouchwr pdf request type

            Requesttype = "Voucherpdf";
        }
        public VoucherPdfApi Data { get=>(VoucherPdfApi)base.Data; set=>base.Data=(VoucherPdfApi)value; }
    }
}
