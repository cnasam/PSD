using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaultSharp;
using VaultSharp.V1.AuthMethods.Token;
using VaultSharp.V1.Commons;

namespace Macom.Vault.Lib
{
    public static class Mvault
    {
        public static string GetSecret(string connectionStringName)
        {
            //secret function used to fetch connection string automatically
            VaultInfo vaultInfo = new(connectionStringName, "", "", "", connectionStringName);
            var vaultClientSettings = new VaultClientSettings(vaultInfo.VaultServer, new TokenAuthMethodInfo(vaultInfo.VaultToken));
            var vaultClient = new VaultClient(vaultClientSettings);
            // Read a secret from Vault
            //"kv -v2/data/"+connectionStringName
            string secretPath = vaultInfo.VaultSecretKey;
            Secret<SecretData> secret = vaultClient.V1.Secrets.KeyValue.V2.ReadSecretAsync(secretPath).Result;
            // Access the secret value
            var secretValue = secret.Data.Data[connectionStringName];
            return secretValue.ToString();
        }
    }

    
}
