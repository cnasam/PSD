using ICU4N.Impl;
using Microsoft.EntityFrameworkCore;
using PSDMODULE.PSDModel;

namespace PSDMODULE.PSDModelClass.DateFormat
{
    public class DateFunctions
    {
        //remove special characters from splecific field//

        public static dynamic removeSpecialCharname(string b)
        {
            //remove special characters

            var name = b.Replace("[", " ").Replace("]", "").Replace("\"", "").Replace("\"", "").Replace("~", "").Replace("`", "").Replace("&", "").Replace("$", "").Replace("*", "").Replace("^", "").Replace("(", "").Replace(")", "").Replace("-", "").Replace("_", "").Replace("=", "").Replace("+", "").Replace("<", "").Replace(">", "").Replace("?", "").Replace("|", "").Replace("@", "").Replace("%", "").Replace("!", "").Replace("{", "").Replace("}", "").Replace(":", "").Replace(";", "").Replace("'", "").Replace(".", "").Replace("#", "").Replace(",", "").Replace("/", "").Replace("¶", "").TrimStart(new char[] { '0', '1', '2', '3', '4' }).TrimEnd(new char[] { '0', '1', '2', '3', '4' });
            return name;
        }
       
        public static DateTime sysdatewithtime(ModelContext db)
        {
            //to fetch date  and time//

            var timeonly = ModelContext.getDate();//date.Result.Select(x => x.SysDate).SingleOrDefault();
            return timeonly;
        }

        

        public static DateTime sysdatewithouttime(ModelContext db)
        {
            //to fetch date with out time//
            var dateTimeResult = db.Duals.FromSqlRaw("SELECT SYSDATE FROM DUAL;").ToListAsync();

            // Extract the date part from the first (and only) result
            var dateOnly = dateTimeResult.Result.Select(x => x.SysDate).SingleOrDefault();
            var date = dateOnly.Date;
            return (DateTime)date;
        }

        //validate amount used to fetch the amount and checking whether it is cash or not//

        public static bool ValidateAmount(ModelContext db, decimal Amount, string depositId, string type)// Validates whether the specified amount can be processed for a deposit or withdrawal,
        /// based on the customer's total deposit amount and daily transaction limits.
        {
            //True if the amount is valid; otherwise, false
            var custId = db.PrivilagedSdDepositMsts.Where(x => x.DepositId == depositId).
                Select(x => x.CustId).SingleOrDefault();

            // Fetch the customer ID associated with the given deposit ID.
            var TotalAmount = db.PrivilagedSdDepositMsts.Where(x => x.CustId == custId).Sum(x => x.DepositAmt);




            // Calculate the total deposit amount for the customer.

            var maximumClosingAmount = db.GeneralParameters.Where(x => x.ParmtrId == 19 && x.ModuleId == 54).Select(x => Convert.ToDecimal(x.ParmtrValue)).SingleOrDefault();


            // If transaction type is cash deposit ("C") and total amount is below the limit.
            if (type.ToUpper() == "C" && TotalAmount + Amount < maximumClosingAmount)
            {

                // Fetch today's cash deposit transactions for the customer with specific contra number.
                var TotalTransactions = (from masters in db.PrivilagedSdDepositMsts
                                         join trans in db.PrivilagedSdDepositTrans on masters.DepositId equals trans.DepositId
                                         where masters.StatusId != 0 && masters.CustId == custId
                                         && trans.ContraNo == 33000 && trans.Type == "C"
                                         && trans.TraDt.Value.Date == /*DateFunctions.sysdatewithouttime(db).Date*/ModelContext.getDate().Date
                                         select new
                                         {
                                             trans.Amount,
                                             trans.Type,
                                             trans.TraDt,
                                             trans.DepositId
                                         }).ToList();
                var totalDepositToday = TotalTransactions.Sum(x => x.Amount);
                if (Amount + totalDepositToday < maximumClosingAmount)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else if (type.ToUpper() == "D" && TotalAmount < maximumClosingAmount)
            {

                var TotalTransactions = (from masters in db.PrivilagedSdDepositMsts
                                         join trans in db.PrivilagedSdDepositTrans on masters.DepositId equals trans.DepositId
                                         where masters.StatusId != 0 && masters.CustId == custId
                                         && trans.ContraNo == 33000 && trans.Type == "D"
                                         && trans.TraDt.Value.Date == ModelContext.getDate().Date
                                         select new
                                         {
                                             trans.Amount,
                                             trans.Type,
                                             trans.TraDt,
                                             trans.DepositId
                                         }).ToList();
                var totalWithdrawalToday = TotalTransactions.Sum(x => x.Amount);
                if (Amount + totalWithdrawalToday < maximumClosingAmount)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
            }




        }
    }
}
