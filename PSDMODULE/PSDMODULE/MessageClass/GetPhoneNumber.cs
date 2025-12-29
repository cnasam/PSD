using PSDMODULE.MessageClass;
using PSDMODULE.PSDModel;
using PSDMODULE.PSDModelClass.ApiToApiClass;
using PSDMODULE.PSDModelClass.PSDCustomerSearch;


namespace PSDMODULE
{
    public class GetPhoneNumber
    {
        

        public static string getphone(string customerid, ModelContext db1)
        {
            //Get the customers phone number from customer table//

            var customerdata = (from customer in db1.Customers
                                where customer.CustId == customerid

                                select new
                                {

                                    phone1 = customer.Phone1 == null ? "0" : customer.Phone1 == "0" ? "0" : customer.Phone1.TrimStart(new char[] { '0', '1', '2', '3', '4' }),
                                    phone2 = customer.Phone2 == null ? "0" : customer.Phone1 == "0" ? "0" : customer.Phone2.TrimStart(new char[] { '0', '1', '2', '3', '4' }),
                                    firm = customer.FirmId,
                                    branch = customer.BranchId,

                                }).SingleOrDefault();



            string PhoneNumber = "1111111111";
            if (customerdata != null)
            {

                try
                {
                    //phone no start with 6,7,8,9//
                    if (customerdata.phone1.StartsWith("6") || customerdata.phone1.StartsWith("7") || customerdata.phone1.StartsWith("8") || customerdata.phone1.StartsWith("9") || customerdata.phone2.StartsWith("6") || customerdata.phone2.StartsWith("7") || customerdata.phone2.StartsWith("8") || customerdata.phone2.StartsWith("9"))
                    {

                        if (customerdata.phone1.Length == 10 || customerdata.phone2.Length == 10)
                        {
                            var showdata = new
                            {
                                //phone no length must be 10//


                                Phone1 = customerdata.phone1.Length == 10 ? customerdata.phone1 : customerdata.phone2,


                            };
                            PhoneNumber = showdata.Phone1;

                        }
                    }
                }
               

                catch (Exception ex)
                {
                    //exceptional case//
                    PhoneNumber = "1111111111";
                }

            }
            return PhoneNumber;


        }
    }

}
