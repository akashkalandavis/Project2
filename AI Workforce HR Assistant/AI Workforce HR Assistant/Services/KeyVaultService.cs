using AI_Workforce_HR_Assistant.StartupConfiguration;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace AI_Workforce_HR_Assistant.Services
{
    public class KeyVaultService
    {
        private readonly SecretClient _secretClient;
        private readonly ILogger<KeyVaultService> _logger;
        private readonly ConfigSettings _configSettings;

        public KeyVaultService(ILogger<KeyVaultService> logger, ConfigSettings configSettings)
        {
            _configSettings = configSettings;
            _logger = logger;

            string? keyVaultUrl = _configSettings.KeyVaultEndpoint;

            if (string.IsNullOrEmpty(keyVaultUrl))
            {
                _logger.LogError("KeyVault URL is missing");
                throw new ArgumentNullException(nameof(keyVaultUrl), "Key Vault URL is not configured.");
            }

            string? UmiClientId = _configSettings.UmiCliendId;

            if (string.IsNullOrEmpty(UmiClientId))
            {
                _logger.LogError("User Assigned Managed Identity is missing");
                throw new ArgumentNullException(nameof(keyVaultUrl), "User Assigned Managed Identity is not configured.");
            }

            var credential = string.IsNullOrWhiteSpace(UmiClientId)
                ? new DefaultAzureCredential()
                : new DefaultAzureCredential(new
            DefaultAzureCredentialOptions
                {
                    ManagedIdentityClientId = UmiClientId,
                });

            _secretClient = new SecretClient(new Uri(keyVaultUrl), credential);
        }

        public async Task<string> GetSecretAsync(string secretName)
        {
            KeyVaultSecret secret = await _secretClient.GetSecretAsync(secretName);
            return secret.Value;
        }
    }
}
