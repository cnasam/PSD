namespace PSDMODULE.PSDModelClass.PSDUpdation
{
    public class PSDUpdationData : BaseDataEdit //class of PSDUpdationData inherit from BaseDataEdit//
    {
        //dataclass of specified api

        public string PSDDocdumentId { get; set; }
        public decimal PSDAmount { get; set;}
        public DateTime TransactionDate { get; set;}
        public string Description { get; set;}
        public string Type { get; set;}
        public int AccountNumber { get; set;}
        public int ContraAccountNumber {  get; set;}
        public int TransNo { get; set;}
        public int TransactionId { get; set;}
    }
}
