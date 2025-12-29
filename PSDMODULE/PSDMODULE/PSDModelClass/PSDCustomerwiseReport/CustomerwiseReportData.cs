namespace PSDMODULE.PSDModelClass.PSDCustomerwiseReport
{
    public class CustomerwiseReportData: BaseData //class of  CustomerwiseReportData inherited from basedata//
    {

        //dataclass of specified api

        private int _firmid;
        private int _branchid;
        public int Firmid { get => _firmid; set => _firmid = value; } //with get and set property//

        public int Branchid { get => _branchid; set => _branchid = value; } //with get and set property//

    }
}
