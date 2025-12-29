using PSDMODULE.PSDModelClass.PSDAccountOpening;

namespace PSDMODULE.PSDModelClass.ChequeReconsilation
{
    public class ChequeReconsilationRequest: Request //class of ChequeReconsilationRequest inherited from request//
    {
        //class name same as constructor//

        public ChequeReconsilationRequest() 
        {
            //request type of request class

            ChequeReconsilationRequest.Requesttype = "chequereconsilationRequest";
        
        }
        public ChequeReconsilationApi Data { get => (ChequeReconsilationApi)base.Data; set => base.Data = (ChequeReconsilationApi)value; }

    }
}
