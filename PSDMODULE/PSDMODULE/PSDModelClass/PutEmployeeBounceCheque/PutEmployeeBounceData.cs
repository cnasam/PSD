namespace PSDMODULE.PSDModelClass.PutEmployeeBounceCheque
{
    public class PutEmployeeBounceData: BaseData //class of PutEmployeeBounceData inherited from BaseData//
    {
        //dataclass of specified api

        public string ChequeNo { get; set; }
        public string DepositId { get; set; }
        public int EmployeeId {  get; set; }
        public string RejectReason { get; set; }
        public string Cleardate { get; set; }
        public int SequenceNo { get; set; }

    }
}
