
using PSDMODULE.PSDModel;

namespace PSDMODULE.PSDModelClass
{
    public class function1
    {

       

        public static string Updatekey(ModelContext context,int firmid, int branchid, int moduleid , int keyid)
        {
            //fetch value from key master and fetch iteration

            var keyvalue = context.KeyMasters.Where(x => x.FirmId == firmid && x.BranchId == branchid && x.ModuleId == moduleid && x.KeyId == keyid).FirstOrDefault();
            var key = Convert.ToInt32(keyvalue.Value) + 1;
            keyvalue.Value = key.ToString();
            //context.SaveChanges();
            return key.ToString();



        }
        //public static string UpdatekeyInventory(ModelContext context, int firmid, int branchid, int moduleid, int keyid)
        //{

        //    var keyvalue = context.KeyMasters.Where(x => x.FirmId == firmid && x.BranchId == branchid && x.ModuleId == moduleid && x.KeyId == keyid).FirstOrDefault();
        //    var key = Convert.ToInt32(keyvalue.Value) + 1;
        //    keyvalue.Value = key.ToString();
        //    //context.SaveChanges();
        //    return key.ToString();



        //}
    }
}