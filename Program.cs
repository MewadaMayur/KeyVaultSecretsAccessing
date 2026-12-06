
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

string tenantId = "9fb82e2f-635c-4478-afcb-d487d0badf86";
string clientId = "6105bd45-765a-445c-949f-96ed15faafc6";
string clientSecret = "WiT8Q~BinGlbUU30AIwFp99XFT3ChtEcS387-bYM";

string vaultUrl = "https://pinmayvault.vault.azure.net/";

var credential = new ClientSecretCredential(tenantId,clientId,clientSecret);

var client = new SecretClient(new Uri(vaultUrl),credential);

// Retrieve secret
KeyVaultSecret secret = await client.GetSecretAsync("sqladmin");

Console.WriteLine(secret.Value);
