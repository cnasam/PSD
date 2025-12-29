using System.Security.Cryptography;
using System.Text;


namespace Macom.Vault.Lib
{
    public class VaultInfo
    {
        public string? VaultServer { get; set; } 
        public string? VaultToken { get; set; } 
        public string? VaultSecret { get; set; } 
        public string? VaultSecretKey { get; set; } 
        public string? VaultSecretValue { get; set; }

      
        public VaultInfo(string secretKey, string secretvalue, string vtoken , string vserver , string secretengine = "/ConnectionString/")
        {
            //decryptciphertext used to decrypt the text and configured from appsettings//

           // vserver = DecryptCipherTextToPlainText(Environment.GetEnvironmentVariable("GCP_VAULT_ADDR"));
           // vtoken = DecryptCipherTextToPlainText(Environment.GetEnvironmentVariable("GCP_VAULT_TOKEN"));

           vserver = decrypt(Environment.GetEnvironmentVariable("GCP_VAULT_ADDR"));
            vtoken = decrypt(Environment.GetEnvironmentVariable("GCP_VAULT_TOKEN"));
            VaultServer = vserver;
            VaultToken = vtoken;
            VaultSecret = secretengine;
            VaultSecretKey = secretKey;
            VaultSecretValue = secretvalue;
        }


        private const string SecurityKey = "ComplexKeyHere_12121";

        //DecryptCipherTextToPlainText used to set the values in the vault//

        //public string DecryptCipherTextToPlainText(string CipherText)
        //{
        //    // VaultInfo used to set the values in the vault//

        //    byte[] toEncryptArray = Convert.FromBase64String(CipherText);
        //    MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();

        //    //compute hash method used to convert it into byte array//

        //    byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
        //    objMD5CryptoService.Clear();

        //    var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

        //    objTripleDESCryptoService.Key = securityKeyArray;

        //    objTripleDESCryptoService.Mode = CipherMode.ECB;

        //    objTripleDESCryptoService.Padding = PaddingMode.PKCS7;

        //    var objCrytpoTransform = objTripleDESCryptoService.CreateDecryptor();

        //    //createdecryptor used to decrypt the objCrytpoTransform

        //    byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
        //    objTripleDESCryptoService.Clear();


        //    return UTF8Encoding.UTF8.GetString(resultArray);
        //}


        //cast
        public static string decrypt(string ciphertext)
        {
            string key = System.Configuration.ConfigurationManager.AppSettings["decryptkey"];
            //string key = System.Configuration.ConfigurationManager.AppSettings["decryptkey"];
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = new byte[16]; // IV for AES CBC mode must be 16 bytes
            byte[] ciphertextBytes = Convert.FromBase64String(ciphertext);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                byte[] decryptedBytes;
                using (var ms = new System.IO.MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(ciphertextBytes, 0, ciphertextBytes.Length);
                    }
                    decryptedBytes = ms.ToArray();
                }

                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }





    }
}