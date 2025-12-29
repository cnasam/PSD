using PSDMODULE.PSDModel;

namespace PSDMODULE.PSDModelClass.DateFormat
{
    public  class SequenceGenerator
    {

        public  int getSequence(ModelContext db, byte pfirmid, short pbranchid, byte pmoduleid, int pkeyid)
        {
            //fetching values from key master to increment value to generate sequence id//

            //var data = db.KeyMasters.FirstOrDefault(x => x.FirmId == pfirmid && x.BranchId == pbranchid && x.ModuleId == pmoduleid && x.KeyId == pkeyid);
            var data = db.KeyMasters.SingleOrDefault(x => x.FirmId == pfirmid && x.BranchId == pbranchid && x.ModuleId == pmoduleid && x.KeyId == pkeyid);

            int result = Convert.ToInt32(data.Value);
            if (data != null)
                result = Convert.ToInt32(data.Value = (result + 1).ToString());

            return result;




        }
        

        public long MessageId(ModelContext db)
        {
            //fetching values from key master to  generate message id
            var details = db.KeyMasters.Where(x => x.KeyId == 11 && x.Description == "MESSEGE_ID").FirstOrDefault();
            int result = Convert.ToInt32(details.Value);
            if (details != null)
                result = Convert.ToInt32(details.Value = (result + 1).ToString());
            db.SaveChanges();
            return Convert.ToInt64( details.Value);
        }
    }
}
