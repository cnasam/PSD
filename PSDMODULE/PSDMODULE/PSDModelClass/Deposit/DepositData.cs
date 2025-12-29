namespace PSDMODULE.PSDModelClass.Deposit
{
    public class DepositData: BaseData 
    {
        //input class of DepositData inherited from basedata//

        public string  CustId { get; set; }
        public string DocumentId { get; set; }
        public string TransactionMethod { get; set; }
        public decimal Amount { get; set; }
        public byte FirmId { get; set; }
        public short BranchId { get; set; }
        public int ModuleId { get; set; }
        public string Chequeno { get; set; }
        public string CustName { get; set; }
        public string CustBank { get; set; }
        public string  ChequeSubmitDate { get; set; }

        public string SubsidiaryBankAccountNo { get; set; }

        public string SubsidiaryBankName { get; set; }
        public string RealizationDate { get; set; }
        public int EmployeeCode { get; set; }
        public int BranchBankid { get; set; }









    }
}
