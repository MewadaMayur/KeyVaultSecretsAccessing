
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

string tenantId = "yourtenantid";
string clientId = "yourclientid";
string clientSecret = "youreclientSecret";

string vaultUrl = "https://yourvault.vault.azure.net/";

var credential = new ClientSecretCredential(tenantId,clientId,clientSecret);

var client = new SecretClient(new Uri(vaultUrl),credential);

// Retrieve secret
KeyVaultSecret secret = await client.GetSecretAsync("Secretname");

Console.WriteLine(secret.Value);
