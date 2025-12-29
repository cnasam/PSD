using ICU4N.Impl;

namespace PSDMODULE.PSDModelClass.VoucherPdf
{
    public class VoucherPdfData : BaseData 
    {
        //class of VoucherPdfData inherited from basedata//

        public string docId { get; set; }
        public int TransId { get; set; }
        public int Moduleid { get; set; }
    }


    public class ResponseObect 
    {
        //class of ResponseObect //

        public string narration { get; set; } = String.Empty;
        public string totalDebit { get; set; } = String.Empty;
        public string totalcredit { get; set; } = String.Empty;
        public List<Rows> dtl { get; set; } = new List<Rows>();

        public class Rows  
        {
            //class of Rows //

            public string accno { get; set; }
            public string accname { get; set; }

            public string description { get; set; }
            public string stringdebit { get; set; }
            public string stringcredit { get; set; }
        }

      
    }
}
