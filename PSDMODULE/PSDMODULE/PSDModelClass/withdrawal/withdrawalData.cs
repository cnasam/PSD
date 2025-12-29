namespace PSDMODULE.PSDModelClass.withdrawal
{
    public class withdrawalData : BaseData 

    {
        //class of withdrawal and inhrited from basedata//

        //public byte FirmId { get; set; }
        //public short BranchId { get; set; }
        //public byte ModuleId { get; set; }
        //public string DepositId { get; set; }
        //public string StartDate { get; set; }
        //public string EndDate { get; set; }
        //public int NoofOccurence { get; set; }
        //public string Frequency { get; set; }
        //public decimal amount { get; set; }
        //public string TransactionMethod { get; set; }
        //public int UserType { get; set; }
        //public string AccountNumber { get; set; }
        //public string Ifsc { get; set; }
        //public string ChequNo { get; set ; }
        //public string CustomerName { get ; set; }
        //public string RealizationDate { get; set ; }
        //public int BranchBankid { get ; set; }
        //public long SubsidiaryBankAccountno { get ; set  ; }
        //public string CustomerBank { get ; set ; }


        public byte FirmId { get; set; }
        public short BranchId { get; set; }
        public byte ModuleId { get; set; }
        public string DepositId { get; set; }


        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int NoOfOccurence { get; set; }
        //public string Frequency { get ; set ; }
        public decimal Amount { get; set; }
        public string Ifsc { get; set; }
        public string TransactionMethod { get; set; }
        public string AccountNumber { get; set; }
        public int UserType { get; set; }
        public long SubsidiaryBankAccountno { get; set; }

        public string ChequNo { get; set; }
        public string CustomerBank { get; set; }
        public string RealizationDate { get; set; }
        public string CustomerName { get; set; }

        public int BranchBankid { get; set; }


        public string Customerid { get; set; }

    }
}
