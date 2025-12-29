using System.Text;

namespace PSDMODULE
{
    public class SecurityLogin
    {
        public string CreateHash(string SourceText)
        {
            //hashing method of login

            if (String.IsNullOrEmpty(SourceText))
            {
                //check null or empty
                return String.Empty;
            }


            using (System.Security.Cryptography.SHA512 sha512 = System.Security.Cryptography.SHA512.Create()) //--CAST
            {
                // Use input string to calculate MD5 hash

                byte[] inputBytes = Encoding.UTF8.GetBytes(SourceText);
                byte[] hashBytes = sha512.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes);  // .NET 5+
            }

            //using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            //{
            //    //encoding data

            //    byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(SourceText);
            //    byte[] hashBytes = md5.ComputeHash(inputBytes);

            //    return Convert.ToHexString(hashBytes);
            //}
        }
    }
}
